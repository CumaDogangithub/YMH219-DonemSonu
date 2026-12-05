using FilamentDeposu.Data;
using FilamentDeposu.Models;
using Microsoft.EntityFrameworkCore;

namespace FilamentDeposu.Services
{
    /// <summary>
    /// Marka / malzeme seçim kutularının listeleri.
    /// Liste = hazır katalog (FilamentKatalogu) + kullanıcının "+" ile eklediği özel kayıtlar
    ///         + daha önce makara eklerken kullanılmış marka/malzemeler.
    /// </summary>
    public class KatalogService
    {
        public const int AdUzunlugu = 40;

        private static readonly StringComparer Karsilastirici = StringComparer.Create(new System.Globalization.CultureInfo("tr-TR"), ignoreCase: true);

        public List<string> Markalar()
        {
            using var db = new AppDbContext();
            var ozel = db.CatalogEntries.AsNoTracking().Select(k => k.Brand).ToList();
            var kullanilan = db.Spools.AsNoTracking().Select(s => s.Brand).Distinct().ToList();
            return Birlestir(FilamentKatalogu.Markalar.Concat(ozel).Concat(kullanilan));
        }

        public List<string> Malzemeler(string marka)
        {
            marka = marka.Trim();
            if (marka.Length == 0)
                return new List<string>();

            using var db = new AppDbContext();
            var ozel = db.CatalogEntries.AsNoTracking()
                .Where(k => k.Material != "")
                .Select(k => new { k.Brand, k.Material })
                .ToList()
                .Where(k => Karsilastirici.Equals(k.Brand, marka))
                .Select(k => k.Material);
            var kullanilan = db.Spools.AsNoTracking()
                .Select(s => new { s.Brand, s.Material })
                .Distinct()
                .ToList()
                .Where(s => Karsilastirici.Equals(s.Brand, marka))
                .Select(s => s.Material);

            return Birlestir(FilamentKatalogu.Malzemeler(marka).Concat(ozel).Concat(kullanilan));
        }

        /// <summary>Listede olmayan markayı kalıcı olarak ekler; zaten varsa listedeki yazılışını döndürür.</summary>
        public string MarkaEkle(string ad)
        {
            ad = AdiDuzenle(ad);
            AdiDogrula(ad, "Marka");

            string? mevcut = Markalar().FirstOrDefault(m => Karsilastirici.Equals(m, ad));
            if (mevcut != null)
                return mevcut;

            using var db = new AppDbContext();
            db.CatalogEntries.Add(new CatalogEntry { Brand = ad, Material = string.Empty, CreatedAt = DateTime.Now });
            db.SaveChanges();
            return ad;
        }

        /// <summary>Markanın listesinde olmayan malzemeyi kalıcı olarak ekler; zaten varsa listedeki yazılışını döndürür.</summary>
        public string MalzemeEkle(string marka, string ad)
        {
            marka = AdiDuzenle(marka);
            ad = AdiDuzenle(ad);
            AdiDogrula(marka, "Marka");
            AdiDogrula(ad, "Malzeme");

            string? mevcut = Malzemeler(marka).FirstOrDefault(m => Karsilastirici.Equals(m, ad));
            if (mevcut != null)
                return mevcut;

            using var db = new AppDbContext();
            db.CatalogEntries.Add(new CatalogEntry { Brand = marka, Material = ad, CreatedAt = DateTime.Now });
            db.SaveChanges();
            return ad;
        }

        /// <summary>Ad uygun değilse kullanıcıya gösterilecek mesaj, uygunsa null.</summary>
        public static string? AdHatasi(string? ad, string neyin)
        {
            string duzgun = AdiDuzenle(ad);
            if (duzgun.Length == 0) return $"{neyin} adı boş olamaz.";
            if (duzgun.Length > AdUzunlugu) return $"{neyin} adı en fazla {AdUzunlugu} karakter olabilir.";
            return null;
        }

        private static void AdiDogrula(string ad, string neyin)
        {
            string? hata = AdHatasi(ad, neyin);
            if (hata != null)
                throw new ArgumentException(hata);
        }

        /// <summary>Baştaki/sondaki ve aradaki fazla boşlukları temizler.</summary>
        private static string AdiDuzenle(string? ad) =>
            string.Join(' ', (ad ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

        /// <summary>Boşları atar, büyük/küçük harf farkı olan tekrarları birleştirir, alfabetik sıralar.</summary>
        private static List<string> Birlestir(IEnumerable<string> adlar)
        {
            var sonuc = new List<string>();
            foreach (string ad in adlar.Select(AdiDuzenle).Where(a => a.Length > 0))
                if (!sonuc.Contains(ad, Karsilastirici))
                    sonuc.Add(ad);
            sonuc.Sort(Karsilastirici);
            return sonuc;
        }
    }
}
