using System.ComponentModel;
using System.IO;
using FilamentDeposu.Data;
using FilamentDeposu.Models;
using Microsoft.EntityFrameworkCore;

namespace FilamentDeposu.Services
{
    /// <summary>Baskı geçmişi penceresinde (ve detaydaki "Son baskılar"da) bir satır.</summary>
    public class BaskiSatiri
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public string Model { get; set; } = string.Empty;
        public string Filament { get; set; } = string.Empty;          // "Generic PLA" ya da "Generic PLA + 2 makara"
        public string RenkKodu { get; set; } = string.Empty;          // ilk makaranın rengi
        [Browsable(false)]                                            // tabloda sütun / alt tablo olmasın (renkler özel çizilir)
        public List<string> RenkKodlari { get; set; } = new();        // tüm makaraların renkleri
        public double TahminiGram { get; set; }
        public double KullanilanGram { get; set; }
        public string Durum { get; set; } = string.Empty;
        public string Dosya { get; set; } = string.Empty;
        public string DosyaYolu { get; set; } = string.Empty;          // "Bambu Studio'da aç" için tam yol (yoksa boş)
    }

    /// <summary>Yeni baskı kaydında bir filament satırı.</summary>
    public class BaskiFilamentGirdisi
    {
        public int MakaraId { get; set; }
        public int FilamentNo { get; set; }                 // dosyadaki sıra; elle girilende 0
        public string Tur { get; set; } = string.Empty;
        public string RenkKodu { get; set; } = string.Empty;
        public double TahminiGram { get; set; }
        public double KullanilanGram { get; set; }          // makaradan düşülecek gram
    }

    /// <summary>Kaydedilecek baskı.</summary>
    public class YeniBaski
    {
        public string ModelAdi { get; set; } = string.Empty;
        public string DosyaAdi { get; set; } = string.Empty;
        public string DosyaYolu { get; set; } = string.Empty;   // dosyanın tam yolu (elle girilen baskıda boş)
        public int PlakaNo { get; set; }
        public int TahminiSaniye { get; set; }
        public string Durum { get; set; } = PrintJob.Tamamlandi;
        public string Not { get; set; } = string.Empty;
        /// <summary>Yazıcıdan otomatik kaydedilen baskının görev numarası; elle girilen baskıda boş.</summary>
        public string YaziciGorevNo { get; set; } = string.Empty;
        public List<BaskiFilamentGirdisi> Filamentler { get; set; } = new();
    }

    /// <summary>Kayıt sonrası kullanıcıya söylenecekler.</summary>
    public class BaskiKayitSonucu
    {
        public int BaskiId { get; set; }
        public double DusulenGram { get; set; }             // makaralardan düşülen toplam gram
        public double IadeEdilenGram { get; set; }          // baskı yarıda kalınca makaralara geri eklenen gram
        public List<string> AzKalanlar { get; } = new();    // kayıtla birlikte az kalan sınırının altına inen makaralar
        public List<string> Yetmeyenler { get; } = new();   // harcama kalan gramdan fazlaydı (makara 0 g'a indi)
    }

    public enum YeterlilikDurumu
    {
        Yeter,           // güvenlik payıyla birlikte yetiyor
        Sinirda,         // gereken kadar var ama güvenlik payı kadar yok
        Yetmez,          // gerekenden az
        MakaraSecilmedi
    }

    /// <summary>Bir makaranın "Yetecek mi?" sonucu (aynı makaraya giden satırlar toplanır).</summary>
    public class MakaraYeterliligi
    {
        public int MakaraId { get; set; }
        public double Gereken { get; set; }
        public double PayliGereken { get; set; }
        public double Kalan { get; set; }
        public YeterlilikDurumu Durum { get; set; }
        public double Eksik => Math.Max(0, Math.Round(Gereken - Kalan, 1));
    }

    /// <summary>Baskı kayıtları: okuma, kaydetme (makaradan düşme), silme (geri ekleme) ve "Yetecek mi?" hesabı.</summary>
    public class BaskiService
    {
        public const int ModelAdiUzunlugu = 100;
        public const double EnFazlaGram = 10000;

        private static readonly string[] KaydedilebilirDurumlar =
            { PrintJob.Tamamlandi, PrintJob.Basarisiz, PrintJob.IptalEdildi, PrintJob.Basiliyor };

        // ---------------------------------------------------------------
        // Okuma
        // ---------------------------------------------------------------

        public List<BaskiSatiri> TumBaskilariGetir()
        {
            using var db = new AppDbContext();
            return db.PrintJobs
                .AsNoTracking()
                .Include(b => b.Spool)
                .Include(b => b.Filaments).ThenInclude(f => f.Spool)
                .OrderByDescending(b => b.PrintDate)
                .ThenByDescending(b => b.Id)
                .ToList()
                .Select(Satir)
                .ToList();
        }

        /// <summary>Seçili makarayla yapılmış son baskılar; gramlar yalnızca bu makaradan harcanan kısımdır.</summary>
        public List<BaskiSatiri> MakaraninSonBaskilari(int makaraId, int adet = 5)
        {
            using var db = new AppDbContext();
            return db.PrintJobFilaments
                .AsNoTracking()
                .Where(f => f.SpoolId == makaraId)
                .Include(f => f.PrintJob)
                .ToList()
                .GroupBy(f => f.PrintJobId)
                .Select(g => (Baski: g.First().PrintJob!, Satirlar: g.ToList()))
                .OrderByDescending(x => x.Baski.PrintDate)
                .ThenByDescending(x => x.Baski.Id)
                .Take(adet)
                .Select(x => new BaskiSatiri
                {
                    Id = x.Baski.Id,
                    Tarih = x.Baski.PrintDate,
                    Model = x.Baski.ModelName,
                    TahminiGram = Math.Round(x.Satirlar.Sum(f => f.EstimatedGrams), 2),
                    KullanilanGram = Math.Round(x.Satirlar.Sum(f => f.UsedGrams), 2),
                    Durum = DurumMetni(x.Baski.Status),
                    Dosya = x.Baski.FileName
                })
                .ToList();
        }

        private static BaskiSatiri Satir(PrintJob b)
        {
            // Satırlardaki makaralar (ilk görünme sırasıyla, her makara bir kez).
            List<Spool> makaralar = b.Filaments
                .OrderBy(f => f.FilamentNo).ThenBy(f => f.Id)
                .Select(f => f.Spool)
                .OfType<Spool>()
                .GroupBy(s => s.Id)
                .Select(g => g.First())
                .ToList();
            if (makaralar.Count == 0 && b.Spool != null)
                makaralar.Add(b.Spool);

            string filament = makaralar.Count switch
            {
                0 => "-",
                1 => makaralar[0].DisplayName,
                _ => $"{makaralar[0].DisplayName} + {makaralar.Count - 1} makara"
            };

            return new BaskiSatiri
            {
                Id = b.Id,
                Tarih = b.PrintDate,
                Model = b.ModelName,
                Filament = filament,
                RenkKodu = makaralar.FirstOrDefault()?.ColorHex ?? "#FFFFFF",
                RenkKodlari = makaralar.Select(s => s.ColorHex).ToList(),
                TahminiGram = b.EstimatedGrams,
                KullanilanGram = b.ActualUsedGrams,
                Durum = DurumMetni(b.Status),
                Dosya = b.FileName,
                DosyaYolu = b.FilePath
            };
        }

        public static string DurumMetni(string durum) => durum switch
        {
            PrintJob.Basiliyor => "Basılıyor",
            PrintJob.Tamamlandi => "Tamamlandı",
            PrintJob.Basarisiz => "Başarısız",
            PrintJob.IptalEdildi => "İptal",
            PrintJob.Bilinmiyor => "Sonucu bilinmiyor",
            _ => durum
        };

        // ---------------------------------------------------------------
        // Kaydetme / silme
        // ---------------------------------------------------------------

        /// <summary>Kayıt geçerli değilse kullanıcıya gösterilecek ilk sorun; geçerliyse null.</summary>
        public static string? KayitHatasi(YeniBaski b)
        {
            string model = (b.ModelAdi ?? string.Empty).Trim();
            if (model.Length == 0) return "Model adı boş.";
            if (model.Length > ModelAdiUzunlugu) return $"Model adı en fazla {ModelAdiUzunlugu} karakter olabilir.";
            if (!KaydedilebilirDurumlar.Contains(b.Durum)) return "Baskı durumu geçersiz.";
            if (b.Filamentler.Count == 0) return "En az bir filament satırı gerekli.";
            for (int i = 0; i < b.Filamentler.Count; i++)
            {
                BaskiFilamentGirdisi f = b.Filamentler[i];
                string satir = b.Filamentler.Count > 1 ? $"{i + 1}. satır: " : string.Empty;
                if (f.MakaraId <= 0) return satir + "makara seçilmedi.";
                if (!GramGecerli(f.TahminiGram) || !GramGecerli(f.KullanilanGram))
                    return satir + $"gram 0 ile {EnFazlaGram:0} arasında olmalı.";
            }
            if (b.Filamentler.Sum(f => f.KullanilanGram) <= 0 && b.Durum == PrintJob.Tamamlandi)
                return "Tamamlanan baskıda harcanan gram 0 olamaz.";
            return null;
        }

        private static bool GramGecerli(double gram) => double.IsFinite(gram) && gram >= 0 && gram <= EnFazlaGram;

        /// <summary>
        /// Baskıyı kaydeder ve harcanan gramları makaralardan düşer (makara 0 g'ın altına inmez).
        /// Hepsi tek işlemde yapılır: bir hata olursa hiçbir şey değişmez.
        /// </summary>
        public BaskiKayitSonucu BaskiKaydet(YeniBaski b)
        {
            string? hata = KayitHatasi(b);
            if (hata != null)
                throw new InvalidOperationException(hata);

            using var db = new AppDbContext();
            using var islem = db.Database.BeginTransaction();

            List<int> makaraIdleri = b.Filamentler.Select(f => f.MakaraId).Distinct().ToList();
            Dictionary<int, Spool> makaralar = db.Spools
                .Where(s => makaraIdleri.Contains(s.Id) && s.IsActive)
                .ToDictionary(s => s.Id);
            if (makaralar.Count != makaraIdleri.Count)
                throw new InvalidOperationException("Seçilen makaralardan biri bulunamadı ya da silinmiş. Listeyi yenileyip tekrar dene.");

            DateTime simdi = DateTime.Now;
            var baski = new PrintJob
            {
                ModelName = b.ModelAdi.Trim(),
                FileName = (b.DosyaAdi ?? string.Empty).Trim(),
                FilePath = (b.DosyaYolu ?? string.Empty).Trim(),
                PlateIndex = Math.Max(0, b.PlakaNo),
                EstimatedSeconds = Math.Max(0, b.TahminiSaniye),
                Status = b.Durum,
                Note = (b.Not ?? string.Empty).Trim(),
                PrinterTaskId = (b.YaziciGorevNo ?? string.Empty).Trim(),
                PrintDate = simdi,
                FinishedAt = b.Durum == PrintJob.Basiliyor ? null : simdi,
                SpoolId = b.Filamentler[0].MakaraId,
                EstimatedGrams = Math.Round(b.Filamentler.Sum(f => f.TahminiGram), 2),
                ActualUsedGrams = Math.Round(b.Filamentler.Sum(f => f.KullanilanGram), 2)
            };
            foreach (BaskiFilamentGirdisi f in b.Filamentler)
            {
                baski.Filaments.Add(new PrintJobFilament
                {
                    SpoolId = f.MakaraId,
                    FilamentNo = Math.Max(0, f.FilamentNo),
                    Type = (f.Tur ?? string.Empty).Trim(),
                    ColorHex = (f.RenkKodu ?? string.Empty).Trim().ToUpperInvariant(),
                    EstimatedGrams = Math.Round(f.TahminiGram, 2),
                    UsedGrams = Math.Round(f.KullanilanGram, 2)
                });
            }
            db.PrintJobs.Add(baski);

            var sonuc = new BaskiKayitSonucu { DusulenGram = baski.ActualUsedGrams };
            foreach (var grup in b.Filamentler.GroupBy(f => f.MakaraId))
            {
                double eksik = Dus(makaralar[grup.Key], grup.Sum(f => f.KullanilanGram), sonuc);
                EksikYaz(baski.Filaments.Where(f => f.SpoolId == grup.Key), eksik);
            }

            db.SaveChanges();
            islem.Commit();
            sonuc.BaskiId = baski.Id;
            return sonuc;
        }

        /// <summary>
        /// Bitmiş baskının durumunu Başarısız ↔ İptal arasında düzeltir (gramlar değişmez: ikisinde de
        /// ilerleme yüzdesi kadarı kullanılmış sayılır).
        /// </summary>
        public void DurumuDuzelt(int baskiId, string durum)
        {
            if (durum is not (PrintJob.Basarisiz or PrintJob.IptalEdildi))
                throw new ArgumentException("Yalnızca Başarısız ve İptal arasında düzeltilebilir.", nameof(durum));

            using var db = new AppDbContext();
            PrintJob baski = db.PrintJobs.FirstOrDefault(b => b.Id == baskiId)
                ?? throw new InvalidOperationException("Baskı kaydı bulunamadı.");
            if (baski.Status is not (PrintJob.Basarisiz or PrintJob.IptalEdildi))
                throw new InvalidOperationException("Bu baskının durumu düzeltilemez.");
            baski.Status = durum;
            db.SaveChanges();
        }

        /// <summary>Gramı makaraya geri ekler (makaranın toplam ağırlığını aşmaz).</summary>
        private static void GeriEkle(Spool makara, double gram) =>
            makara.RemainingWeight = Math.Min(makara.InitialWeight, Math.Round(makara.RemainingWeight + gram, 2, MidpointRounding.AwayFromZero));

        /// <summary>
        /// Harcanan gramı makaradan düşer (0 g'ın altına inmez); az kalan / yetmeyen makarayı sonuca yazar.
        /// Makarada kalmadığı için düşülemeyen gramı döndürür.
        /// </summary>
        private static double Dus(Spool makara, double harcanan, BaskiKayitSonucu sonuc)
        {
            double once = makara.RemainingWeight;
            double sonra = once - harcanan;

            makara.RemainingWeight = Math.Max(0, Math.Round(sonra, 2, MidpointRounding.AwayFromZero));
            if (sonra < 0)
                sonuc.Yetmeyenler.Add($"{makara.DisplayName} ({makara.ColorLabel})");
            else if (makara.RemainingWeight < Spool.AzKalanSiniriGram && once >= Spool.AzKalanSiniriGram)
                sonuc.AzKalanlar.Add($"{makara.DisplayName} ({makara.ColorLabel})");
            return sonra < 0 ? Math.Round(-sonra, 2, MidpointRounding.AwayFromZero) : 0;
        }

        /// <summary>Makaradan düşülemeyen gramı o makaranın satırlarına yazar (satırın kullandığı gramı aşmadan).</summary>
        private static void EksikYaz(IEnumerable<PrintJobFilament> satirlar, double eksik)
        {
            foreach (PrintJobFilament f in satirlar)
            {
                if (eksik <= 0)
                    return;
                double yazilan = Math.Min(Math.Max(0, f.UsedGrams - f.ShortGrams), eksik);
                f.ShortGrams = Math.Round(f.ShortGrams + yazilan, 2, MidpointRounding.AwayFromZero);
                eksik -= yazilan;
            }
        }

        /// <summary>
        /// Geri verilecek gramın, makarada hiç olmamış (düşülememiş) kısmını satırlardan siler;
        /// makaraya geri eklenecek gramı döndürür. Böylece makara baskıdan önceki gramını aşmaz.
        /// </summary>
        private static double EksiktenDus(IEnumerable<PrintJobFilament> satirlar, double gram)
        {
            foreach (PrintJobFilament f in satirlar)
            {
                if (gram <= 0)
                    break;
                double silinen = Math.Min(f.ShortGrams, gram);
                f.ShortGrams = Math.Round(f.ShortGrams - silinen, 2, MidpointRounding.AwayFromZero);
                gram -= silinen;
            }
            return Math.Round(Math.Max(0, gram), 2, MidpointRounding.AwayFromZero);
        }

        // ---------------------------------------------------------------
        // Yazıcıdan otomatik kaydedilen baskılar (Aşama 5.7–5.8)
        // ---------------------------------------------------------------

        /// <summary>Yazıcının bu görev numarasıyla otomatik kaydedilmiş baskı (filament satırlarıyla); yoksa null.</summary>
        public PrintJob? YazicidakiBaskiyiBul(string gorevNo)
        {
            if (string.IsNullOrWhiteSpace(gorevNo))
                return null;
            using var db = new AppDbContext();
            return db.PrintJobs
                .AsNoTracking()
                .Include(b => b.Filaments)
                .Where(b => b.PrinterTaskId == gorevNo)
                .OrderByDescending(b => b.Id)
                .FirstOrDefault();
        }

        /// <summary>Yazıcıdan otomatik kaydedilmiş, hâlâ "Basılıyor" görünen baskılar.</summary>
        public List<PrintJob> AcikYaziciBaskilari()
        {
            using var db = new AppDbContext();
            return db.PrintJobs
                .AsNoTracking()
                .Where(b => b.Status == PrintJob.Basiliyor && b.PrinterTaskId != "")
                .OrderBy(b => b.Id)
                .ToList();
        }

        /// <summary>
        /// "Basılıyor" kaydını kapatır. Kullanılan gram: tamamlanan (ve sonucu bilinmeyen) baskıda tahminin tamamı,
        /// başarısız / iptal edilende tahmin × yüzde. Yazıcıdan kaydedilen baskıda gramlar baskı başlarken
        /// düşülmüştür; kullanılmayan kısım makaralara geri eklenir (düşülmemiş satırda eksik kısım düşülür).
        /// Hepsi tek işlemde yapılır.
        /// </summary>
        public BaskiKayitSonucu BaskiyiBitir(int baskiId, string durum, double yuzde)
        {
            if (durum is not (PrintJob.Tamamlandi or PrintJob.Basarisiz or PrintJob.IptalEdildi or PrintJob.Bilinmiyor))
                throw new ArgumentException("Baskı sonucu geçersiz.", nameof(durum));

            using var db = new AppDbContext();
            using var islem = db.Database.BeginTransaction();

            PrintJob baski = db.PrintJobs
                .Include(b => b.Filaments).ThenInclude(f => f.Spool)
                .FirstOrDefault(b => b.Id == baskiId)
                ?? throw new InvalidOperationException("Baskı kaydı bulunamadı.");
            if (baski.Status != PrintJob.Basiliyor)
                throw new InvalidOperationException("Bu baskı zaten bitmiş.");

            double oran = durum switch
            {
                PrintJob.Tamamlandi or PrintJob.Bilinmiyor => 1,
                _ => double.IsFinite(yuzde) ? Math.Clamp(yuzde, 0, 100) / 100.0 : 0
            };

            var sonuc = new BaskiKayitSonucu { BaskiId = baski.Id };
            Dictionary<int, double> onceki = baski.Filaments.ToDictionary(f => f.Id, f => f.UsedGrams);
            foreach (PrintJobFilament f in baski.Filaments)
                f.UsedGrams = Math.Round(f.EstimatedGrams * oran, 2, MidpointRounding.AwayFromZero);
            foreach (var grup in baski.Filaments.Where(f => f.Spool != null).GroupBy(f => f.SpoolId))
            {
                Spool makara = grup.First().Spool!;
                double fark = Math.Round(grup.Sum(f => f.UsedGrams - onceki[f.Id]), 2, MidpointRounding.AwayFromZero);
                if (fark > 0)
                {
                    EksikYaz(grup, Dus(makara, fark, sonuc));
                }
                else if (fark < 0)
                {
                    double iade = EksiktenDus(grup, -fark);
                    GeriEkle(makara, iade);
                    sonuc.IadeEdilenGram += iade;
                }
            }

            baski.Status = durum;
            baski.FinishedAt = DateTime.Now;
            baski.ActualUsedGrams = Math.Round(baski.Filaments.Sum(f => f.UsedGrams), 2, MidpointRounding.AwayFromZero);
            sonuc.DusulenGram = baski.ActualUsedGrams;
            sonuc.IadeEdilenGram = Math.Round(sonuc.IadeEdilenGram, 2, MidpointRounding.AwayFromZero);

            db.SaveChanges();
            islem.Commit();
            return sonuc;
        }

        /// <summary>
        /// Baskı kaydını siler ve o baskıda düşülen gramları makaralara geri ekler
        /// (makara toplam ağırlığını aşmaz). Dosyası uygulamanın arşivindeyse (yazıcıdan indirildiyse) o da silinir.
        /// Kayıt yoksa false döner.
        /// </summary>
        public bool BaskiSil(int baskiId)
        {
            using var db = new AppDbContext();
            using var islem = db.Database.BeginTransaction();

            PrintJob? baski = db.PrintJobs
                .Include(b => b.Filaments).ThenInclude(f => f.Spool)
                .FirstOrDefault(b => b.Id == baskiId);
            if (baski == null)
                return false;

            foreach (var grup in baski.Filaments.Where(f => f.Spool != null).GroupBy(f => f.SpoolId))
                GeriEkle(grup.First().Spool!, Math.Max(0, grup.Sum(f => f.UsedGrams - f.ShortGrams)));

            db.PrintJobs.Remove(baski);   // filament satırları da silinir (cascade)
            db.SaveChanges();
            islem.Commit();

            // Yazıcıdan indirilen dosya da silinir; kullanıcının kendi seçtiği dosyaya dokunulmaz.
            BaskiArsivi.Sil(baski.FilePath);
            return true;
        }

        /// <summary>
        /// Arşiv klasörü değiştiyse (veriler taşındı ya da yedek geri yüklendi) baskı kayıtlarındaki dosya yollarını
        /// şimdiki arşiv klasörüne çevirir: yolu başka bir "baskilar" klasörünü gösteren ve dosyası şimdiki arşivde
        /// bulunan kayıtlar güncellenir. Kullanıcının kendi seçtiği dosyaların yollarına dokunulmaz.
        /// </summary>
        /// <returns>Yolu güncellenen kayıt sayısı.</returns>
        public int ArsivYollariniGuncelle()
        {
            using var db = new AppDbContext();
            int guncellenen = 0;
            foreach (PrintJob baski in db.PrintJobs.Where(b => b.FilePath != string.Empty).ToList())
            {
                if (BaskiArsivi.ArsivdeMi(baski.FilePath))
                    continue;
                string? klasor = Path.GetFileName(Path.GetDirectoryName(baski.FilePath));
                if (!string.Equals(klasor, BaskiArsivi.KlasorAdi, StringComparison.OrdinalIgnoreCase))
                    continue;
                string yeni = Path.Combine(BaskiArsivi.Klasor, Path.GetFileName(baski.FilePath));
                if (!File.Exists(yeni))
                    continue;
                baski.FilePath = yeni;
                guncellenen++;
            }
            if (guncellenen > 0)
                db.SaveChanges();
            return guncellenen;
        }

        // ---------------------------------------------------------------
        // "Yetecek mi?"
        // ---------------------------------------------------------------

        /// <summary>
        /// Her makara için gereken toplam gramı, güvenlik payını ve kalan gramı karşılaştırır.
        /// Aynı makaraya giden satırlar (ör. iki dosya filamenti aynı makaradan) toplanır.
        /// </summary>
        public static Dictionary<int, MakaraYeterliligi> Yeterlilik(
            IEnumerable<(int? MakaraId, double Gram)> satirlar,
            IReadOnlyDictionary<int, double> kalanGramlar,
            double guvenlikPayiYuzde)
        {
            double carpan = 1 + Math.Max(0, guvenlikPayiYuzde) / 100.0;
            var sonuc = new Dictionary<int, MakaraYeterliligi>();
            foreach (var grup in satirlar.Where(s => s.MakaraId is > 0).GroupBy(s => s.MakaraId!.Value))
            {
                double gereken = Math.Round(grup.Sum(s => Math.Max(0, s.Gram)), 2);
                double payli = Math.Round(gereken * carpan, 2);
                double kalan = kalanGramlar.TryGetValue(grup.Key, out double k) ? k : 0;

                YeterlilikDurumu durum = kalan + 1e-9 >= payli ? YeterlilikDurumu.Yeter
                    : kalan + 1e-9 >= gereken ? YeterlilikDurumu.Sinirda
                    : YeterlilikDurumu.Yetmez;

                sonuc[grup.Key] = new MakaraYeterliligi
                {
                    MakaraId = grup.Key,
                    Gereken = gereken,
                    PayliGereken = payli,
                    Kalan = kalan,
                    Durum = durum
                };
            }
            return sonuc;
        }

        /// <summary>Tüm satırların ortak sonucu: en kötü durum (Yetmez &gt; makara seçilmedi &gt; sınırda &gt; yeter).</summary>
        public static YeterlilikDurumu GenelDurum(IEnumerable<YeterlilikDurumu> durumlar)
        {
            var liste = durumlar.ToList();
            if (liste.Contains(YeterlilikDurumu.Yetmez)) return YeterlilikDurumu.Yetmez;
            if (liste.Count == 0 || liste.Contains(YeterlilikDurumu.MakaraSecilmedi)) return YeterlilikDurumu.MakaraSecilmedi;
            if (liste.Contains(YeterlilikDurumu.Sinirda)) return YeterlilikDurumu.Sinirda;
            return YeterlilikDurumu.Yeter;
        }

        // ---------------------------------------------------------------
        // Dosya filamenti → makara eşleştirme
        // ---------------------------------------------------------------

        /// <summary>
        /// Dosyadaki filamente en uygun makarayı önerir: tür aynı olmalı ve renk yakın olmalı;
        /// yazıcıda (AMS/harici) olan ve yeterli grama sahip makara öne çıkar. Uygun yoksa null.
        /// </summary>
        public static int? EnUygunMakara(string tur, string renkKodu, double gram, IEnumerable<Spool> makaralar)
        {
            int? enIyi = null;
            double enIyiPuan = double.MinValue;
            foreach (Spool m in makaralar)
            {
                int turPuani = TurPuani(tur, m.Material);
                if (turPuani == 0)
                    continue;

                double uzaklik = RenkUzakligi(renkKodu, m.ColorHex);
                if (uzaklik > 100)
                    continue;

                double puan = turPuani + (50 - uzaklik / 2);
                if (m.IsLoaded) puan += 30;   // yazıcıda takılı makara büyük olasılıkla kullanılacak olandır
                if (m.RemainingWeight >= gram) puan += 5;

                if (puan > enIyiPuan)
                {
                    enIyiPuan = puan;
                    enIyi = m.Id;
                }
            }
            return enIyi;
        }

        /// <summary>"PLA" ↔ "PLA High Speed" = 100, "PLA" ↔ "PLA+" = 80, "PLA" ↔ "ePLA-HS" = 60, uymuyorsa 0.</summary>
        public static int TurPuani(string tur, string malzeme)
        {
            string t = (tur ?? string.Empty).Trim().ToUpperInvariant();
            if (t.Length == 0)
                return 0;

            int puan = 0;
            foreach (string parca in (malzeme ?? string.Empty).ToUpperInvariant()
                         .Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (parca == t) return 100;
                if (parca.StartsWith(t, StringComparison.Ordinal)) puan = Math.Max(puan, 80);
                else if (t.Length >= 3 && parca.Contains(t, StringComparison.Ordinal)) puan = Math.Max(puan, 60);
            }
            return puan;
        }

        /// <summary>İki renk kodu arasındaki RGB uzaklığı (0 = aynı renk, en fazla ~441).</summary>
        public static double RenkUzakligi(string a, string b)
        {
            if (!SpoolService.RenkKoduGecerliMi(a) || !SpoolService.RenkKoduGecerliMi(b))
                return double.MaxValue;
            int x = Convert.ToInt32(a.TrimStart('#'), 16), y = Convert.ToInt32(b.TrimStart('#'), 16);
            int dr = ((x >> 16) & 0xFF) - ((y >> 16) & 0xFF);
            int dg = ((x >> 8) & 0xFF) - ((y >> 8) & 0xFF);
            int db = (x & 0xFF) - (y & 0xFF);
            return Math.Sqrt(dr * dr + dg * dg + db * db);
        }
    }
}
