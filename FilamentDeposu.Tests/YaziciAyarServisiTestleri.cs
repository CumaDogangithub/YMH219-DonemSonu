using FilamentDeposu.Data;
using FilamentDeposu.Services;
using Microsoft.EntityFrameworkCore;

namespace FilamentDeposu.Tests
{
    /// <summary>YaziciAyarService: yazıcı bağlantı ayarlarının doğrulanması ve erişim kodunun şifreli saklanması.</summary>
    [TestClass]
    public class YaziciAyarServisiTestleri : VeritabaniTesti
    {
        private const string Ip = "192.168.1.104";
        private const string Seri = "20P6TEST0000001";
        private const string Kod = "12345678";

        private readonly YaziciAyarService _ayarlar = new();

        [TestInitialize]
        public void Hazirla() => Makaralar.VeritabaniniHazirla();

        private static YaziciAyarlari Ayar(string ip, string seri, string kod) =>
            new() { IpAdresi = ip, SeriNo = seri, ErisimKodu = kod };

        private static void YalnizcaWindowsta()
        {
            if (!OperatingSystem.IsWindows())
                Assert.Inconclusive("Erişim kodu Windows DPAPI ile şifrelenir; bu test yalnızca Windows'ta çalışır.");
        }

        [TestMethod]
        public void GecerliVeBosAyarKabulEdilir()
        {
            Assert.IsNull(YaziciAyarService.DogrulamaHatasi(Ayar(Ip, Seri, Kod)));
            Assert.IsNull(YaziciAyarService.DogrulamaHatasi(Ayar(" 192.168.1.104 ", " 20p6test0000001 ", " 12345678 ")), "boşluk ve küçük harf düzeltilir");
            Assert.IsNull(YaziciAyarService.DogrulamaHatasi(Ayar("", " ", "")), "hiçbiri girilmemişse yazıcı kullanılmıyor demektir");
        }

        [DataTestMethod]
        [DataRow("192.168.1.104", "", "12345678", "üçü de")]
        [DataRow("192.168.1", Seri, Kod, "IP adresi")]
        [DataRow("300.168.1.104", Seri, Kod, "IP adresi")]
        [DataRow("yazici.local", Seri, Kod, "IP adresi")]
        [DataRow(Ip, "20P6-BJ65", Kod, "Seri numarası")]
        [DataRow(Ip, "ABC", Kod, "Seri numarası")]
        [DataRow(Ip, Seri, "12", "Erişim kodu")]
        [DataRow(Ip, Seri, "1234 5678", "Erişim kodu")]
        public void HataliAyarReddedilir(string ip, string seri, string kod, string beklenen)
        {
            string? hata = YaziciAyarService.DogrulamaHatasi(Ayar(ip, seri, kod));
            Assert.IsNotNull(hata);
            StringAssert.Contains(hata, beklenen);
            Assert.ThrowsException<ArgumentException>(() => _ayarlar.Kaydet(Ayar(ip, seri, kod)));

            using var db = new AppDbContext();
            Assert.AreEqual(0, db.PrinterConfigs.Count(), "hatalı ayar kaydedilmez");
        }

        [TestMethod]
        public void DuzenleBosluklariAtarVeSeriyiBuyukHarfYapar()
        {
            YaziciAyarlari a = YaziciAyarService.Duzenle(Ayar(" 192.168.1.104 ", " 20p6test0000001 ", " 12345678 "));
            Assert.AreEqual(Ip, a.IpAdresi);
            Assert.AreEqual(Seri, a.SeriNo);
            Assert.AreEqual(Kod, a.ErisimKodu);
            Assert.IsTrue(a.Tamam);
            Assert.AreEqual(YaziciBaglantisi.Port, a.Port);
        }

        [TestMethod]
        public void HicAyarYoksaBosDoner()
        {
            YaziciAyarlari a = _ayarlar.Getir();
            Assert.IsTrue(a.Bos);
            Assert.IsFalse(a.Tamam);
            Assert.IsFalse(a.ErisimKoduOkunamadi);
        }

        [TestMethod]
        public void AyarKaydedilirVeErisimKoduDuzMetinTutulmaz()
        {
            YalnizcaWindowsta();
            _ayarlar.Kaydet(Ayar(" 192.168.1.104 ", "20p6test0000001", Kod));

            YaziciAyarlari okunan = _ayarlar.Getir();
            Assert.AreEqual(Ip, okunan.IpAdresi);
            Assert.AreEqual(Seri, okunan.SeriNo);
            Assert.AreEqual(Kod, okunan.ErisimKodu);
            Assert.IsFalse(okunan.ErisimKoduOkunamadi);

            using var db = new AppDbContext();
            string saklanan = db.Database.SqlQueryRaw<string>("SELECT AccessCode AS Value FROM PrinterConfigs").Single();
            Assert.AreNotEqual(Kod, saklanan);
            Assert.IsFalse(saklanan.Contains(Kod), "veritabanında erişim kodu düz metin olmamalı");
        }

        [TestMethod]
        public void IkinciKayitAyniSatiriGunceller()
        {
            YalnizcaWindowsta();
            _ayarlar.Kaydet(Ayar(Ip, Seri, Kod));
            _ayarlar.Kaydet(Ayar("192.168.1.105", Seri, "87654321"));

            using var db = new AppDbContext();
            Assert.AreEqual(1, db.PrinterConfigs.Count());
            Assert.AreEqual("192.168.1.105", _ayarlar.Getir().IpAdresi);
            Assert.AreEqual("87654321", _ayarlar.Getir().ErisimKodu);
        }

        [TestMethod]
        public void BosKayitYaziciBaglantisiniKaldirir()
        {
            YalnizcaWindowsta();
            _ayarlar.Kaydet(Ayar(Ip, Seri, Kod));
            _ayarlar.Kaydet(Ayar("", "", ""));

            using var db = new AppDbContext();
            Assert.AreEqual(0, db.PrinterConfigs.Count());
            Assert.IsTrue(_ayarlar.Getir().Bos);
        }

        [TestMethod]
        public void CozulemeyenErisimKoduBildirilir()
        {
            // Başka bir bilgisayardan/kullanıcıdan gelen ya da bozulmuş kayıt
            SqlCalistir($"INSERT INTO PrinterConfigs (Name, IpAddress, AccessCode, SerialNumber) VALUES ('Bambu Lab', '{Ip}', 'bozuk!', '{Seri}')");

            YaziciAyarlari a = _ayarlar.Getir();
            Assert.IsTrue(a.ErisimKoduOkunamadi);
            Assert.AreEqual(string.Empty, a.ErisimKodu);
            Assert.AreEqual(Ip, a.IpAdresi, "diğer alanlar okunur");
            Assert.IsFalse(a.Tamam, "kod çözülemezse bağlanılmaz");
        }
    }
}
