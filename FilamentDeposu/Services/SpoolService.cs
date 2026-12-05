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
            db.Database.EnsureCreated();

            List<string> sutunlar = db.Database
                .SqlQueryRaw<string>("SELECT name AS Value FROM pragma_table_info('Spools')")
                .ToList();

            bool renkKoduYeniEklendi = SutunEkle(db, sutunlar, "ColorHex", "TEXT NOT NULL DEFAULT '#FFFFFF'");
            SutunEkle(db, sutunlar, "Diameter", "REAL NOT NULL DEFAULT 1.75");
            SutunEkle(db, sutunlar, "Note", "TEXT NOT NULL DEFAULT ''");
            SutunEkle(db, sutunlar, "IsLoaded", "INTEGER NOT NULL DEFAULT 0");

            // Kullanıcının eklediği marka/malzemeler için tablo (eski veritabanında yoksa oluşturulur).
            db.Database.ExecuteSqlRaw(
                "CREATE TABLE IF NOT EXISTS \"CatalogEntries\" (" +
                "\"Id\" INTEGER NOT NULL CONSTRAINT \"PK_CatalogEntries\" PRIMARY KEY AUTOINCREMENT, " +
                "\"Brand\" TEXT NOT NULL, " +
                "\"Material\" TEXT NOT NULL, " +
                "\"CreatedAt\" TEXT NOT NULL)");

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

        private static bool SutunEkle(AppDbContext db, List<string> mevcutSutunlar, string sutun, string tanim)
        {
            if (mevcutSutunlar.Contains(sutun, StringComparer.OrdinalIgnoreCase))
                return false;

            string sql = "ALTER TABLE \"Spools\" ADD COLUMN \"" + sutun + "\" " + tanim;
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

            var eklenenler = new List<Spool>();
            using var db = new AppDbContext();
            for (int i = 0; i < ruloSayisi; i++)
            {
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
                    IsLoaded = sablon.IsLoaded,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };
                db.Spools.Add(makara);
                eklenenler.Add(makara);
            }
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
            kayit.IsLoaded = makara.IsLoaded;
            db.SaveChanges();
        }

        /// <summary>Makarayı yazıcıya takılı / rafta olarak işaretler.</summary>
        public void YaziciDurumunuDegistir(int makaraId, bool yazicida)
        {
            using var db = new AppDbContext();
            Spool kayit = db.Spools.Find(makaraId)
                ?? throw new InvalidOperationException($"#{makaraId} numaralı makara veritabanında bulunamadı.");
            kayit.IsLoaded = yazicida;
            db.SaveChanges();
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

        public static string? DogrulamaHatasi(Spool m) =>
            DogrulamaHatasi(m.Brand, m.Material, m.ColorHex, m.InitialWeight, m.RemainingWeight, m.Note);

        private static void DogrulaVeyaHataFirlat(Spool makara)
        {
            string? hata = DogrulamaHatasi(makara);
            if (hata != null)
                throw new ArgumentException(hata);
        }
    }
}
