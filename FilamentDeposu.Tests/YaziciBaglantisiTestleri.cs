using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Sockets;
using FilamentDeposu.Models;
using FilamentDeposu.Services;

namespace FilamentDeposu.Tests
{
    /// <summary>
    /// YaziciBaglantisi: MQTT/TLS bağlantısı, hata mesajları ve kopunca yeniden bağlanma.
    /// Gerçek yazıcı yerine bilgisayarın içinde çalışan sahte bir yazıcı kullanılır (SahteYazici).
    /// </summary>
    [TestClass]
    public class YaziciBaglantisiTestleri
    {
        private static readonly TimeSpan Bekleme = TimeSpan.FromSeconds(15);

        private static YaziciAyarlari Ayar(int port, string kod = SahteYazici.Kod, string seri = SahteYazici.Seri) => new()
        {
            IpAdresi = "127.0.0.1",
            SeriNo = seri,
            ErisimKodu = kod,
            Port = port
        };

        [TestMethod]
        public async Task TestBaglantisiYaziciDurumunuGetirir()
        {
            using var yazici = new SahteYazici();

            YaziciDurumu d = await YaziciBaglantisi.TestEtAsync(Ayar(yazici.Port), Bekleme);

            Assert.AreEqual(BaglantiDurumu.Bagli, d.Baglanti);
            Assert.AreEqual("Benchy", d.BaskiAdi);
            Assert.AreEqual(45, d.Yuzde);
            Assert.AreEqual(5, d.Yuvalar.Count);
            Assert.AreEqual(1, yazici.BaglantiSayisi);
            Assert.AreEqual(YaziciBaglantisi.TamDurumIstegi, yazici.GelenIstekler.Single(), "yalnızca tam durum istenir, komut gönderilmez");
        }

        [TestMethod]
        public async Task YanlisErisimKoduKaliciHatadir()
        {
            using var yazici = new SahteYazici();

            var hata = await Assert.ThrowsExceptionAsync<YaziciBaglantiHatasi>(() =>
                YaziciBaglantisi.TestEtAsync(Ayar(yazici.Port, kod: "87654321"), Bekleme));

            Assert.IsTrue(hata.Kalici, "yanlış kodla yeniden denemenin anlamı yok");
            StringAssert.Contains(hata.Message, "erişim kodunu kabul etmedi");
        }

        [TestMethod]
        public async Task BaskaCihazinSertifikasiReddedilir()
        {
            using var yazici = new SahteYazici(sertifikaAdi: "01P00A000000001");

            var hata = await Assert.ThrowsExceptionAsync<YaziciBaglantiHatasi>(() =>
                YaziciBaglantisi.TestEtAsync(Ayar(yazici.Port), Bekleme));

            Assert.IsTrue(hata.Kalici);
            StringAssert.Contains(hata.Message, "01P00A000000001");
            Assert.AreEqual(0, yazici.BaglantiSayisi, "erişim kodu başka cihaza gönderilmemeli");
        }

        [TestMethod]
        public async Task UlasilamayanYaziciGeciciHatadir()
        {
            int kapaliPort = BosPort();

            var hata = await Assert.ThrowsExceptionAsync<YaziciBaglantiHatasi>(() =>
                YaziciBaglantisi.TestEtAsync(Ayar(kapaliPort), Bekleme));

            Assert.IsFalse(hata.Kalici, "yazıcı kapalıysa sonra yeniden denenir");
            StringAssert.Contains(hata.Message, "ulaşılamadı");
        }

        [TestMethod]
        public async Task CevapVermeyenYaziciIcinSeriNumarasiHatirlatilir()
        {
            using var yazici = new SahteYazici { Sessiz = true };

            var hata = await Assert.ThrowsExceptionAsync<YaziciBaglantiHatasi>(() =>
                YaziciBaglantisi.TestEtAsync(Ayar(yazici.Port), TimeSpan.FromSeconds(1)));

            StringAssert.Contains(hata.Message, "Seri numarasını kontrol et");
        }

        [TestMethod]
        public async Task EksikAyarlaBaglanilmaz()
        {
            var hata = await Assert.ThrowsExceptionAsync<YaziciBaglantiHatasi>(() =>
                YaziciBaglantisi.TestEtAsync(new YaziciAyarlari { IpAdresi = "127.0.0.1" }, Bekleme));
            Assert.IsTrue(hata.Kalici);
        }

        [TestMethod]
        public async Task BaglantiKopuncaYenidenBaglanir()
        {
            using var yazici = new SahteYazici();
            using var baglanti = new YaziciBaglantisi { BeklemeHesabi = _ => TimeSpan.FromMilliseconds(200) };
            var durumlar = new BlockingCollection<YaziciDurumu>();
            baglanti.DurumDegisti += (_, d) => durumlar.Add(d);

            baglanti.Baslat(Ayar(yazici.Port));
            Bekle(durumlar, d => d.Baglanti == BaglantiDurumu.Bagli && d.VeriVar, "ilk bağlantı ve tam durum");

            await yazici.RaporGonderAsync("""{"print": {"mc_percent": 50, "layer_num": 150}}""");
            YaziciDurumu guncel = Bekle(durumlar, d => d.Yuzde == 50, "yazıcının gönderdiği değişiklik");
            Assert.AreEqual(150, guncel.Katman);
            Assert.AreEqual("Benchy", guncel.BaskiAdi, "değişmeyen alanlar korunur");

            yazici.BaglantilariKopar();
            YaziciDurumu koptu = Bekle(durumlar, d => d.Baglanti == BaglantiDurumu.Koptu, "kopma bildirimi");
            StringAssert.Contains(koptu.Mesaj, "yeniden denenecek");

            Bekle(durumlar, d => d.Baglanti == BaglantiDurumu.Bagli && d.VeriVar, "yeniden bağlanma");
            Assert.AreEqual(2, yazici.BaglantiSayisi);
            Assert.AreEqual(2, yazici.GelenIstekler.Count, "her bağlantıda tam durum yeniden istenir");
        }

        [TestMethod]
        public void YanlisErisimKodundaYenidenDenenmez()
        {
            using var yazici = new SahteYazici();
            using var baglanti = new YaziciBaglantisi { BeklemeHesabi = _ => TimeSpan.FromMilliseconds(100) };
            var durumlar = new BlockingCollection<YaziciDurumu>();
            baglanti.DurumDegisti += (_, d) => durumlar.Add(d);

            baglanti.Baslat(Ayar(yazici.Port, kod: "87654321"));
            YaziciDurumu hata = Bekle(durumlar, d => d.Baglanti == BaglantiDurumu.Hata, "kalıcı hata");
            StringAssert.Contains(hata.Mesaj, "erişim kodu");

            Thread.Sleep(500);
            Assert.IsFalse(durumlar.Any(d => d.Baglanti == BaglantiDurumu.Baglaniyor), "hatadan sonra yeniden denenmemeli");
        }

        [TestMethod]
        public void DurdurulanBaglantiBildirimGondermez()
        {
            using var yazici = new SahteYazici();
            using var baglanti = new YaziciBaglantisi();
            var durumlar = new BlockingCollection<YaziciDurumu>();
            baglanti.DurumDegisti += (_, d) => durumlar.Add(d);

            baglanti.Baslat(Ayar(yazici.Port));
            Bekle(durumlar, d => d.Baglanti == BaglantiDurumu.Bagli && d.VeriVar, "bağlantı");
            baglanti.Durdur();
            while (durumlar.TryTake(out _)) { }

            yazici.RaporGonderAsync("""{"print": {"mc_percent": 99}}""").Wait();
            Thread.Sleep(500);
            Assert.AreEqual(0, durumlar.Count, "durdurulduktan sonra gelen rapor işlenmemeli");
        }

        [TestMethod]
        public void HamDurumDosyayaYazilir()
        {
            using var yazici = new SahteYazici();
            string dosya = Path.Combine(Path.GetTempPath(), $"yazici_{Guid.NewGuid():N}.json");
            try
            {
                using var baglanti = new YaziciBaglantisi { HamDurumDosyasi = dosya };
                var durumlar = new BlockingCollection<YaziciDurumu>();
                baglanti.DurumDegisti += (_, d) => durumlar.Add(d);

                baglanti.Baslat(Ayar(yazici.Port));
                Bekle(durumlar, d => d.VeriVar, "ilk rapor");
                Thread.Sleep(200);

                StringAssert.Contains(File.ReadAllText(dosya), "\"gcode_state\": \"RUNNING\"");
            }
            finally
            {
                File.Delete(dosya);
            }
        }

        [TestMethod]
        public void AyarsizBaslatmaAyarlanmadiBildirir()
        {
            using var baglanti = new YaziciBaglantisi();
            YaziciDurumu? son = null;
            baglanti.DurumDegisti += (_, d) => son = d;

            baglanti.Baslat(new YaziciAyarlari());

            Assert.AreEqual(BaglantiDurumu.Ayarlanmadi, son?.Baglanti);
            Assert.AreEqual(BaglantiDurumu.Ayarlanmadi, baglanti.Durum.Baglanti);
        }

        [DataTestMethod]
        [DataRow(1, 5)]
        [DataRow(2, 10)]
        [DataRow(3, 20)]
        [DataRow(4, 40)]
        [DataRow(5, 60)]
        [DataRow(50, 60)]
        public void YenidenDenemeAraligiBuyur(int deneme, int saniye) =>
            Assert.AreEqual(TimeSpan.FromSeconds(saniye), YaziciBaglantisi.BeklemeSuresi(deneme));

        [TestMethod]
        public void SertifikaAdiSeriNumarasiOlmali()
        {
            using var dogru = SahteYazici.SertifikaOlustur("20P6TEST0000001");
            using var yanlis = SahteYazici.SertifikaOlustur("BASKA");

            Assert.IsTrue(YaziciBaglantisi.SertifikaGecerliMi(dogru, "20p6test0000001", out string? hata1));
            Assert.IsNull(hata1);
            Assert.IsFalse(YaziciBaglantisi.SertifikaGecerliMi(yanlis, "20P6TEST0000001", out string? hata2));
            StringAssert.Contains(hata2, "BASKA");
            Assert.IsFalse(YaziciBaglantisi.SertifikaGecerliMi(null, "20P6TEST0000001", out _));
        }

        /// <summary>Koşulu sağlayan durum gelene kadar bekler (en fazla 15 sn).</summary>
        private static YaziciDurumu Bekle(BlockingCollection<YaziciDurumu> durumlar, Func<YaziciDurumu, bool> kosul, string ne)
        {
            DateTime son = DateTime.Now + Bekleme;
            while (DateTime.Now < son)
            {
                if (durumlar.TryTake(out YaziciDurumu? d, TimeSpan.FromMilliseconds(100)) && kosul(d))
                    return d;
            }
            Assert.Fail($"Beklenen durum gelmedi: {ne}");
            return null!;
        }

        /// <summary>Şu an kimsenin dinlemediği bir port.</summary>
        private static int BosPort()
        {
            var dinleyici = new TcpListener(IPAddress.Loopback, 0);
            dinleyici.Start();
            int port = ((IPEndPoint)dinleyici.LocalEndpoint).Port;
            dinleyici.Stop();
            return port;
        }
    }
}
