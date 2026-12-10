namespace FilamentDeposu.Tests
{
    /// <summary>RenkDonusumu: hex renk seçicinin RGB ⇄ HSV dönüşümü kayıpsız olmalı.</summary>
    [TestClass]
    public class RenkDonusumuTestleri
    {
        [TestMethod]
        public void HexHsvHexGidisDonusuBirebirdir()
        {
            var denenecek = Models.FilamentKatalogu.Renkler.Select(r => r.Kod).ToList();
            denenecek.AddRange(new[] { "#000000", "#FFFFFF", "#808080", "#010101", "#FEFEFE", "#FF0000", "#00FF00", "#0000FF" });
            var rastgele = new Random(42);
            for (int i = 0; i < 5000; i++)
                denenecek.Add($"#{rastgele.Next(0x1000000):X6}");

            foreach (string kod in denenecek)
            {
                Color renk = ColorTranslator.FromHtml(kod);
                var (ton, doygunluk, parlaklik) = RenkDonusumu.RenkHsv(renk);
                Color geri = RenkDonusumu.HsvRenk(ton ?? 0, doygunluk, parlaklik);
                Assert.AreEqual(kod.ToUpperInvariant(), $"#{geri.R:X2}{geri.G:X2}{geri.B:X2}", $"{kod} gidiş-dönüşte değişti");
            }
        }

        [TestMethod]
        public void UcDegerlerDogrudur()
        {
            Assert.AreEqual(Color.FromArgb(255, 0, 0), RenkDonusumu.HsvRenk(0, 1, 1), "ton 0 kırmızı");
            Assert.AreEqual(255, RenkDonusumu.HsvRenk(360, 1, 1).R, "ton 360 da kırmızı");
            Assert.IsNull(RenkDonusumu.RenkHsv(Color.FromArgb(128, 128, 128)).Ton, "gri renkte ton yok");
        }
    }
}
