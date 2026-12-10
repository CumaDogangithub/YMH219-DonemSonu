using FilamentDeposu.Models;
using FilamentDeposu.Services;

namespace FilamentDeposu.Tests
{
    /// <summary>AmsKarsilastirma ("AMS'den oku"): yazıcının AMS yuvalarını uygulamadaki makara konumlarıyla karşılaştırma.</summary>
    [TestClass]
    public class AmsKarsilastirmaTestleri : VeritabaniTesti
    {
        private static YaziciYuvasi Yuva(string konum, string tur = "", string renk = "", string altTur = "") => new()
        {
            Konum = konum,
            Tur = tur,
            AltTur = altTur,
            RenkKodu = renk,
            Bos = tur.Length == 0
        };

        private static Spool Makara(int id, string malzeme, string renk, string konum = "", double kalan = 500, string marka = "Generic") => new()
        {
            Id = id,
            Brand = marka,
            Material = malzeme,
            ColorHex = renk,
            Slot = konum,
            IsLoaded = konum.Length > 0,
            RemainingWeight = kalan
        };

        private static YuvaKarsilastirmasi Bul(List<YuvaKarsilastirmasi> sonuc, string konum) => sonuc.Single(k => k.Konum == konum);

        [TestMethod]
        public void AyniTurVeYakinRenkUyusur()
        {
            var sonuc = AmsKarsilastirma.Karsilastir(
                new[] { Yuva("A1", "PLA", "#F72323", "PLA Basic"), Yuva("A2", "PA-CF", "#161616"), Yuva("A3"), Yuva("A4") },
                new[] { Makara(1, "PLA Basic", "#F52020", "A1", marka: "Bambu Lab"), Makara(2, "PA-CF", "#000000", "A2") });

            Assert.AreEqual(YuvaUyumu.Uyusuyor, Bul(sonuc, "A1").Uyum);
            Assert.AreEqual(YuvaUyumu.Uyusuyor, Bul(sonuc, "A2").Uyum, "#161616 ile #000000 aynı renk sayılır");
            Assert.AreEqual(YuvaUyumu.Uyusuyor, Bul(sonuc, "A3").Uyum, "ikisinde de boş");
            Assert.AreEqual("Yuva boş", Bul(sonuc, "A3").Aciklama);
            Assert.IsFalse(sonuc.Any(k => k.Sorunlu));
            CollectionAssert.AreEqual(new[] { "A1", "A2", "A3", "A4" }, sonuc.Select(k => k.Konum).ToArray());
        }

        [TestMethod]
        public void TurYaDaRenkFarkliysaAciklanir()
        {
            var sonuc = AmsKarsilastirma.Karsilastir(
                new[] { Yuva("A1", "PETG", "#F72323"), Yuva("A2", "PLA", "#2850E0") },
                new[] { Makara(1, "PLA", "#F72323", "A1"), Makara(2, "PLA", "#F72323", "A2") });

            YuvaKarsilastirmasi a1 = Bul(sonuc, "A1");
            Assert.AreEqual(YuvaUyumu.Farkli, a1.Uyum);
            StringAssert.StartsWith(a1.Aciklama, "Tür farklı (yazıcıda PETG, uygulamada PLA)");

            Assert.AreEqual(OneriTuru.MakaraEkle, a1.Oneri, "yazıcıda bilinmeyen bir PETG var");

            YuvaKarsilastirmasi a2 = Bul(sonuc, "A2");
            Assert.AreEqual(YuvaUyumu.Farkli, a2.Uyum);
            StringAssert.Contains(a2.Aciklama, "Renk farklı");
            StringAssert.Contains(a2.Aciklama, "Mavi", "yazıcının renk kodu adıyla yazılır");
        }

        [TestMethod]
        public void YalnizcaRenkFarkliysaYaziciAyariHatirlatilir()
        {
            // Gerçek durum: uygulamada A3'te beyaz eSUN PLA+, yazıcıda A3 açık gri PLA (AMS rengi elle seçilmiş)
            var sonuc = AmsKarsilastirma.Karsilastir(
                new[] { Yuva("A3", "PLA", "#C1C1C1") },
                new[] { Makara(7, "PLA+", "#FFFFFF", "A3", marka: "eSUN") });

            YuvaKarsilastirmasi a3 = Bul(sonuc, "A3");
            Assert.AreEqual(YuvaUyumu.Farkli, a3.Uyum);
            StringAssert.Contains(a3.Aciklama, "Açık Gri");
            Assert.AreEqual(OneriTuru.Yok, a3.Oneri, "makara büyük olasılıkla doğru; uygulamada değişiklik önerilmez");
            Assert.AreEqual("Makara gerçekten buradaysa yazıcıda A3 yuvasının rengini düzelt", a3.OneriMetni);
        }

        [TestMethod]
        public void UygulamadaOlmayanYuvaIcinRaftakiUygunMakaraOnerilir()
        {
            var sonuc = AmsKarsilastirma.Karsilastir(
                new[] { Yuva("A1", "PLA", "#2850E0") },
                new[]
                {
                    Makara(1, "PETG", "#2850E0"),            // tür uymuyor
                    Makara(2, "PLA", "#3060F0"),             // yakın mavi
                    Makara(3, "PLA Matte", "#2850E0"),       // birebir mavi → en uygun
                    Makara(4, "PLA", "#2850E0", kalan: 0),   // bitmiş makara önerilmez
                    Makara(5, "PLA", "#F72323")              // renk uzak
                });

            YuvaKarsilastirmasi a1 = Bul(sonuc, "A1");
            Assert.AreEqual(YuvaUyumu.UygulamadaYok, a1.Uyum);
            Assert.AreEqual(OneriTuru.Tasi, a1.Oneri);
            Assert.AreEqual(3, a1.OnerilenMakara!.Id);
            Assert.AreEqual("Generic PLA Matte (#2850E0) makarasını A1 yuvasına koy", a1.OneriMetni);
            Assert.IsTrue(a1.OtomatikUygulanabilir);
        }

        [TestMethod]
        public void UygunMakaraYoksaMakaraEklemeOnerilir()
        {
            var sonuc = AmsKarsilastirma.Karsilastir(
                new[] { Yuva("A1", "TPU", "#FFFFFF") },
                new[] { Makara(1, "PLA", "#FFFFFF") });

            YuvaKarsilastirmasi a1 = Bul(sonuc, "A1");
            Assert.AreEqual(OneriTuru.MakaraEkle, a1.Oneri);
            Assert.IsFalse(a1.OtomatikUygulanabilir, "yeni makaranın bilgisi kullanıcıdan alınır");
        }

        [TestMethod]
        public void YazicidaBosYuvadakiMakaraRafaAlinir()
        {
            var sonuc = AmsKarsilastirma.Karsilastir(
                new[] { Yuva("A1"), Yuva("A2") },
                new[] { Makara(1, "PLA", "#F72323", "A1") });

            YuvaKarsilastirmasi a1 = Bul(sonuc, "A1");
            Assert.AreEqual(YuvaUyumu.YazicidaBos, a1.Uyum);
            Assert.AreEqual(OneriTuru.RafaAl, a1.Oneri);
            Assert.AreEqual(YuvaUyumu.Uyusuyor, Bul(sonuc, "A2").Uyum);
        }

        [TestMethod]
        public void YazicidaOlmayanAmsUnitesiBildirilir()
        {
            var sonuc = AmsKarsilastirma.Karsilastir(
                new[] { Yuva("A1", "PLA", "#F72323") },
                new[] { Makara(1, "PLA", "#F72323", "A1"), Makara(2, "PETG", "#000000", "B2") });

            YuvaKarsilastirmasi b2 = Bul(sonuc, "B2");
            Assert.AreEqual(YuvaUyumu.YazicidaYok, b2.Uyum);
            Assert.IsNull(b2.Yazici);
            StringAssert.Contains(b2.Aciklama, "AMS B ünitesi yok");
            Assert.AreEqual(OneriTuru.RafaAl, b2.Oneri);
        }

        [TestMethod]
        public void YeriDegisenMakaralarYerineOnerilir()
        {
            // Fiziksel olarak A1 ile A3'teki makaraların yeri değişmiş
            var sonuc = AmsKarsilastirma.Karsilastir(
                new[] { Yuva("A1", "PLA", "#2850E0"), Yuva("A3", "PLA", "#F72323") },
                new[] { Makara(1, "PLA", "#F72323", "A1"), Makara(2, "PLA", "#2850E0", "A3"), Makara(3, "PLA", "#2850E0") });

            Assert.AreEqual(2, Bul(sonuc, "A1").OnerilenMakara!.Id, "A3'te görünen mavi makara raftaki maviden önce gelir");
            Assert.AreEqual(1, Bul(sonuc, "A3").OnerilenMakara!.Id);
        }

        [TestMethod]
        public void BaskaYuvayaTasinacakMakaraRafaAlinmaz()
        {
            // Uygulamada A1'de görünen kırmızı makara fiziksel olarak A2'ye takılmış
            var sonuc = AmsKarsilastirma.Karsilastir(
                new[] { Yuva("A1"), Yuva("A2", "PLA", "#F72323") },
                new[] { Makara(1, "PLA", "#F72323", "A1") });

            Assert.AreEqual(OneriTuru.Tasi, Bul(sonuc, "A2").Oneri);
            Assert.AreEqual(1, Bul(sonuc, "A2").OnerilenMakara!.Id);
            YuvaKarsilastirmasi a1 = Bul(sonuc, "A1");
            Assert.AreEqual(YuvaUyumu.YazicidaBos, a1.Uyum);
            Assert.AreEqual(OneriTuru.Yok, a1.Oneri);
            Assert.AreEqual("Bu makara A2 yuvasına taşınacak", a1.OneriMetni);
        }

        [TestMethod]
        public void RengiBilinmeyenYuvadaYalnizcaTurKarsilastirilir()
        {
            var sonuc = AmsKarsilastirma.Karsilastir(new[] { Yuva("A1", "PLA") }, new[] { Makara(1, "PLA", "#F72323", "A1") });
            Assert.AreEqual(YuvaUyumu.Uyusuyor, Bul(sonuc, "A1").Uyum);
        }

        [TestMethod]
        public void HariciVeHtYuvalariKarsilastirilmaz()
        {
            var yuvalar = new[]
            {
                new YaziciYuvasi { Konum = YaziciKonumu.Harici, Harici = true, Tur = "TPU", RenkKodu = "#FFFFFF" },
                new YaziciYuvasi { Konum = "HT1", Tur = "PLA", RenkKodu = "#FFFFFF" }
            };
            var sonuc = AmsKarsilastirma.Karsilastir(yuvalar, new[] { Makara(1, "PLA", "#000000", YaziciKonumu.Harici) });
            Assert.AreEqual(0, sonuc.Count);
        }

        [TestMethod]
        public void YeniMakaraSablonuYazicidakiFilamenttenDoldurulur()
        {
            Spool bambu = AmsKarsilastirma.YeniMakaraSablonu(Yuva("A1", "PLA", "#2850E0", "PLA Basic"));
            Assert.AreEqual("Bambu Lab", bambu.Brand, "RFID'li makara");
            Assert.AreEqual("PLA Basic", bambu.Material);
            Assert.AreEqual("#2850E0", bambu.ColorHex);
            Assert.AreEqual("Mavi", bambu.Color);

            Spool diger = AmsKarsilastirma.YeniMakaraSablonu(Yuva("A2", "PA-CF", "#161616"));
            Assert.AreEqual("Generic", diger.Brand);
            Assert.AreEqual("PA-CF", diger.Material);
        }

        [TestMethod]
        public void OnerilerUygulanincaHepsiUyusur()
        {
            Makaralar.VeritabaniniHazirla();
            int kirmizi = Makaralar.Ekle(Sablon("Generic", "PLA", "#F72323", 1000, 900, konum: "A1"))[0].Id;
            int mavi = Makaralar.Ekle(Sablon("Generic", "PLA", "#2850E0", 1000, 800, konum: "A3"))[0].Id;
            int beyaz = Makaralar.Ekle(Sablon("Generic", "PLA", "#FFFFFF", 1000, 700))[0].Id;
            int siyah = Makaralar.Ekle(Sablon("Generic", "PETG", "#000000", 1000, 600, konum: "B1"))[0].Id;

            // Yazıcı: A1 mavi, A2 beyaz, A3 kırmızı, A4 boş; AMS B yok
            var yazici = new[] { Yuva("A1", "PLA", "#2850E0"), Yuva("A2", "PLA", "#FFFFFF"), Yuva("A3", "PLA", "#F72323"), Yuva("A4") };
            var once = AmsKarsilastirma.Karsilastir(yazici, Makaralar.AktifMakaralariGetir());
            Assert.AreEqual(4, once.Count(k => k.Sorunlu), "A1, A2, A3 ve B1");

            List<string> yapilanlar = AmsKarsilastirma.TumunuUygula(Makaralar, once);
            Assert.AreEqual(4, yapilanlar.Count);

            var sonra = AmsKarsilastirma.Karsilastir(yazici, Makaralar.AktifMakaralariGetir());
            Assert.IsFalse(sonra.Any(k => k.Sorunlu), string.Join("; ", sonra.Where(k => k.Sorunlu).Select(k => k.Konum + ": " + k.Aciklama)));
            Assert.AreEqual("A1", MakaraGetir(mavi).Slot);
            Assert.AreEqual("A2", MakaraGetir(beyaz).Slot);
            Assert.AreEqual("A3", MakaraGetir(kirmizi).Slot);
            Assert.AreEqual(YaziciKonumu.Raf, MakaraGetir(siyah).Slot);
            Assert.IsFalse(MakaraGetir(siyah).IsLoaded);
        }
    }
}
