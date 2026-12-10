using FilamentDeposu.Models;
using FilamentDeposu.Services;

namespace FilamentDeposu.Tests
{
    /// <summary>"Yetecek mi?" hesabı, dosya filamenti → makara eşleştirmesi ve kayıt doğrulaması (veritabanı gerektirmez).</summary>
    [TestClass]
    public class YeterlilikTestleri
    {
        private static readonly Dictionary<int, double> Kalanlar = new() { [1] = 160, [2] = 500, [3] = 40 };

        [TestMethod]
        public void AyniMakarayaGidenSatirlarToplanir()
        {
            var sonuc = BaskiService.Yeterlilik(new (int?, double)[] { (1, 100), (1, 45), (2, 4.25), (null, 5) }, Kalanlar, 10);

            Assert.AreEqual(2, sonuc.Count, "makara seçilmeyen satır hesaba girmez");
            Assert.AreEqual(145, sonuc[1].Gereken, 0.001);
            Assert.AreEqual(159.5, sonuc[1].PayliGereken, 0.001);
            Assert.AreEqual(YeterlilikDurumu.Yeter, sonuc[1].Durum, "160 g ≥ 159,5 g");
            Assert.AreEqual(YeterlilikDurumu.Yeter, sonuc[2].Durum);
        }

        [DataTestMethod]
        [DataRow(40.0, 10.0, YeterlilikDurumu.Sinirda, 0.0)]    // 40 g var, 40 g gerek, payla 44 g
        [DataRow(36.0, 10.0, YeterlilikDurumu.Yeter, 0.0)]      // payla 39,6 g
        [DataRow(52.3, 10.0, YeterlilikDurumu.Yetmez, 12.3)]
        [DataRow(40.0, 0.0, YeterlilikDurumu.Yeter, 0.0)]       // pay %0 iken tam yeter
        public void GuvenlikPayinaGoreSonuc(double gereken, double pay, YeterlilikDurumu beklenen, double eksik)
        {
            MakaraYeterliligi sonuc = BaskiService.Yeterlilik(new (int?, double)[] { (3, gereken) }, Kalanlar, pay)[3];

            Assert.AreEqual(beklenen, sonuc.Durum);
            Assert.AreEqual(eksik, sonuc.Eksik, 0.001);
        }

        [TestMethod]
        public void GenelSonucEnKotuDurumdur()
        {
            Assert.AreEqual(YeterlilikDurumu.Sinirda, BaskiService.GenelDurum(new[] { YeterlilikDurumu.Yeter, YeterlilikDurumu.Sinirda }));
            Assert.AreEqual(YeterlilikDurumu.Yetmez, BaskiService.GenelDurum(new[] { YeterlilikDurumu.Yeter, YeterlilikDurumu.MakaraSecilmedi, YeterlilikDurumu.Yetmez }));
            Assert.AreEqual(YeterlilikDurumu.MakaraSecilmedi, BaskiService.GenelDurum(new[] { YeterlilikDurumu.Yeter, YeterlilikDurumu.MakaraSecilmedi }));
            Assert.AreEqual(YeterlilikDurumu.MakaraSecilmedi, BaskiService.GenelDurum(Array.Empty<YeterlilikDurumu>()));
            Assert.AreEqual(YeterlilikDurumu.Yeter, BaskiService.GenelDurum(new[] { YeterlilikDurumu.Yeter }));
        }

        [DataTestMethod]
        [DataRow("PLA", "PLA Basic", 100)]
        [DataRow("PLA", "PLA+", 80)]
        [DataRow("PLA", "ePLA-HS", 60)]
        [DataRow("PETG", "PETG HF", 100)]
        [DataRow("PLA", "PETG", 0)]
        [DataRow("PA", "PLA", 0)]
        [DataRow("", "PLA", 0)]
        public void TurPuani(string tur, string malzeme, int beklenen) =>
            Assert.AreEqual(beklenen, BaskiService.TurPuani(tur, malzeme));

        [TestMethod]
        public void RenkUzakligi()
        {
            Assert.AreEqual(0, BaskiService.RenkUzakligi("#000000", "#000000"));
            Assert.IsTrue(BaskiService.RenkUzakligi("#FF0000", "#00FF00") > 300);
            Assert.AreEqual(double.MaxValue, BaskiService.RenkUzakligi("kırmızı", "#FF0000"), "geçersiz kod eşleşmez");
        }

        private static readonly List<Spool> Makaralar = new()
        {
            new() { Id = 1, Brand = "Bambu Lab", Material = "PLA Basic", ColorHex = "#F72323", RemainingWeight = 160, IsLoaded = true, Slot = "A1" },
            new() { Id = 2, Brand = "Generic", Material = "PLA High Speed", ColorHex = "#FF0000", RemainingWeight = 900 },
            new() { Id = 3, Brand = "eSUN", Material = "PLA+", ColorHex = "#FFFFFF", RemainingWeight = 500 },
            new() { Id = 4, Brand = "Sunlu", Material = "PETG", ColorHex = "#00AE42", RemainingWeight = 40 }
        };

        [DataTestMethod]
        [DataRow("PLA", "#FF0000", 1)]     // yazıcıdaki yakın kırmızı, raftaki birebir kırmızıdan önce gelir
        [DataRow("PLA", "#FFFFFF", 3)]
        [DataRow("PETG", "#00AE42", 4)]
        public void DosyaFilamentineUygunMakaraOnerilir(string tur, string renk, int beklenenId) =>
            Assert.AreEqual(beklenenId, BaskiService.EnUygunMakara(tur, renk, 10, Makaralar));

        [DataTestMethod]
        [DataRow("PLA", "#0000FF")]   // mavi PLA yok
        [DataRow("ABS", "#FF0000")]   // ABS yok
        public void UygunMakaraYoksaOneriYapilmaz(string tur, string renk) =>
            Assert.IsNull(BaskiService.EnUygunMakara(tur, renk, 10, Makaralar));

        private static YeniBaski Kayit(string model, string durum, params (int Id, double Tahmini, double Harcanan)[] satirlar) => new()
        {
            ModelAdi = model,
            Durum = durum,
            Filamentler = satirlar.Select(s => new BaskiFilamentGirdisi { MakaraId = s.Id, TahminiGram = s.Tahmini, KullanilanGram = s.Harcanan }).ToList()
        };

        [TestMethod]
        public void KayitDogrulamasi()
        {
            Assert.AreEqual("Model adı boş.", BaskiService.KayitHatasi(Kayit(" ", PrintJob.Tamamlandi, (1, 1, 1))));
            Assert.IsNotNull(BaskiService.KayitHatasi(Kayit("x", PrintJob.Tamamlandi)), "satırsız kayıt");
            StringAssert.Contains(BaskiService.KayitHatasi(Kayit("x", PrintJob.Tamamlandi, (0, 1, 1))), "makara seçilmedi");
            Assert.IsNotNull(BaskiService.KayitHatasi(Kayit("x", PrintJob.Tamamlandi, (1, 1, -1))), "eksi gram");
            Assert.IsNotNull(BaskiService.KayitHatasi(Kayit("x", PrintJob.Tamamlandi, (1, 1, double.NaN))), "NaN gram");
            Assert.IsNotNull(BaskiService.KayitHatasi(Kayit("x", "Bilinmeyen", (1, 1, 1))), "geçersiz durum");
            Assert.IsNotNull(BaskiService.KayitHatasi(Kayit("x", PrintJob.Tamamlandi, (1, 10, 0))), "tamamlanan baskıda 0 g olmaz");
            Assert.IsNull(BaskiService.KayitHatasi(Kayit("x", PrintJob.IptalEdildi, (1, 10, 0))), "iptal edilen baskıda 0 g olabilir");
            Assert.IsNull(BaskiService.KayitHatasi(Kayit("Benchy", PrintJob.Tamamlandi, (1, 14.21, 14.21), (2, 4.25, 4.25))));
        }

        [DataTestMethod]
        [DataRow(PrintJob.Basiliyor, "Basılıyor")]
        [DataRow(PrintJob.Tamamlandi, "Tamamlandı")]
        [DataRow(PrintJob.Basarisiz, "Başarısız")]
        [DataRow(PrintJob.IptalEdildi, "İptal")]
        public void DurumTurkceGosterilir(string durum, string metin) =>
            Assert.AreEqual(metin, BaskiService.DurumMetni(durum));
    }
}
