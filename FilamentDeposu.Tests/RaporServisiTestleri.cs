using FilamentDeposu.Data;
using FilamentDeposu.Models;
using FilamentDeposu.Services;

namespace FilamentDeposu.Tests
{
    /// <summary>RaporService: aylık harcama, malzeme / renk dağılımı, baskı sonuçları ve başarısız baskı oranı.</summary>
    [TestClass]
    public class RaporServisiTestleri : VeritabaniTesti
    {
        private static readonly DateTime Bugun = new(2026, 12, 16, 14, 0, 0);

        private readonly RaporService _raporlar = new();
        private Spool _kirmizi = null!;
        private Spool _baskaKirmizi = null!;
        private Spool _beyaz = null!;

        [TestInitialize]
        public void MakaralariHazirla()
        {
            Makaralar.VeritabaniniHazirla();
            _kirmizi = Ekle("eSUN", "PLA+", "#F72323", "Kırmızı");
            _baskaKirmizi = Ekle("Bambu Lab", "PLA+", "#E02020", "Kırmızı");
            _beyaz = Ekle("Sunlu", "PETG", "#FFFFFF", "Beyaz");
        }

        private Spool Ekle(string marka, string malzeme, string renkKodu, string renkAdi)
        {
            Spool makara = Sablon(marka, malzeme, renkKodu, 1000, 1000);
            makara.Color = renkAdi;
            return Makaralar.Ekle(makara)[0];
        }

        /// <summary>Baskıyı doğrudan veritabanına yazar (tarih ve durum testten gelsin diye).</summary>
        private static void Baski(DateTime tarih, string durum, params (Spool Makara, double Gram)[] satirlar)
        {
            using var db = new AppDbContext();
            var baski = new PrintJob
            {
                ModelName = "Model",
                SpoolId = satirlar[0].Makara.Id,
                Status = durum,
                PrintDate = tarih,
                EstimatedGrams = satirlar.Sum(s => s.Gram),
                ActualUsedGrams = satirlar.Sum(s => s.Gram)
            };
            foreach (var (makara, gram) in satirlar)
                baski.Filaments.Add(new PrintJobFilament { SpoolId = makara.Id, EstimatedGrams = gram, UsedGrams = gram });
            db.PrintJobs.Add(baski);
            db.SaveChanges();
        }

        [TestMethod]
        public void BaskiYokkenRaporBostur()
        {
            BaskiRaporu rapor = _raporlar.RaporOlustur(RaporDonemi.Son12Ay, Bugun);

            Assert.AreEqual(0, rapor.BaskiSayisi);
            Assert.AreEqual(0, rapor.ToplamGram);
            Assert.IsNull(rapor.BasarisizOrani);
            Assert.AreEqual(12, rapor.Aylik.Count, "son 12 ayın her biri bir sütun");
            Assert.IsTrue(rapor.Aylik.All(a => a.Gram == 0));
            Assert.AreEqual(0, rapor.Malzemeler.Count);
            Assert.AreEqual(0, rapor.Renkler.Count);
            Assert.AreEqual(0, rapor.Sonuclar.Count);

            BaskiRaporu tumu = _raporlar.RaporOlustur(RaporDonemi.TumZamanlar, Bugun);
            Assert.AreEqual(1, tumu.Aylik.Count, "baskı yoksa yalnızca bu ay");
            Assert.AreEqual(new DateTime(2026, 12, 1), tumu.Aylik[0].Ay);
        }

        [TestMethod]
        public void HarcamaAylaraBolunur()
        {
            Baski(new DateTime(2026, 12, 10), PrintJob.Tamamlandi, (_kirmizi, 100));
            Baski(new DateTime(2026, 12, 1), PrintJob.Tamamlandi, (_beyaz, 50));
            Baski(new DateTime(2026, 10, 5), PrintJob.Tamamlandi, (_kirmizi, 30.25));
            Baski(new DateTime(2025, 11, 30), PrintJob.Tamamlandi, (_kirmizi, 999));   // son 12 ayın dışında

            BaskiRaporu rapor = _raporlar.RaporOlustur(RaporDonemi.Son12Ay, Bugun);

            Assert.AreEqual(new DateTime(2026, 1, 1), rapor.Baslangic);
            Assert.AreEqual(12, rapor.Aylik.Count);
            Assert.AreEqual(new DateTime(2026, 1, 1), rapor.Aylik[0].Ay);
            Assert.AreEqual(new DateTime(2026, 12, 1), rapor.Aylik[^1].Ay);
            Assert.AreEqual("Ara 2026", rapor.Aylik[^1].Etiket);
            Assert.AreEqual(150, rapor.Aylik[^1].Gram, 0.001);
            Assert.AreEqual(2, rapor.Aylik[^1].BaskiSayisi);
            Assert.AreEqual(30.25, rapor.Aylik[9].Gram, 0.001, "Ekim");
            Assert.AreEqual(0, rapor.Aylik[10].Gram, "Kasım'da baskı yok");
            Assert.AreEqual(3, rapor.BaskiSayisi);
            Assert.AreEqual(180.25, rapor.ToplamGram, 0.001);

            BaskiRaporu tumu = _raporlar.RaporOlustur(RaporDonemi.TumZamanlar, Bugun);
            Assert.IsNull(tumu.Baslangic);
            Assert.AreEqual(14, tumu.Aylik.Count, "Kasım 2025'ten Aralık 2026'ya");
            Assert.AreEqual("Kas 2025", tumu.Aylik[0].Etiket);
            Assert.AreEqual(1179.25, tumu.ToplamGram, 0.001);
        }

        [TestMethod]
        public void MalzemeDagilimiMakaraninMalzemesiyleHesaplanir()
        {
            Baski(Bugun.AddDays(-1), PrintJob.Tamamlandi, (_kirmizi, 100), (_beyaz, 40));
            Baski(Bugun.AddDays(-2), PrintJob.Basarisiz, (_baskaKirmizi, 25));
            Baski(Bugun.AddDays(-3), PrintJob.IptalEdildi, (_beyaz, 0));   // hiç harcanmadı, dağılıma girmez

            BaskiRaporu rapor = _raporlar.RaporOlustur(RaporDonemi.Son12Ay, Bugun);

            Assert.AreEqual(2, rapor.Malzemeler.Count);
            Assert.AreEqual(new Dilim("PLA+", 125), rapor.Malzemeler[0]);
            Assert.AreEqual(new Dilim("PETG", 40), rapor.Malzemeler[1]);
        }

        [TestMethod]
        public void AyniAdliRenklerBirlesirEnCokKullanilaninRengiAlinir()
        {
            Baski(Bugun.AddDays(-1), PrintJob.Tamamlandi, (_kirmizi, 30), (_beyaz, 10));
            Baski(Bugun.AddDays(-2), PrintJob.Tamamlandi, (_baskaKirmizi, 70));

            BaskiRaporu rapor = _raporlar.RaporOlustur(RaporDonemi.Son12Ay, Bugun);

            Assert.AreEqual(2, rapor.Renkler.Count);
            Assert.AreEqual(new Dilim("Kırmızı", 100, "#E02020"), rapor.Renkler[0]);
            Assert.AreEqual(new Dilim("Beyaz", 10, "#FFFFFF"), rapor.Renkler[1]);
        }

        [TestMethod]
        public void FazlaDilimDigerOlarakToplanir()
        {
            for (int i = 1; i <= 10; i++)
            {
                Spool makara = Ekle("Marka", $"Malzeme {i:00}", "#123456", $"Renk {i:00}");
                Baski(Bugun.AddDays(-i), PrintJob.Tamamlandi, (makara, 100 - i));
            }

            BaskiRaporu rapor = _raporlar.RaporOlustur(RaporDonemi.Son12Ay, Bugun);

            Assert.AreEqual(RaporService.EnFazlaDilim, rapor.Malzemeler.Count);
            Assert.AreEqual("Malzeme 01", rapor.Malzemeler[0].Ad, "en çok kullanılan önce");
            Assert.AreEqual(new Dilim(RaporService.Diger, 92 + 91 + 90), rapor.Malzemeler[^1]);
            Assert.AreEqual(RaporService.Diger, rapor.Renkler[^1].Ad);
            Assert.AreEqual(RaporService.DigerRengi, rapor.Renkler[^1].RenkKodu, "renk grafiğinde Diğer gri");
            Assert.AreEqual(rapor.ToplamGram, rapor.Malzemeler.Sum(d => d.Gram), 0.001, "dilimlerin toplamı harcanan gram");
        }

        [TestMethod]
        public void BasarisizOraniSonucuBelliBaskilardanHesaplanir()
        {
            for (int i = 0; i < 6; i++)
                Baski(Bugun.AddDays(-1), PrintJob.Tamamlandi, (_kirmizi, 10));
            Baski(Bugun.AddDays(-2), PrintJob.Basarisiz, (_kirmizi, 7.5));
            Baski(Bugun.AddDays(-2), PrintJob.Basarisiz, (_beyaz, 2.5));
            Baski(Bugun.AddDays(-3), PrintJob.IptalEdildi, (_kirmizi, 4));
            Baski(Bugun.AddDays(-3), PrintJob.IptalEdildi, (_kirmizi, 0));
            Baski(Bugun.AddDays(-4), PrintJob.Bilinmiyor, (_beyaz, 20));   // sonucu bilinmiyor: orana girmez
            Baski(Bugun, PrintJob.Basiliyor, (_beyaz, 50));                // sürüyor: orana ve sonuçlara girmez

            BaskiRaporu rapor = _raporlar.RaporOlustur(RaporDonemi.Son12Ay, Bugun);

            Assert.AreEqual(12, rapor.BaskiSayisi);
            Assert.AreEqual(1, rapor.SurenSayisi);
            Assert.AreEqual(20.0, rapor.BasarisizOrani!.Value, 0.001, "2 / (6 + 2 + 2)");
            Assert.AreEqual(20.0, rapor.IptalOrani!.Value, 0.001);
            Assert.AreEqual(14, rapor.BosaGidenGram, 0.001, "başarısız + iptal baskılarda harcanan");
            Assert.AreEqual(144, rapor.ToplamGram, 0.001, "süren baskının düşülen gramı da harcanan sayılır");

            CollectionAssert.AreEqual(
                new[] { "Tamamlandı", "Başarısız", "İptal", "Sonucu bilinmiyor" },
                rapor.Sonuclar.Select(s => s.Ad).ToArray());
            CollectionAssert.AreEqual(new[] { 6, 2, 2, 1 }, rapor.Sonuclar.Select(s => s.Adet).ToArray());
            Assert.AreEqual(10, rapor.Sonuclar[1].Gram, 0.001);
        }

        [TestMethod]
        public void DonemMetniAyAraliginiGosterir()
        {
            Assert.AreEqual("Son 12 ay (Oca 2026 – Ara 2026)", _raporlar.RaporOlustur(RaporDonemi.Son12Ay, Bugun).DonemMetni);
            Assert.AreEqual("Tüm zamanlar (Ara 2026)", _raporlar.RaporOlustur(RaporDonemi.TumZamanlar, Bugun).DonemMetni,
                "baskı yoksa yalnızca bu ay");

            Baski(new DateTime(2026, 6, 3), PrintJob.Tamamlandi, (_kirmizi, 10));

            Assert.AreEqual("Tüm zamanlar (Haz 2026 – Ara 2026)", _raporlar.RaporOlustur(RaporDonemi.TumZamanlar, Bugun).DonemMetni);
        }

        [TestMethod]
        public void SonucuBelliBaskiYoksaOranBostur()
        {
            Baski(Bugun, PrintJob.Basiliyor, (_kirmizi, 50));

            BaskiRaporu rapor = _raporlar.RaporOlustur(RaporDonemi.Son12Ay, Bugun);

            Assert.IsNull(rapor.BasarisizOrani);
            Assert.IsNull(rapor.IptalOrani);
            Assert.AreEqual(0, rapor.Sonuclar.Count);
            Assert.AreEqual(50, rapor.ToplamGram, 0.001);
        }
    }
}
