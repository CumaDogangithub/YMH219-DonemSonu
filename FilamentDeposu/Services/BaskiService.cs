using System.ComponentModel;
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
        public List<BaskiFilamentGirdisi> Filamentler { get; set; } = new();
    }

    /// <summary>Kayıt sonrası kullanıcıya söylenecekler.</summary>
    public class BaskiKayitSonucu
    {
        public int BaskiId { get; set; }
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

            var sonuc = new BaskiKayitSonucu();
            foreach (var grup in b.Filamentler.GroupBy(f => f.MakaraId))
            {
                Spool makara = makaralar[grup.Key];
                double harcanan = grup.Sum(f => f.KullanilanGram);
                double once = makara.RemainingWeight;
                double sonra = once - harcanan;

                makara.RemainingWeight = Math.Max(0, Math.Round(sonra, 2, MidpointRounding.AwayFromZero));
                if (sonra < 0)
                    sonuc.Yetmeyenler.Add($"{makara.DisplayName} ({makara.ColorLabel})");
                else if (makara.RemainingWeight < Spool.AzKalanSiniriGram && once >= Spool.AzKalanSiniriGram)
                    sonuc.AzKalanlar.Add($"{makara.DisplayName} ({makara.ColorLabel})");
            }

            db.SaveChanges();
            islem.Commit();
            sonuc.BaskiId = baski.Id;
            return sonuc;
        }

        /// <summary>
        /// Baskı kaydını siler ve o baskıda düşülen gramları makaralara geri ekler
        /// (makara toplam ağırlığını aşmaz). Kayıt yoksa false döner.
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
            {
                Spool makara = grup.First().Spool!;
                double geri = grup.Sum(f => f.UsedGrams);
                makara.RemainingWeight = Math.Min(makara.InitialWeight, Math.Round(makara.RemainingWeight + geri, 2, MidpointRounding.AwayFromZero));
            }

            db.PrintJobs.Remove(baski);   // filament satırları da silinir (cascade)
            db.SaveChanges();
            islem.Commit();
            return true;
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
