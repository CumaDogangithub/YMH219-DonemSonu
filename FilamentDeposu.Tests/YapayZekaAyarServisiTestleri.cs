using FilamentDeposu.Data;
using FilamentDeposu.Models;
using FilamentDeposu.Services;

namespace FilamentDeposu.Tests
{
    /// <summary>Yapay zeka ayarları: model adı, API anahtarının doğrulanması ve şifreli saklanması.</summary>
    [TestClass]
    public class YapayZekaAyarServisiTestleri : VeritabaniTesti
    {
        private const string Anahtar = "deneme-anahtari-456";
        private readonly YapayZekaAyarService _ayarlar = new();

        [TestInitialize]
        public void Hazirla() => Makaralar.VeritabaniniHazirla();

        private static void YalnizcaWindows()
        {
            if (!OperatingSystem.IsWindows())
                Assert.Inconclusive("API anahtarı Windows DPAPI ile şifrelenir; bu test yalnızca Windows'ta çalışır.");
        }

        /// <summary>Ayar tablosuna doğrudan yazar (bozuk ya da elle değiştirilmiş kaydı denemek için).</summary>
        private static void DegerYaz(string ayar, string deger)
        {
            using var db = new AppDbContext();
            db.AppSettings.Add(new AppSetting { Key = ayar, Value = deger });
            db.SaveChanges();
        }

        private static string? KayitliDeger(string ayar)
        {
            using var db = new AppDbContext();
            return db.AppSettings.Find(ayar)?.Value;
        }

        [TestMethod]
        public void HicAyarYokkenVarsayilanModelVeAnahtarsiz()
        {
            Assert.AreEqual(GeminiSaglayici.VarsayilanModel, _ayarlar.Model());
            Assert.IsFalse(_ayarlar.AnahtarVar);
        }

        [TestMethod]
        public void AnahtarYokkenSaglayiciOlusturulamaz()
        {
            YapayZekaHatasi hata = Assert.ThrowsException<YapayZekaHatasi>(() => _ayarlar.SaglayiciOlustur());

            Assert.AreEqual(GeminiSaglayici.AnahtarYokMesaji, hata.Message);
        }

        [TestMethod]
        public void ModelAnahtarsizDaKaydedilir()
        {
            _ayarlar.Kaydet(null, "  gemini-3.5-flash-lite ");

            Assert.AreEqual("gemini-3.5-flash-lite", _ayarlar.Model());
            Assert.IsFalse(_ayarlar.AnahtarVar);
        }

        [DataTestMethod]
        [DataRow(null, "boş olamaz")]
        [DataRow("  ", "boş olamaz")]
        [DataRow("gemini 3", "yalnızca harf")]
        [DataRow("model/../x", "yalnızca harf")]
        [DataRow("gemini-3.8-flash", null)]
        public void ModelAdiDogrulanir(string? model, string? beklenen)
        {
            string? hata = YapayZekaAyarService.ModelHatasi(model);

            if (beklenen == null)
                Assert.IsNull(hata);
            else
                StringAssert.Contains(hata!, beklenen);
        }

        [DataTestMethod]
        [DataRow("", "boş olamaz")]
        [DataRow("iki parca", "boşluk olamaz")]
        [DataRow("AQ.ornek-Anahtar_123", null)]
        public void AnahtarDogrulanir(string anahtar, string? beklenen)
        {
            string? hata = YapayZekaAyarService.AnahtarHatasi(anahtar);

            if (beklenen == null)
                Assert.IsNull(hata);
            else
                StringAssert.Contains(hata!, beklenen);
        }

        [TestMethod]
        public void CokUzunAnahtarVeModelKabulEdilmez()
        {
            StringAssert.Contains(YapayZekaAyarService.AnahtarHatasi(new string('a', YapayZekaAyarService.EnFazlaAnahtarUzunlugu + 1))!, "en fazla");
            StringAssert.Contains(YapayZekaAyarService.ModelHatasi(new string('a', YapayZekaAyarService.EnFazlaModelUzunlugu + 1))!, "en fazla");
        }

        [TestMethod]
        public void GecersizModelleHicbirSeyKaydedilmez()
        {
            Assert.ThrowsException<ArgumentException>(() => _ayarlar.Kaydet(Anahtar, "geçersiz model"));

            Assert.IsFalse(_ayarlar.AnahtarVar);
            Assert.IsNull(KayitliDeger(YapayZekaAyarService.ModelAyari));
        }

        [TestMethod]
        public void KayitliModelBozuksaVarsayilanKullanilir()
        {
            DegerYaz(YapayZekaAyarService.ModelAyari, "bozuk model adı");

            Assert.AreEqual(GeminiSaglayici.VarsayilanModel, _ayarlar.Model());
        }

        [TestMethod]
        public void AnahtarSifreliSaklanirVeSaglayiciyaCozulerekVerilir()
        {
            YalnizcaWindows();

            _ayarlar.Kaydet("  " + Anahtar + " ", "gemini-3.5-flash-lite");

            Assert.IsTrue(_ayarlar.AnahtarVar);
            string kayitli = KayitliDeger(YapayZekaAyarService.AnahtarAyari)!;
            Assert.IsFalse(kayitli.Contains(Anahtar), "veritabanında düz metin tutulmaz");
            Assert.AreEqual(Anahtar, ErisimKoduSifreleme.Coz(kayitli));
            var saglayici = (GeminiSaglayici)_ayarlar.SaglayiciOlustur();
            Assert.AreEqual("gemini-3.5-flash-lite", saglayici.Model);
        }

        [TestMethod]
        public void BosAnahtarlaKaydedinceEskiAnahtarKalir()
        {
            YalnizcaWindows();
            _ayarlar.Kaydet(Anahtar, GeminiSaglayici.VarsayilanModel);
            string onceki = KayitliDeger(YapayZekaAyarService.AnahtarAyari)!;

            _ayarlar.Kaydet("  ", "gemini-3.5-flash-lite");

            Assert.AreEqual(onceki, KayitliDeger(YapayZekaAyarService.AnahtarAyari));
            Assert.AreEqual("gemini-3.5-flash-lite", _ayarlar.Model());
        }

        [TestMethod]
        public void AnahtarSilinebilir()
        {
            YalnizcaWindows();
            _ayarlar.Kaydet(Anahtar, GeminiSaglayici.VarsayilanModel);

            _ayarlar.AnahtariSil();

            Assert.IsFalse(_ayarlar.AnahtarVar);
            Assert.ThrowsException<YapayZekaHatasi>(() => _ayarlar.SaglayiciOlustur());
        }

        [TestMethod]
        public void CozulemeyenAnahtarYenidenGirilmesiIstenir()
        {
            YalnizcaWindows();
            DegerYaz(YapayZekaAyarService.AnahtarAyari, "bu-sifreli-deger-degil");

            YapayZekaHatasi hata = Assert.ThrowsException<YapayZekaHatasi>(() => _ayarlar.SaglayiciOlustur());

            StringAssert.Contains(hata.Message, "çözülemedi");
        }
    }
}
