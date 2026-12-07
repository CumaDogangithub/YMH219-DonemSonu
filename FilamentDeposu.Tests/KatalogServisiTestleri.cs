using System.Globalization;
using FilamentDeposu.Data;
using FilamentDeposu.Models;
using FilamentDeposu.Services;

namespace FilamentDeposu.Tests
{
    /// <summary>KatalogService ve FilamentKatalogu: marka/malzeme listeleri ve özel ekleme.</summary>
    [TestClass]
    public class KatalogServisiTestleri : VeritabaniTesti
    {
        private readonly KatalogService _katalog = new();

        [TestInitialize]
        public void Hazirla() => Makaralar.VeritabaniniHazirla();

        [TestMethod]
        public void MarkalarHazirListeVeKullanilanlardanOlusurVeSiralidir()
        {
            Makaralar.Ekle(Sablon("Yerli Marka", "PLA", "#000000", 1000, 1000));

            List<string> markalar = _katalog.Markalar();

            CollectionAssert.Contains(markalar, "Bambu Lab");
            CollectionAssert.Contains(markalar, "Sunlu");
            CollectionAssert.Contains(markalar, "Yerli Marka", "makarada kullanılan marka listeye girer");
            var turkce = StringComparer.Create(new CultureInfo("tr-TR"), ignoreCase: true);
            CollectionAssert.AreEqual(markalar.OrderBy(m => m, turkce).ToList(), markalar, "alfabetik (Türkçe) sıralı");
        }

        [TestMethod]
        public void OzelMarkaBirKezEklenir()
        {
            Assert.AreEqual("Fila Mentum", _katalog.MarkaEkle("  Fila   Mentum "), "fazla boşluklar temizlenir");
            Assert.AreEqual("Fila Mentum", _katalog.MarkaEkle("fila mentum"), "var olan marka tekrar eklenmez");
            Assert.AreEqual("Bambu Lab", _katalog.MarkaEkle("BAMBU LAB"), "hazır listedeki yazılış döner");

            Assert.AreEqual(1, _katalog.Markalar().Count(m => m == "Fila Mentum"));
            using var db = new AppDbContext();
            Assert.AreEqual(1, db.CatalogEntries.Count());
        }

        [TestMethod]
        public void OzelMalzemeYalnizcaKendiMarkasindaGorunur()
        {
            _katalog.MarkaEkle("Fila Mentum");
            CollectionAssert.Contains(_katalog.Malzemeler("Fila Mentum"), "PETG", "bilinmeyen markada hazır malzemeler önerilir");

            Assert.AreEqual("PLA Ultra", _katalog.MalzemeEkle("fila mentum", "PLA  Ultra"));
            CollectionAssert.Contains(_katalog.Malzemeler("Fila Mentum"), "PLA Ultra");
            CollectionAssert.DoesNotContain(_katalog.Malzemeler("Sunlu"), "PLA Ultra");
            Assert.AreEqual("PETG", _katalog.MalzemeEkle("Sunlu", "petg"), "var olan malzeme tekrar eklenmez");
        }

        [TestMethod]
        public void BosVeUzunAdlarReddedilir()
        {
            var bos = Assert.ThrowsException<ArgumentException>(() => _katalog.MarkaEkle("   "));
            Assert.AreEqual("Marka adı boş olamaz.", bos.Message);
            Assert.ThrowsException<ArgumentException>(() => _katalog.MarkaEkle(new string('x', KatalogService.AdUzunlugu + 1)));
            Assert.ThrowsException<ArgumentException>(() => _katalog.MalzemeEkle("Sunlu", " "));
        }

        [TestMethod]
        public void HazirKatalogBuyukKucukHarfDuyarsizdir()
        {
            CollectionAssert.Contains(FilamentKatalogu.Malzemeler("generic").ToList(), "PLA High Speed");
            CollectionAssert.Contains(FilamentKatalogu.Malzemeler("Bilinmeyen Marka").ToList(), "PETG", "bilinmeyen markada tüm malzemeler");
            Assert.AreEqual("Siyah", FilamentKatalogu.RenkAdiniBul("#000000"));
            Assert.AreEqual("#2850E0", FilamentKatalogu.RenkKodunuBul("mavi"));
        }
    }
}
