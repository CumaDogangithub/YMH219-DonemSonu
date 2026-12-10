using FilamentDeposu.Models;

namespace FilamentDeposu.Tests
{
    /// <summary>YaziciKonumu: rafta / harici / AMS A1–D4 kuralları.</summary>
    [TestClass]
    public class YaziciKonumuTestleri
    {
        [TestMethod]
        public void OnAltiAmsYuvasiVardir()
        {
            List<string> yuvalar = YaziciKonumu.AmsYuvalari.ToList();
            Assert.AreEqual(16, yuvalar.Count);
            Assert.AreEqual("A1", yuvalar.First());
            Assert.AreEqual("D4", yuvalar.Last());
        }

        [DataTestMethod]
        [DataRow("", true)]
        [DataRow("EXT", true)]
        [DataRow("b3", true)]
        [DataRow(" a1 ", true)]
        [DataRow("E1", false)]
        [DataRow("A5", false)]
        [DataRow("Z9", false)]
        public void KonumDogrulanir(string konum, bool gecerli) =>
            Assert.AreEqual(gecerli, YaziciKonumu.GecerliMi(konum));

        [DataTestMethod]
        [DataRow("", "Rafta", "Rafta")]
        [DataRow("ext", "Harici", "Harici makara")]
        [DataRow("a2", "AMS A2", "AMS A · yuva 2")]
        [DataRow("C4", "AMS C4", "AMS C · yuva 4")]
        public void KonumAdlari(string konum, string kisa, string uzun)
        {
            Assert.AreEqual(kisa, YaziciKonumu.KisaAd(konum));
            Assert.AreEqual(uzun, YaziciKonumu.UzunAd(konum));
        }

        [TestMethod]
        public void YalnizcaAmsYuvalariAmsSayilir()
        {
            Assert.IsTrue(YaziciKonumu.AmsMi("d4"));
            Assert.IsFalse(YaziciKonumu.AmsMi(YaziciKonumu.Harici));
            Assert.IsFalse(YaziciKonumu.AmsMi(YaziciKonumu.Raf));
            Assert.AreEqual("B2", YaziciKonumu.Duzenle(" b2 "));
        }
    }
}
