using FilamentDeposu.Services;

namespace FilamentDeposu.Tests
{
    /// <summary>AyarService: "Yetecek mi?" güvenlik payı ayarı.</summary>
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
    }
}
