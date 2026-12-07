using FilamentDeposu.Data;
using FilamentDeposu.Models;

namespace FilamentDeposu.Tests
{
    /// <summary>SpoolService: ekleme, doğrulama, düzenleme, silme ve AMS yuva kuralları.</summary>
    [TestClass]
    public class MakaraServisiTestleri : VeritabaniTesti
    {
        [TestInitialize]
        public void Hazirla() => Makaralar.VeritabaniniHazirla();

        [TestMethod]
        public void AyniMakaradanBirdenFazlaRuloEklenir()
        {
            List<Spool> eklenen = Makaralar.Ekle(Sablon(" Generic ", "PLA High Speed", "#46a8f9", 1000, 1000), 3);

            Assert.AreEqual(3, eklenen.Count);
            Assert.IsTrue(eklenen.All(m => m.Id > 0));
            Assert.AreEqual("Generic", eklenen[0].Brand, "marka kırpılır");
            Assert.AreEqual("#46A8F9", eklenen[0].ColorHex, "renk kodu büyük harfe çevrilir");
            Assert.AreEqual("Generic PLA High Speed", eklenen[0].DisplayName);
            Assert.AreEqual(3, Makaralar.AktifMakaralariGetir().Count);
        }

        [DataTestMethod]
        [DataRow("", "PLA", "#000000", 1000.0, 1000.0, "", "Marka")]
        [DataRow("X", " ", "#000000", 1000.0, 1000.0, "", "Malzeme")]
        [DataRow("X", "PLA", "mavi", 1000.0, 1000.0, "", "Renk")]
        [DataRow("X", "PLA", "#000000", 1000.0, 1200.0, "", "büyük olamaz")]
        [DataRow("X", "PLA", "#000000", 0.0, 0.0, "", "0 gramdan")]
        [DataRow("X", "PLA", "#000000", 1000.0, -1.0, "", "negatif")]
        public void HataliMakaraEklenmez(string marka, string malzeme, string renk, double toplam, double kalan, string not, string beklenen)
        {
            var hata = Assert.ThrowsException<ArgumentException>(() => Makaralar.Ekle(Sablon(marka, malzeme, renk, toplam, kalan, not: not)));
            StringAssert.Contains(hata.Message, beklenen);
            Assert.AreEqual(0, Makaralar.AktifMakaralariGetir().Count);
        }

        [TestMethod]
        public void Not50KarakteriVeRuloSayisi20yiGecemez()
        {
            Assert.ThrowsException<ArgumentException>(() => Makaralar.Ekle(Sablon("X", "PLA", "#000000", 1000, 1000, not: new string('a', 51))));
            Assert.ThrowsException<ArgumentException>(() => Makaralar.Ekle(Sablon("X", "PLA", "#000000", 1000, 1000), 21));
            Assert.ThrowsException<ArgumentException>(() => Makaralar.Ekle(Sablon("X", "PLA", "#000000", 1000, 1000, konum: "Z9")));
        }

        [TestMethod]
        public void DuzenlemeKaydedilir()
        {
            Spool makara = Makaralar.Ekle(Sablon("Generic", "PLA High Speed", "#46A8F9", 1000, 1000))[0];
            makara.RemainingWeight = 731;
            makara.Note = "  yarım  ";
            makara.Slot = "ext";

            Makaralar.Guncelle(makara);

            Spool okunan = MakaraGetir(makara.Id);
            Assert.AreEqual(731, okunan.RemainingWeight, 0.001);
            Assert.AreEqual("yarım", okunan.Note, "not kırpılır");
            Assert.AreEqual(YaziciKonumu.Harici, okunan.Slot, "konum büyük harfe çevrilir");
            Assert.IsTrue(okunan.IsLoaded, "konum doluysa yazıcıda sayılır");
        }

        [TestMethod]
        public void OnceKullanilanRenklerYeniOnceGelir()
        {
            Makaralar.Ekle(Sablon("Generic", "PLA High Speed", "#46A8F9", 1000, 1000));
            Makaralar.Ekle(Sablon("Generic", "PLA High Speed", "#f72323", 1000, 1000));
            Makaralar.Ekle(Sablon("Generic", "PETG", "#000000", 1000, 1000));

            CollectionAssert.AreEqual(new List<string> { "#F72323", "#46A8F9" },
                Makaralar.KullanilanRenkKodlari("Generic", "PLA High Speed"));
        }

        [TestMethod]
        public void SilinenMakaraPasifOlurVeYazicidanCikar()
        {
            List<Spool> eklenen = Makaralar.Ekle(Sablon("Generic", "PLA", "#000000", 1000, 1000, konum: "A1"), 3);

            int silinen = Makaralar.PasifeAl(new[] { eklenen[0].Id, eklenen[2].Id });

            Assert.AreEqual(2, silinen);
            Assert.AreEqual(1, Makaralar.AktifMakaralariGetir().Count);
            Assert.IsFalse(Makaralar.AmsDolulugu().ContainsKey("A1"), "silinen makara AMS yuvasını boşaltır");
            using var db = new AppDbContext();
            Assert.AreEqual(3, db.Spools.Count(), "kayıt silinmez, pasife alınır");
            Assert.ThrowsException<InvalidOperationException>(() => Makaralar.PasifeAl(99999));
        }

        [TestMethod]
        public void AmsYuvasindaAyniAndaTekMakaraOlur()
        {
            Spool mavi = Makaralar.Ekle(Sablon("Generic", "PLA High Speed", "#46A8F9", 1000, 1000))[0];
            Spool kirmizi = Makaralar.Ekle(Sablon("Generic", "PLA High Speed", "#F72323", 1000, 500))[0];

            Assert.IsNull(Makaralar.KonumDegistir(mavi.Id, "A2"), "boş yuvaya takınca kimse rafa alınmaz");
            string? rafaAlinan = Makaralar.KonumDegistir(kirmizi.Id, "a2");

            Assert.IsNotNull(rafaAlinan);
            StringAssert.Contains(rafaAlinan, "Generic PLA High Speed");
            Assert.AreEqual(YaziciKonumu.Raf, MakaraGetir(mavi.Id).Slot, "yuvadaki eski makara rafa alınır");
            Assert.IsFalse(MakaraGetir(mavi.Id).IsLoaded);
            Assert.AreEqual("A2", MakaraGetir(kirmizi.Id).Slot);
            CollectionAssert.AreEqual(new List<string> { "A2" }, Makaralar.AmsDolulugu().Keys.ToList());
            Assert.AreEqual(kirmizi.Id, Makaralar.AmsDolulugu()["A2"].Id);
        }

        [TestMethod]
        public void HariciMakaradaSinirYok()
        {
            Spool bir = Makaralar.Ekle(Sablon("Generic", "PLA", "#000000", 1000, 1000))[0];
            Spool iki = Makaralar.Ekle(Sablon("Generic", "PLA", "#FFFFFF", 1000, 1000))[0];

            Makaralar.KonumDegistir(bir.Id, YaziciKonumu.Harici);
            Makaralar.KonumDegistir(iki.Id, YaziciKonumu.Harici);

            Assert.AreEqual(2, Makaralar.AktifMakaralariGetir().Count(m => m.Slot == YaziciKonumu.Harici), "çift nozullu yazıcıda iki harici makara olabilir");
            Assert.ThrowsException<ArgumentException>(() => Makaralar.KonumDegistir(bir.Id, "Z9"));
        }

        [TestMethod]
        public void TopluEklemedeYalnizIlkRuloYuvayaYerlesir()
        {
            List<Spool> ucRulo = Makaralar.Ekle(Sablon("Bambu Lab", "PLA Basic", "#FFFFFF", 1000, 1000, konum: "B1"), 3);
            List<Spool> okunan = Makaralar.AktifMakaralariGetir();

            Assert.AreEqual(1, okunan.Count(m => m.Slot == "B1"));
            Assert.AreEqual(ucRulo[0].Id, okunan.Single(m => m.Slot == "B1").Id);
            Assert.AreEqual(2, okunan.Count(m => m.Slot == YaziciKonumu.Raf));

            // Düzenlemede aynı yuva seçilince önceki makara rafa alınır.
            Spool ikinci = okunan.Single(m => m.Id == ucRulo[1].Id);
            ikinci.Slot = "B1";
            Makaralar.Guncelle(ikinci);
            Assert.AreEqual(ucRulo[1].Id, Makaralar.AmsDolulugu()["B1"].Id);
            Assert.AreEqual(YaziciKonumu.Raf, MakaraGetir(ucRulo[0].Id).Slot);
        }

        [TestMethod]
        public void AzKaldiSiniriVeRenkEtiketi()
        {
            Assert.IsTrue(new Spool { RemainingWeight = 149 }.AzKaldi);
            Assert.IsFalse(new Spool { RemainingWeight = Spool.AzKalanSiniriGram }.AzKaldi);
            Assert.AreEqual("#ABCDEF", new Spool { Color = "", ColorHex = "#abcdef" }.ColorLabel, "renk adı yoksa kod gösterilir");
            Assert.AreEqual("Mavi", new Spool { Color = "Mavi", ColorHex = "#2850E0" }.ColorLabel);
        }
    }
}
