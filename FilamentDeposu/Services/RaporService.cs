using FilamentDeposu.Data;
using FilamentDeposu.Models;
using Microsoft.EntityFrameworkCore;

namespace FilamentDeposu.Services
{
    /// <summary>Raporların kapsadığı dönem.</summary>
    public enum RaporDonemi
    {
        Son12Ay,
        TumZamanlar
    }

    /// <summary>Bir aydaki filament harcaması (grafikte bir sütun). <see cref="Ay"/> ayın ilk günüdür.</summary>
    public record AylikHarcama(DateTime Ay, double Gram, int BaskiSayisi)
    {
        private static readonly string[] AyAdlari =
            { "Oca", "Şub", "Mar", "Nis", "May", "Haz", "Tem", "Ağu", "Eyl", "Eki", "Kas", "Ara" };

        /// <summary>"Ara 2026"</summary>
        public string Etiket => $"{AyAdlari[Ay.Month - 1]} {Ay.Year}";
    }

    /// <summary>Dağılım grafiğinde bir dilim (malzeme ya da renk). Renk dilimlerinde <see cref="RenkKodu"/> doludur.</summary>
    public record Dilim(string Ad, double Gram, string RenkKodu = "");

    /// <summary>Bir baskı sonucu (Tamamlandı, Başarısız…), kaç baskı ve bu baskılarda harcanan gram.</summary>
    public record SonucDilimi(string Durum, string Ad, int Adet, double Gram);

    /// <summary>Raporlar penceresinde gösterilen her şey.</summary>
    public class BaskiRaporu
    {
        public RaporDonemi Donem { get; init; }
        /// <summary>Dönemin ilk günü; tüm zamanlarda boş.</summary>
        public DateTime? Baslangic { get; init; }
        public int BaskiSayisi { get; init; }
        public int TamamlananSayisi { get; init; }
        public int BasarisizSayisi { get; init; }
        public int IptalSayisi { get; init; }
        /// <summary>Şu an basılan (bitmemiş) baskılar; sonuç grafiğine ve oranlara girmez.</summary>
        public int SurenSayisi { get; init; }
        public double ToplamGram { get; init; }
        /// <summary>Başarısız ve iptal edilen baskılarda harcanan filament.</summary>
        public double BosaGidenGram { get; init; }
        /// <summary>Başarısız baskıların, sonucu belli baskılara (tamamlanan + başarısız + iptal) oranı (%); hiç yoksa boş.</summary>
        public double? BasarisizOrani { get; init; }
        /// <summary>İptal edilen baskıların aynı sayıya oranı (%); hiç yoksa boş.</summary>
        public double? IptalOrani { get; init; }
        public IReadOnlyList<AylikHarcama> Aylik { get; init; } = [];
        public IReadOnlyList<Dilim> Malzemeler { get; init; } = [];
        public IReadOnlyList<Dilim> Renkler { get; init; } = [];
        public IReadOnlyList<SonucDilimi> Sonuclar { get; init; } = [];

        /// <summary>Dışa aktarılan dosyalarda: "Son 12 ay (Oca 2026 – Ara 2026)", "Tüm zamanlar (Haz 2026 – Ara 2026)".</summary>
        public string DonemMetni
        {
            get
            {
                string ad = Donem == RaporDonemi.Son12Ay ? "Son 12 ay" : "Tüm zamanlar";
                if (Aylik.Count == 0)
                    return ad;
                string aralik = Aylik.Count == 1 ? Aylik[0].Etiket : $"{Aylik[0].Etiket} – {Aylik[^1].Etiket}";
                return $"{ad} ({aralik})";
            }
        }
    }

    /// <summary>
    /// Baskı geçmişinden rapor çıkarır: aylık harcanan gram, malzeme ve renk dağılımı (makaranın malzemesi ve rengiyle),
    /// baskı sonuçları ve başarısız baskı oranı. Harcanan gram, baskıdaki filament satırlarının kullanılan gramıdır
    /// (yarıda kalan baskıda kullanılan kadarı).
    /// </summary>
    public class RaporService
    {
        /// <summary>Dağılım grafiğinde en fazla bu kadar dilim olur; gerisi "Diğer" dilimine toplanır.</summary>
        public const int EnFazlaDilim = 8;
        public const string Diger = "Diğer";
        public const string DigerRengi = "#D1D5DB";

        /// <param name="simdi">Testler sabit bir tarih verir.</param>
        public BaskiRaporu RaporOlustur(RaporDonemi donem, DateTime? simdi = null)
        {
            DateTime bugun = simdi ?? DateTime.Now;
            DateTime buAy = new(bugun.Year, bugun.Month, 1);
            DateTime? baslangic = donem == RaporDonemi.Son12Ay ? buAy.AddMonths(-11) : null;

            List<PrintJob> baskilar;
            using (var db = new AppDbContext())
            {
                IQueryable<PrintJob> sorgu = db.PrintJobs.AsNoTracking()
                    .Include(b => b.Filaments).ThenInclude(f => f.Spool);
                if (baslangic is DateTime ilkGun)
                    sorgu = sorgu.Where(b => b.PrintDate >= ilkGun);
                baskilar = sorgu.ToList();
            }

            int Say(string durum) => baskilar.Count(b => b.Status == durum);
            int tamamlanan = Say(PrintJob.Tamamlandi);
            int basarisiz = Say(PrintJob.Basarisiz);
            int iptal = Say(PrintJob.IptalEdildi);
            int sonucuBelli = tamamlanan + basarisiz + iptal;

            return new BaskiRaporu
            {
                Donem = donem,
                Baslangic = baslangic,
                BaskiSayisi = baskilar.Count,
                TamamlananSayisi = tamamlanan,
                BasarisizSayisi = basarisiz,
                IptalSayisi = iptal,
                SurenSayisi = Say(PrintJob.Basiliyor),
                ToplamGram = Yuvarla(baskilar.Sum(Gram)),
                BosaGidenGram = Yuvarla(baskilar
                    .Where(b => b.Status is PrintJob.Basarisiz or PrintJob.IptalEdildi)
                    .Sum(Gram)),
                BasarisizOrani = sonucuBelli > 0 ? Math.Round(basarisiz * 100.0 / sonucuBelli, 1) : null,
                IptalOrani = sonucuBelli > 0 ? Math.Round(iptal * 100.0 / sonucuBelli, 1) : null,
                Aylik = AylaraBol(baskilar, baslangic ?? IlkAy(baskilar, buAy), buAy),
                Malzemeler = Dagilim(baskilar, f => Malzeme(f), f => string.Empty),
                Renkler = Dagilim(baskilar, f => RenkAdi(f), f => RenkKodu(f)),
                Sonuclar = Sonuclar(baskilar)
            };
        }

        /// <summary>Baskıda harcanan gram: filament satırlarının toplamı (satırı olmayan eski kayıtta baskının toplamı).</summary>
        private static double Gram(PrintJob b) => b.Filaments.Count > 0 ? b.Filaments.Sum(f => f.UsedGrams) : b.ActualUsedGrams;

        private static DateTime IlkAy(List<PrintJob> baskilar, DateTime buAy)
        {
            if (baskilar.Count == 0)
                return buAy;
            DateTime ilk = baskilar.Min(b => b.PrintDate);
            DateTime ay = new(ilk.Year, ilk.Month, 1);
            return ay < buAy ? ay : buAy;
        }

        /// <summary>İlk aydan bu aya kadar her ay bir sütun (baskı olmayan ay 0 g).</summary>
        private static List<AylikHarcama> AylaraBol(List<PrintJob> baskilar, DateTime ilkAy, DateTime buAy)
        {
            var aylar = new List<AylikHarcama>();
            for (DateTime ay = ilkAy; ay <= buAy; ay = ay.AddMonths(1))
            {
                List<PrintJob> oAy = baskilar.Where(b => b.PrintDate.Year == ay.Year && b.PrintDate.Month == ay.Month).ToList();
                aylar.Add(new AylikHarcama(ay, Yuvarla(oAy.Sum(Gram)), oAy.Count));
            }
            return aylar;
        }

        /// <summary>Filament satırlarını gruplar, grama göre büyükten küçüğe sıralar; fazlası "Diğer" olur.</summary>
        private static List<Dilim> Dagilim(List<PrintJob> baskilar, Func<PrintJobFilament, string> ad,
                                           Func<PrintJobFilament, string> renk)
        {
            List<Dilim> dilimler = baskilar
                .SelectMany(b => b.Filaments)
                .Where(f => f.UsedGrams > 0)
                .GroupBy(f => ad(f), StringComparer.CurrentCultureIgnoreCase)
                .Select(g => new Dilim(
                    g.Key,
                    Yuvarla(g.Sum(f => f.UsedGrams)),
                    // Aynı adlı farklı tonlar (ör. iki markanın "Kırmızı"sı): en çok kullanılanın rengi
                    g.GroupBy(renk).OrderByDescending(r => r.Sum(f => f.UsedGrams)).First().Key))
                .OrderByDescending(d => d.Gram)
                .ThenBy(d => d.Ad, StringComparer.CurrentCulture)
                .ToList();

            if (dilimler.Count <= EnFazlaDilim)
                return dilimler;
            List<Dilim> ilkler = dilimler.Take(EnFazlaDilim - 1).ToList();
            double kalan = dilimler.Skip(EnFazlaDilim - 1).Sum(d => d.Gram);
            ilkler.Add(new Dilim(Diger, Yuvarla(kalan), dilimler[0].RenkKodu.Length > 0 ? DigerRengi : string.Empty));
            return ilkler;
        }

        /// <summary>Makaranın malzemesi ("PLA+", "PETG"); makara yoksa dosyadaki tür.</summary>
        private static string Malzeme(PrintJobFilament f)
        {
            string malzeme = f.Spool?.Material.Trim() ?? string.Empty;
            if (malzeme.Length == 0)
                malzeme = f.Type.Trim();
            return malzeme.Length > 0 ? malzeme : "Bilinmiyor";
        }

        /// <summary>Makaranın renk adı; adı yoksa renk kodu.</summary>
        private static string RenkAdi(PrintJobFilament f) => f.Spool?.ColorLabel.Trim() is { Length: > 0 } ad ? ad : RenkKodu(f);

        private static string RenkKodu(PrintJobFilament f)
        {
            string kod = f.Spool?.ColorHex ?? f.ColorHex;
            return string.IsNullOrWhiteSpace(kod) ? "#FFFFFF" : kod.Trim().ToUpperInvariant();
        }

        /// <summary>Bitmiş baskıların sonuçları (sürenler hariç), sabit sırayla; hiç olmayan sonuç yazılmaz.</summary>
        private static List<SonucDilimi> Sonuclar(List<PrintJob> baskilar)
        {
            string[] sira = { PrintJob.Tamamlandi, PrintJob.Basarisiz, PrintJob.IptalEdildi, PrintJob.Bilinmiyor };
            return sira
                .Select(durum => (Durum: durum, Baskilar: baskilar.Where(b => b.Status == durum).ToList()))
                .Where(s => s.Baskilar.Count > 0)
                .Select(s => new SonucDilimi(s.Durum, BaskiService.DurumMetni(s.Durum), s.Baskilar.Count,
                                             Yuvarla(s.Baskilar.Sum(Gram))))
                .ToList();
        }

        private static double Yuvarla(double gram) => Math.Round(gram, 2, MidpointRounding.AwayFromZero);
    }
}
