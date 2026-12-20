using FilamentDeposu.Models;
using FilamentDeposu.Services;

namespace FilamentDeposu.Tests
{
    /// <summary>
    /// OtomatikMakaraEkleme: yazıcıya takılı olup uygulamada karşılığı olmayan filamentin makaralara kendiliğinden
    /// eklenmesi. Saat testte elle ilerletilir.
    /// </summary>
    [TestClass]
    public class OtomatikMakaraEklemeTestleri : VeritabaniTesti
    {
        private DateTime _simdi = new(2026, 12, 20, 12, 0, 0);
        private OtomatikMakaraEkleme _ekleme = null!;

        [TestInitialize]
        public void Hazirla()
        {
            Makaralar.VeritabaniniHazirla();
            _ekleme = new OtomatikMakaraEkleme(Makaralar, () => _simdi);
        }

        private static YaziciYuvasi Yuva(string konum, string tur = "", string renk = "", string altTur = "", int? kalan = null) => new()
        {
            Konum = konum,
            Harici = konum == YaziciKonumu.Harici,
            Tur = tur,
            AltTur = altTur,
            RenkKodu = renk,
            KalanYuzde = kalan,
            Bos = tur.Length == 0
        };

        private static YaziciDurumu Durum(params YaziciYuvasi[] yuvalar) => new()
        {
            Baglanti = BaglantiDurumu.Bagli,
            SonRapor = new DateTime(2026, 12, 20, 12, 0, 0),
            BaskiDurumu = "IDLE",
            Yuvalar = yuvalar
        };

        private void MakaraEkle(string malzeme, string renk, string konum = "", string marka = "Generic") =>
            Makaralar.Ekle(new Spool { Brand = marka, Material = malzeme, ColorHex = renk, Slot = konum });

        /// <summary>Durumu iki kez işler: ilk görülme, sonra bekleme süresi dolduktan sonra.</summary>
        private List<Spool> BekleyipIsle(YaziciDurumu durum)
        {
            _ekleme.Isle(durum, Makaralar.AktifMakaralariGetir());
            _simdi += _ekleme.Bekleme;
            return _ekleme.Isle(durum, Makaralar.AktifMakaralariGetir());
        }

        [TestMethod]
        public void YuvadakiFilamentUygulamadaYoksaMakaraEklenir()
        {
            List<Spool> eklenenler = BekleyipIsle(Durum(Yuva("A1"), Yuva("A2", "PETG", "#F72323"), Yuva("A3"), Yuva("A4")));

            Spool makara = eklenenler.Single();
            Assert.AreEqual("Generic", makara.Brand);
            Assert.AreEqual("PETG", makara.Material);
            Assert.AreEqual("#F72323", makara.ColorHex);
            Assert.AreEqual("Kırmızı", makara.Color);
            Assert.AreEqual("A2", makara.Slot);
            Assert.IsTrue(makara.IsLoaded);
            Assert.AreEqual(1000, makara.InitialWeight);
            Assert.AreEqual(1000, makara.RemainingWeight);
            Assert.AreEqual(OtomatikMakaraEkleme.EklemeNotu, makara.Note);
            Assert.AreEqual("A2", Makaralar.AktifMakaralariGetir().Single().Slot, "makara veritabanına yazıldı");
            Assert.IsFalse(_ekleme.BekleyenVar);
        }

        [TestMethod]
        public void BeklemeSuresiDolmadanEklenmez()
        {
            YaziciDurumu durum = Durum(Yuva("A1", "PLA", "#000000"));

            Assert.AreEqual(0, _ekleme.Isle(durum, Makaralar.AktifMakaralariGetir()).Count, "ilk görülme");
            Assert.IsTrue(_ekleme.BekleyenVar);
            _simdi += _ekleme.Bekleme - TimeSpan.FromSeconds(1);
            Assert.AreEqual(0, _ekleme.Isle(durum, Makaralar.AktifMakaralariGetir()).Count, "süre dolmadı");
            _simdi += TimeSpan.FromSeconds(1);
            Assert.AreEqual(1, _ekleme.Isle(durum, Makaralar.AktifMakaralariGetir()).Count, "süre doldu");
        }

        [TestMethod]
        public void BeklerkenFilamentBilgisiDegisirseSureBastanBaslar()
        {
            _ekleme.Isle(Durum(Yuva("A1", "PLA", "#FFFFFF")), Makaralar.AktifMakaralariGetir());
            _simdi += _ekleme.Bekleme;

            // Kullanıcı yazıcıda rengi düzeltti: beyaz makara eklenmemeli.
            YaziciDurumu duzeltilmis = Durum(Yuva("A1", "PLA", "#2850E0"));
            Assert.AreEqual(0, _ekleme.Isle(duzeltilmis, Makaralar.AktifMakaralariGetir()).Count);
            _simdi += _ekleme.Bekleme;
            Spool makara = _ekleme.Isle(duzeltilmis, Makaralar.AktifMakaralariGetir()).Single();

            Assert.AreEqual("#2850E0", makara.ColorHex);
            Assert.AreEqual("Mavi", makara.Color);
        }

        [TestMethod]
        public void RaftaUygunMakaraVarsaYenisiEklenmez()
        {
            MakaraEkle("PLA+", "#F52020");   // rafta kırmızı PLA+: "AMS'den oku" bunu yuvaya taşımayı önerir

            List<Spool> eklenenler = BekleyipIsle(Durum(Yuva("A1", "PLA", "#F72323")));

            Assert.AreEqual(0, eklenenler.Count);
            Assert.AreEqual(1, Makaralar.AktifMakaralariGetir().Count);
            Assert.IsFalse(_ekleme.BekleyenVar);
        }

        [TestMethod]
        public void YuvadaBaskaMakaraVarsaDokunulmaz()
        {
            MakaraEkle("PETG", "#000000", "A1");   // uygulamada A1'de siyah PETG, yazıcı kırmızı PLA diyor

            List<Spool> eklenenler = BekleyipIsle(Durum(Yuva("A1", "PLA", "#F72323")));

            Assert.AreEqual(0, eklenenler.Count);
            Spool makara = Makaralar.AktifMakaralariGetir().Single();
            Assert.AreEqual("PETG", makara.Material);
            Assert.AreEqual("A1", makara.Slot);
        }

        [TestMethod]
        public void RfidliBambuMakarasiMarkasiVeKalanYuzdesiyleEklenir()
        {
            Spool makara = BekleyipIsle(Durum(Yuva("B3", "PLA", "#00AE42", altTur: "PLA Basic", kalan: 62))).Single();

            Assert.AreEqual("Bambu Lab", makara.Brand);
            Assert.AreEqual("PLA Basic", makara.Material);
            Assert.AreEqual("Yeşil", makara.Color);
            Assert.AreEqual(620, makara.RemainingWeight, 0.001);
            Assert.AreEqual("B3", makara.Slot);
        }

        [TestMethod]
        public void HazirRenklereUzakRenkAdsizEklenir()
        {
            Spool makara = BekleyipIsle(Durum(Yuva("A1", "PLA", "#7A9B3C"))).Single();

            Assert.AreEqual(string.Empty, makara.Color);
            Assert.AreEqual("#7A9B3C", makara.ColorHex);
        }

        [TestMethod]
        public void BirdenFazlaEksikYuvaBirlikteEklenir()
        {
            List<Spool> eklenenler = BekleyipIsle(Durum(Yuva("A1", "PLA", "#000000"), Yuva("A2", "PETG", "#FFFFFF"), Yuva("A3")));

            CollectionAssert.AreEquivalent(new[] { "A1", "A2" }, eklenenler.Select(m => m.Slot).ToArray());
            Assert.AreEqual(2, Makaralar.AktifMakaralariGetir().Count);
        }

        [TestMethod]
        public void EklenenMakaraSilinirseAyniOturumdaYenidenEklenmez()
        {
            YaziciDurumu durum = Durum(Yuva("A1", "PLA", "#000000"));
            Spool makara = BekleyipIsle(durum).Single();
            Makaralar.PasifeAl(makara.Id);

            Assert.AreEqual(0, BekleyipIsle(durum).Count, "kullanıcı sildi: bu oturumda yeniden eklenmez");
            Assert.IsFalse(_ekleme.BekleyenVar);

            _ekleme.Sifirla();
            Assert.AreEqual(1, BekleyipIsle(durum).Count, "sıfırlanınca (yedek geri yüklendi) yeniden değerlendirilir");
        }

        [TestMethod]
        public void FilamentCikarilirsaBeklemedenDuser()
        {
            _ekleme.Isle(Durum(Yuva("A1", "PLA", "#000000")), Makaralar.AktifMakaralariGetir());
            Assert.IsTrue(_ekleme.BekleyenVar);

            _simdi += _ekleme.Bekleme;
            List<Spool> eklenenler = _ekleme.Isle(Durum(Yuva("A1")), Makaralar.AktifMakaralariGetir());

            Assert.AreEqual(0, eklenenler.Count);
            Assert.IsFalse(_ekleme.BekleyenVar);
        }

        [TestMethod]
        public void BaglantiYokkenHicbirSeyEklenmez()
        {
            YaziciDurumu bagli = Durum(Yuva("A1", "PLA", "#000000"));
            _ekleme.Isle(bagli, Makaralar.AktifMakaralariGetir());
            _simdi += _ekleme.Bekleme;

            List<Spool> eklenenler = _ekleme.Isle(bagli with { Baglanti = BaglantiDurumu.Koptu }, Makaralar.AktifMakaralariGetir());

            Assert.AreEqual(0, eklenenler.Count);
            Assert.IsFalse(_ekleme.BekleyenVar, "bağlantı kopunca bekleyenler unutulur");
            Assert.AreEqual(0, _ekleme.Isle(YaziciDurumu.Ayarlanmadi(), Makaralar.AktifMakaralariGetir()).Count);
        }

        [TestMethod]
        public void HariciMakaraVeRengiBilinmeyenFilamentEklenmez()
        {
            List<Spool> eklenenler = BekleyipIsle(Durum(Yuva(YaziciKonumu.Harici, "PLA", "#000000"), Yuva("A1", "PLA", "")));

            Assert.AreEqual(0, eklenenler.Count);
            Assert.AreEqual(0, Makaralar.AktifMakaralariGetir().Count);
        }

        [TestMethod]
        public void OtomatikEklemeAyariVarsayilanAcikVeKapatilabilir()
        {
            var ayarlar = new AyarService();

            Assert.IsTrue(ayarlar.OtomatikMakaraEkle());
            ayarlar.OtomatikMakaraEkleKaydet(false);
            Assert.IsFalse(ayarlar.OtomatikMakaraEkle());
            ayarlar.OtomatikMakaraEkleKaydet(true);
            Assert.IsTrue(ayarlar.OtomatikMakaraEkle());
        }
    }
}
