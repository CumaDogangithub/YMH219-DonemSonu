using System.Text.RegularExpressions;
using FilamentDeposu.Data;
using FilamentDeposu.Models;
using Microsoft.EntityFrameworkCore;

namespace FilamentDeposu.Services
{
    /// <summary>
    /// Makara (Spool) kayıtlarıyla ilgili tüm veritabanı işlemleri.
    /// Her işlem kendi kısa ömürlü AppDbContext'ini açıp kapatır;
    /// böylece form tarafında açık kalan bir bağlantı ya da eski veri olmaz.
    /// </summary>
    public class SpoolService
    {
        public const int NotUzunlugu = 50;
        public const int EnFazlaRulo = 20;

        // ---------------------------------------------------------------
        // Veritabanı hazırlığı
        // ---------------------------------------------------------------

        /// <summary>
        /// Veritabanı yoksa oluşturur. Varsa ve eski sürümden kalmışsa (yeni sütunlar yoksa)
        /// eksik sütunları ekler; içindeki makaralar silinmez.
        /// </summary>
        public void VeritabaniniHazirla()
        {
            using var db = new AppDbContext();
            SemayiHazirla(db);
        }

        /// <summary>
        /// Verilen veritabanında tabloları oluşturur, eski sürümden kalan eksik sütun ve tabloları ekler.
        /// (Geri yüklenecek yedek de uygulamanın veritabanına yazılmadan önce bununla hazırlanır.)
        /// </summary>
        public static void SemayiHazirla(AppDbContext db)
        {
            db.Database.EnsureCreated();

            List<string> sutunlar = Sutunlar(db, "Spools");

            bool renkKoduYeniEklendi = SutunEkle(db, "Spools", sutunlar, "ColorHex", "TEXT NOT NULL DEFAULT '#FFFFFF'");
            SutunEkle(db, "Spools", sutunlar, "Diameter", "REAL NOT NULL DEFAULT 1.75");
            SutunEkle(db, "Spools", sutunlar, "Note", "TEXT NOT NULL DEFAULT ''");
            SutunEkle(db, "Spools", sutunlar, "IsLoaded", "INTEGER NOT NULL DEFAULT 0");
            bool konumYeniEklendi = SutunEkle(db, "Spools", sutunlar, "Slot", "TEXT NOT NULL DEFAULT ''");

            // Konum sütunundan önce "yazıcıda" işaretli makaralar harici makaradaydı.
            if (konumYeniEklendi)
                db.Database.ExecuteSqlRaw("UPDATE \"Spools\" SET \"Slot\" = 'EXT' WHERE \"IsLoaded\" = 1");

            // Kullanıcının eklediği marka/malzemeler için tablo (eski veritabanında yoksa oluşturulur).
            db.Database.ExecuteSqlRaw(
                "CREATE TABLE IF NOT EXISTS \"CatalogEntries\" (" +
                "\"Id\" INTEGER NOT NULL CONSTRAINT \"PK_CatalogEntries\" PRIMARY KEY AUTOINCREMENT, " +
                "\"Brand\" TEXT NOT NULL, " +
                "\"Material\" TEXT NOT NULL, " +
                "\"CreatedAt\" TEXT NOT NULL)");

            // Baskı kaydına eklenen alanlar (Aşama 4).
            List<string> baskiSutunlari = Sutunlar(db, "PrintJobs");
            SutunEkle(db, "PrintJobs", baskiSutunlari, "FinishedAt", "TEXT NULL");
            SutunEkle(db, "PrintJobs", baskiSutunlari, "FileName", "TEXT NOT NULL DEFAULT ''");
            SutunEkle(db, "PrintJobs", baskiSutunlari, "FilePath", "TEXT NOT NULL DEFAULT ''");
            SutunEkle(db, "PrintJobs", baskiSutunlari, "PlateIndex", "INTEGER NOT NULL DEFAULT 0");
            SutunEkle(db, "PrintJobs", baskiSutunlari, "EstimatedSeconds", "INTEGER NOT NULL DEFAULT 0");
            SutunEkle(db, "PrintJobs", baskiSutunlari, "Note", "TEXT NOT NULL DEFAULT ''");
            // Yazıcıdan otomatik kaydedilen baskının görev numarası (Aşama 5.7); elle girilen baskılarda boş.
            SutunEkle(db, "PrintJobs", baskiSutunlari, "PrinterTaskId", "TEXT NOT NULL DEFAULT ''");

            // Baskı + filament satırları. Tablo yeni oluşturulduysa eski baskılar tek satırlık kayda çevrilir.
            bool satirTablosuYeni = !TabloVar(db, "PrintJobFilaments");
            db.Database.ExecuteSqlRaw(
                "CREATE TABLE IF NOT EXISTS \"PrintJobFilaments\" (" +
                "\"Id\" INTEGER NOT NULL CONSTRAINT \"PK_PrintJobFilaments\" PRIMARY KEY AUTOINCREMENT, " +
                "\"PrintJobId\" INTEGER NOT NULL, " +
                "\"SpoolId\" INTEGER NOT NULL, " +
                "\"FilamentNo\" INTEGER NOT NULL, " +
                "\"Type\" TEXT NOT NULL, " +
                "\"ColorHex\" TEXT NOT NULL, " +
                "\"EstimatedGrams\" REAL NOT NULL, " +
                "\"UsedGrams\" REAL NOT NULL, " +
                "CONSTRAINT \"FK_PrintJobFilaments_PrintJobs_PrintJobId\" FOREIGN KEY (\"PrintJobId\") REFERENCES \"PrintJobs\" (\"Id\") ON DELETE CASCADE, " +
                "CONSTRAINT \"FK_PrintJobFilaments_Spools_SpoolId\" FOREIGN KEY (\"SpoolId\") REFERENCES \"Spools\" (\"Id\") ON DELETE CASCADE)");
            db.Database.ExecuteSqlRaw("CREATE INDEX IF NOT EXISTS \"IX_PrintJobFilaments_PrintJobId\" ON \"PrintJobFilaments\" (\"PrintJobId\")");
            db.Database.ExecuteSqlRaw("CREATE INDEX IF NOT EXISTS \"IX_PrintJobFilaments_SpoolId\" ON \"PrintJobFilaments\" (\"SpoolId\")");
            if (satirTablosuYeni)
            {
                db.Database.ExecuteSqlRaw(
                    "INSERT INTO \"PrintJobFilaments\" (\"PrintJobId\", \"SpoolId\", \"FilamentNo\", \"Type\", \"ColorHex\", \"EstimatedGrams\", \"UsedGrams\") " +
                    "SELECT \"Id\", \"SpoolId\", 0, '', '', \"EstimatedGrams\", \"ActualUsedGrams\" FROM \"PrintJobs\"");
            }
            // Makarada kalmadığı için düşülemeyen gram (Aşama 5.9): geri eklerken makara baskıdan önceki gramını aşmasın.
            SutunEkle(db, "PrintJobFilaments", Sutunlar(db, "PrintJobFilaments"), "ShortGrams", "REAL NOT NULL DEFAULT 0");

            // Uygulama ayarları (güvenlik payı vb.).
            db.Database.ExecuteSqlRaw(
                "CREATE TABLE IF NOT EXISTS \"AppSettings\" (" +
                "\"Key\" TEXT NOT NULL CONSTRAINT \"PK_AppSettings\" PRIMARY KEY, " +
                "\"Value\" TEXT NOT NULL)");

            // Eski kayıtlarda yalnızca renk adı vardı ("Siyah" gibi); bilinen adları renk koduna çevir.
            if (renkKoduYeniEklendi)
            {
                foreach (Spool makara in db.Spools)
                {
                    string? kod = FilamentKatalogu.RenkKodunuBul(makara.Color);
                    if (kod != null)
                        makara.ColorHex = kod;
                }
                db.SaveChanges();
            }
        }

        private static List<string> Sutunlar(AppDbContext db, string tablo) =>
            db.Database
                .SqlQueryRaw<string>("SELECT name AS Value FROM pragma_table_info({0})", tablo)
                .ToList();

        private static bool TabloVar(AppDbContext db, string tablo) =>
            db.Database
                .SqlQueryRaw<string>("SELECT name AS Value FROM sqlite_master WHERE type = 'table' AND name = {0}", tablo)
                .ToList()
                .Count > 0;

        private static bool SutunEkle(AppDbContext db, string tablo, List<string> mevcutSutunlar, string sutun, string tanim)
        {
            if (mevcutSutunlar.Contains(sutun, StringComparer.OrdinalIgnoreCase))
                return false;

            string sql = "ALTER TABLE \"" + tablo + "\" ADD COLUMN \"" + sutun + "\" " + tanim;
            db.Database.ExecuteSqlRaw(sql);
            return true;
        }

        // ---------------------------------------------------------------
        // Okuma
        // ---------------------------------------------------------------

        /// <summary>Silinmemiş (IsActive = true) makaraları eklenme sırasıyla getirir.</summary>
        public List<Spool> AktifMakaralariGetir()
        {
            using var db = new AppDbContext();
            return db.Spools
                .AsNoTracking()
                .Where(s => s.IsActive)
                .OrderBy(s => s.Id)
                .ToList();
        }

        /// <summary>
        /// Bu marka + malzemeyle daha önce kaydedilmiş renk kodları (en son kullanılan önce).
        /// Ekleme penceresinde "önceden tanımlı renkler" olarak gösterilir.
        /// </summary>
        public List<string> KullanilanRenkKodlari(string marka, string malzeme)
        {
            using var db = new AppDbContext();
            return db.Spools
                .AsNoTracking()
                .Where(s => s.Brand == marka.Trim() && s.Material == malzeme.Trim())
                .OrderByDescending(s => s.Id)
                .Select(s => s.ColorHex)
                .ToList()
                .Select(k => k.ToUpperInvariant())
                .Distinct()
                .ToList();
        }

        // ---------------------------------------------------------------
        // Yazma
        // ---------------------------------------------------------------

        /// <summary>
        /// Şablondaki bilgilerle <paramref name="ruloSayisi"/> adet makara ekler
        /// ("+ Filament Ekle" penceresindeki rulo sayısı).
        /// </summary>
        public List<Spool> Ekle(Spool sablon, int ruloSayisi = 1)
        {
            DogrulaVeyaHataFirlat(sablon);
            if (ruloSayisi < 1 || ruloSayisi > EnFazlaRulo)
                throw new ArgumentException($"Rulo sayısı 1 ile {EnFazlaRulo} arasında olmalı.");

            // Bir konuma (AMS yuvası / harici) yalnızca ilk rulo yerleşir, diğerleri rafa gider.
            string konum = YaziciKonumu.Duzenle(sablon.Slot);

            var eklenenler = new List<Spool>();
            using var db = new AppDbContext();
            for (int i = 0; i < ruloSayisi; i++)
            {
                string buKonum = i == 0 ? konum : YaziciKonumu.Raf;
                var makara = new Spool
                {
                    Brand = sablon.Brand.Trim(),
                    Material = sablon.Material.Trim(),
                    Color = sablon.Color.Trim(),
                    ColorHex = sablon.ColorHex.ToUpperInvariant(),
                    Diameter = sablon.Diameter,
                    InitialWeight = sablon.InitialWeight,
                    RemainingWeight = sablon.RemainingWeight,
                    Note = sablon.Note.Trim(),
                    Slot = buKonum,
                    IsLoaded = buKonum != YaziciKonumu.Raf,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };
                db.Spools.Add(makara);
                eklenenler.Add(makara);
            }
            YuvayiBosalt(db, konum, haricId: 0);
            db.SaveChanges();
            return eklenenler;
        }

        /// <summary>Düzenleme penceresinden gelen bilgileri kaydeder.</summary>
        public void Guncelle(Spool makara)
        {
            DogrulaVeyaHataFirlat(makara);

            using var db = new AppDbContext();
            Spool kayit = db.Spools.Find(makara.Id)
                ?? throw new InvalidOperationException($"#{makara.Id} numaralı makara veritabanında bulunamadı.");

            kayit.Brand = makara.Brand.Trim();
            kayit.Material = makara.Material.Trim();
            kayit.Color = makara.Color.Trim();
            kayit.ColorHex = makara.ColorHex.ToUpperInvariant();
            kayit.Diameter = makara.Diameter;
            kayit.InitialWeight = makara.InitialWeight;
            kayit.RemainingWeight = makara.RemainingWeight;
            kayit.Note = makara.Note.Trim();
            kayit.Slot = YaziciKonumu.Duzenle(makara.Slot);
            kayit.IsLoaded = kayit.Slot != YaziciKonumu.Raf;
            YuvayiBosalt(db, kayit.Slot, haricId: kayit.Id);
            db.SaveChanges();
        }

        /// <summary>
        /// Makaranın konumunu değiştirir (rafta / harici / AMS yuvası).
        /// AMS yuvasında başka makara varsa o makara rafa alınır; adı geri döndürülür.
        /// </summary>
        public string? KonumDegistir(int makaraId, string konum)
        {
            konum = YaziciKonumu.Duzenle(konum);
            if (!YaziciKonumu.GecerliMi(konum))
                throw new ArgumentException("Geçersiz konum: " + konum);

            using var db = new AppDbContext();
            Spool kayit = db.Spools.Find(makaraId)
                ?? throw new InvalidOperationException($"#{makaraId} numaralı makara veritabanında bulunamadı.");
            kayit.Slot = konum;
            kayit.IsLoaded = konum != YaziciKonumu.Raf;
            List<string> rafaAlinanlar = YuvayiBosalt(db, konum, haricId: kayit.Id);
            db.SaveChanges();
            return rafaAlinanlar.FirstOrDefault();
        }

        /// <summary>Dolu AMS yuvaları: yuva → o yuvadaki makara.</summary>
        public Dictionary<string, Spool> AmsDolulugu()
        {
            using var db = new AppDbContext();
            return db.Spools.AsNoTracking()
                .Where(s => s.IsActive && s.Slot != "" && s.Slot != YaziciKonumu.Harici)
                .ToList()
                .GroupBy(s => s.Slot)
                .ToDictionary(g => g.Key, g => g.First());
        }

        /// <summary>
        /// Bir AMS yuvasına yalnızca bir makara takılabilir: aynı yuvadaki diğer makaraları rafa alır.
        /// (Harici makara tutucusunda sınır yok; çift nozullu yazıcılarda iki harici makara olabilir.)
        /// </summary>
        private static List<string> YuvayiBosalt(AppDbContext db, string konum, int haricId)
        {
            var rafaAlinanlar = new List<string>();
            if (!YaziciKonumu.AmsMi(konum))
                return rafaAlinanlar;

            foreach (Spool diger in db.Spools.Where(s => s.Slot == konum && s.Id != haricId && s.IsActive))
            {
                diger.Slot = YaziciKonumu.Raf;
                diger.IsLoaded = false;
                rafaAlinanlar.Add($"{diger.DisplayName} ({diger.ColorLabel})");
            }
            return rafaAlinanlar;
        }

        /// <summary>
        /// Makaraları silmez, IsActive = false yapar. Böylece bu makaralarla yapılmış
        /// baskıların (PrintJobs) geçmişi bozulmaz.
        /// </summary>
        public int PasifeAl(IEnumerable<int> makaraIdleri)
        {
            var idler = makaraIdleri.Distinct().ToList();
            using var db = new AppDbContext();
            var kayitlar = db.Spools.Where(s => idler.Contains(s.Id)).ToList();
            if (kayitlar.Count != idler.Count)
                throw new InvalidOperationException("Seçilen makaralardan bazıları veritabanında bulunamadı.");

            foreach (Spool kayit in kayitlar)
            {
                kayit.IsActive = false;
                kayit.IsLoaded = false;
                kayit.Slot = YaziciKonumu.Raf;
            }
            db.SaveChanges();
            return kayitlar.Count;
        }

        public void PasifeAl(int makaraId) => PasifeAl(new[] { makaraId });

        // ---------------------------------------------------------------
        // Doğrulama
        // ---------------------------------------------------------------

        private static readonly Regex _renkKoduDeseni = new("^#[0-9A-Fa-f]{6}$");

        public static bool RenkKoduGecerliMi(string? kod) => kod != null && _renkKoduDeseni.IsMatch(kod);

        /// <summary>Bilgilerde sorun varsa kullanıcıya gösterilecek mesajı, yoksa null döndürür.</summary>
        public static string? DogrulamaHatasi(string? marka, string? malzeme, string? renkKodu,
                                              double toplamAgirlik, double mevcutAgirlik, string? not = null)
        {
            if (string.IsNullOrWhiteSpace(marka)) return "Marka seçilmedi.";
            if (string.IsNullOrWhiteSpace(malzeme)) return "Malzeme türü seçilmedi.";
            if (!RenkKoduGecerliMi(renkKodu)) return "Renk seçilmedi.";
            if (toplamAgirlik <= 0) return "Toplam net ağırlık 0 gramdan büyük olmalı.";
            if (mevcutAgirlik < 0) return "Mevcut net ağırlık negatif olamaz.";
            if (mevcutAgirlik > toplamAgirlik) return "Mevcut net ağırlık, toplam net ağırlıktan büyük olamaz.";
            if (not != null && not.Trim().Length > NotUzunlugu) return $"Not en fazla {NotUzunlugu} karakter olabilir.";
            return null;
        }

        public static string? DogrulamaHatasi(Spool m)
        {
            string? hata = DogrulamaHatasi(m.Brand, m.Material, m.ColorHex, m.InitialWeight, m.RemainingWeight, m.Note);
            if (hata == null && !YaziciKonumu.GecerliMi(m.Slot))
                hata = "Konum geçersiz.";
            return hata;
        }

        private static void DogrulaVeyaHataFirlat(Spool makara)
        {
            string? hata = DogrulamaHatasi(makara);
            if (hata != null)
                throw new ArgumentException(hata);
        }
    }
}
