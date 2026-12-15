using FilamentDeposu.Services;

namespace FilamentDeposu.Tests
{
    /// <summary>TekKopya: uygulama ikinci kez açılınca yeni kopyanın çalışana haber verip kapanması.</summary>
    [TestClass]
    public class TekKopyaTestleri
    {
        // Her test kendi adını kullanır; bilgisayarda çalışan Filament Deposu'yla karışmaz.
        private readonly string _ad = "FilamentDeposuTest-" + Guid.NewGuid().ToString("N");

        private static void YalnizcaWindowsta()
        {
            if (!OperatingSystem.IsWindows())
                Assert.Inconclusive("Adlandırılmış olaylar (EventWaitHandle) yalnızca Windows'ta var; bu test yalnızca Windows'ta çalışır.");
        }

        [TestMethod]
        public void IkinciKopyaIlkDegildir()
        {
            YalnizcaWindowsta();
            using var ilk = new TekKopya(_ad);
            using var ikinci = new TekKopya(_ad);

            Assert.IsTrue(ilk.Ilk);
            Assert.IsFalse(ikinci.Ilk);
        }

        [TestMethod]
        public void IkinciKopyaIlkineHaberVerir()
        {
            YalnizcaWindowsta();
            using var haberGeldi = new ManualResetEventSlim();
            using var ilk = new TekKopya(_ad);
            int haberSayisi = 0;
            ilk.HaberGelince(() =>
            {
                Interlocked.Increment(ref haberSayisi);
                haberGeldi.Set();
            });

            using (var ikinci = new TekKopya(_ad))
                ikinci.IlkKopyayaHaberVer();

            Assert.IsTrue(haberGeldi.Wait(TimeSpan.FromSeconds(5)), "çalışan kopyaya haber gelmeli");
            Assert.AreEqual(1, haberSayisi);
        }

        [TestMethod]
        public void IlkKopyaKapaninceYenisiIlkOlur()
        {
            YalnizcaWindowsta();
            new TekKopya(_ad).Dispose();

            using var yeni = new TekKopya(_ad);

            Assert.IsTrue(yeni.Ilk);
        }

        [TestMethod]
        public void BaskaAdliUygulamaEngellemez()
        {
            YalnizcaWindowsta();
            using var ilk = new TekKopya(_ad);
            using var baska = new TekKopya(_ad + "-baska");

            Assert.IsTrue(baska.Ilk);
        }
    }
}
