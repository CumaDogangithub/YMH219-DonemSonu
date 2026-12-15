using FilamentDeposu.Services;

namespace FilamentDeposu.Tests
{
    /// <summary>AyarService: "Yetecek mi?" güvenlik payı ayarı; "tepside çalışıyor" bilgisinin bir kez gösterilmesi.</summary>
    [TestClass]
    public class AyarServisiTestleri : VeritabaniTesti
    {
        private readonly AyarService _ayarlar = new();

        [TestInitialize]
        public void Hazirla() => Makaralar.VeritabaniniHazirla();

        [TestMethod]
        public void VarsayilanPayYuzdeOn() =>
            Assert.AreEqual(10, _ayarlar.GuvenlikPayi());

        [TestMethod]
        public void PayKaydedilirVeOkunur()
        {
            _ayarlar.GuvenlikPayiniKaydet(15);
            Assert.AreEqual(15, _ayarlar.GuvenlikPayi());

            _ayarlar.GuvenlikPayiniKaydet(0);
            Assert.AreEqual(0, _ayarlar.GuvenlikPayi());
        }

        [DataTestMethod]
        [DataRow(60.0)]
        [DataRow(-1.0)]
        [DataRow(double.NaN)]
        public void GecersizPayReddedilir(double pay)
        {
            _ayarlar.GuvenlikPayiniKaydet(15);
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => _ayarlar.GuvenlikPayiniKaydet(pay));
            Assert.AreEqual(15, _ayarlar.GuvenlikPayi(), "eski değer korunur");
        }

        [TestMethod]
        public void TepsiBilgisiBirKezGosterilir()
        {
            Assert.IsFalse(_ayarlar.TepsiBilgisiGosterildi(), "yeni veritabanında gösterilmedi");

            _ayarlar.TepsiBilgisiGosterildiOlarakIsaretle();

            Assert.IsTrue(_ayarlar.TepsiBilgisiGosterildi());
            Assert.IsTrue(new AyarService().TepsiBilgisiGosterildi(), "veritabanında kalır");
            Assert.AreEqual(10, _ayarlar.GuvenlikPayi(), "güvenlik payına dokunulmaz");
        }
    }
}
