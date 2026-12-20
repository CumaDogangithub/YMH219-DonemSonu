using FilamentDeposu.Models;
using FilamentDeposu.Services;

namespace FilamentDeposu.Tests
{
    /// <summary>
    /// Yapay zeka görevleri (asistan, rapor yorumu, makara önerisi) ve modele gönderilen veri özeti.
    /// Sağlayıcı yerine yanıtı hazır veren <see cref="SahteSaglayici"/> kullanılır.
    /// </summary>
    [TestClass]
    public class YapayZekaGorevleriTestleri
    {
        /// <summary>İsteği kaydeden, hazır yanıt dönen sağlayıcı.</summary>
        private sealed class SahteSaglayici : IYapayZekaSaglayici
        {
            private readonly string _yanit;

            public SahteSaglayici(string yanit) => _yanit = yanit;

            public YapayZekaIstegi? SonIstek { get; private set; }

            public string Ad => "Sahte";

            public Task<string> YanitlaAsync(YapayZekaIstegi istek, CancellationToken iptal = default)
            {
                SonIstek = istek;
                return Task.FromResult(_yanit);
            }
        }

        private static Spool Makara(int id, string marka, string malzeme, string renkAdi, string renkKodu, double kalan,
                                    string konum = "", bool aktif = true) => new()
        {
            Id = id,
            Brand = marka,
            Material = malzeme,
            Color = renkAdi,
            ColorHex = renkKodu,
            InitialWeight = 1000,
            RemainingWeight = kalan,
            Slot = konum,
            IsLoaded = konum.Length > 0,
            IsActive = aktif
        };

        private static BaskiRaporu OrnekRapor() => new()
        {
            Donem = RaporDonemi.Son12Ay,
            BaskiSayisi = 7,
            TamamlananSayisi = 3,
            BasarisizSayisi = 1,
            IptalSayisi = 2,
            SurenSayisi = 1,
            ToplamGram = 200,
            BosaGidenGram = 40.5,
            BasarisizOrani = 16.7,
            IptalOrani = 33.3,
            Aylik = new[] { new AylikHarcama(new DateTime(2026, 11, 1), 50, 2), new AylikHarcama(new DateTime(2026, 12, 1), 150, 5) },
            Malzemeler = new[] { new Dilim("PLA+", 150), new Dilim("PETG", 50) },
            Renkler = new[] { new Dilim("Kırmızı", 120, "#F72323"), new Dilim("Sarı", 80, "#F4EE2A") }
        };

        // ---------------------------------------------------------------
        // Veri özeti
        // ---------------------------------------------------------------

        [TestMethod]
        public void MakaraOzetiToplamiKonumuVeAzKalaniYazar()
        {
            string ozet = VeriOzeti.Makaralar(new[]
            {
                Makara(1, "eSUN", "PLA+", "Kırmızı", "#f72323", 749.8, "A4"),
                Makara(2, "Sunlu", "PETG", "", "#C2C2C2", 120, "EXT"),
                Makara(3, "Generic", "PLA", "Siyah", "#000000", 900, aktif: false)
            });

            StringAssert.Contains(ozet, "MAKARALAR (2 adet, toplam kalan 869,8 g");
            StringAssert.Contains(ozet, "- Makara #1 | eSUN PLA+ | renk: Kırmızı (#F72323) | kalan: 749,8 g / 1000 g (%75) | konum: " + YaziciKonumu.UzunAd("A4"));
            StringAssert.Contains(ozet, "- Makara #2 | Sunlu PETG | renk: #C2C2C2 | kalan: 120 g / 1000 g (%12) | konum: " + YaziciKonumu.UzunAd("EXT") + " | AZ KALDI");
            Assert.IsFalse(ozet.Contains("Makara #3"), "silinmiş makara özete girmez");
        }

        [TestMethod]
        public void MakaralarAzKalandanCokKalanaSiralanir()
        {
            // Model sıralama yapmak zorunda kalmasın: "en az kalan hangisi?" sorusunun yanıtı listenin başındadır.
            string ozet = VeriOzeti.Makaralar(new[]
            {
                Makara(1, "eSUN", "PLA+", "Kırmızı", "#F72323", 739.9, "A4"),
                Makara(2, "Sunlu", "PETG", "", "#C2C2C2", 803.8, "EXT"),
                Makara(3, "Porima", "PA-CF", "", "#161616", 1000, "A1"),
                Makara(4, "eSUN", "PLA+", "Mavi", "#2850E0", 739.9, "A2")
            });

            StringAssert.Contains(ozet, "kalan grama göre azdan çoğa sıralı");
            int[] sira = new[] { "Makara #1", "Makara #4", "Makara #2", "Makara #3" }
                .Select(ad => ozet.IndexOf(ad, StringComparison.Ordinal)).ToArray();
            CollectionAssert.AreEqual(sira.OrderBy(i => i).ToArray(), sira, "eşit kalanlarda numara sırası korunur");
            Assert.IsTrue(sira.All(i => i >= 0));
        }

        [TestMethod]
        public void MakaraYokkenOzetBunuSoyler()
        {
            StringAssert.Contains(VeriOzeti.Makaralar(Array.Empty<Spool>()), "(makara yok)");
        }

        [TestMethod]
        public void BaskiOzetiEnYenidenBaslarVeSinirlanir()
        {
            var baskilar = Enumerable.Range(1, 5).Select(i => new BaskiSatiri
            {
                Id = i,
                Tarih = new DateTime(2026, 12, i),
                Model = $"Model{i}",
                Filament = "eSUN PLA+",
                TahminiGram = 10 * i,
                KullanilanGram = 9.5 * i,
                Durum = "Tamamlandı"
            }).ToList();

            string ozet = VeriOzeti.Baskilar(baskilar, enFazla: 2);

            StringAssert.Contains(ozet, "BASKILAR (toplam 5 baskının en yeni 2 tanesi");
            StringAssert.Contains(ozet, "- 5 Aralık 2026 | Model5 | filament: eSUN PLA+ | tahmini 50 g, harcanan 47,5 g | durum: Tamamlandı");
            Assert.IsTrue(ozet.IndexOf("Model5", StringComparison.Ordinal) < ozet.IndexOf("Model4", StringComparison.Ordinal));
            Assert.IsFalse(ozet.Contains("Model3"));
            StringAssert.Contains(VeriOzeti.Baskilar(Array.Empty<BaskiSatiri>()), "(baskı yok)");
        }

        [TestMethod]
        public void RaporOzetiSayilariOranlariVeDagilimlariYazar()
        {
            string ozet = VeriOzeti.Rapor(OrnekRapor());

            StringAssert.Contains(ozet, "RAPOR (Son 12 ay (Kas 2026 – Ara 2026))");
            StringAssert.Contains(ozet, "- Baskı sayısı: 7 (tamamlanan 3, başarısız 1, iptal 2, süren 1)");
            StringAssert.Contains(ozet, "- Harcanan filament: 200 g");
            StringAssert.Contains(ozet, "- Boşa giden filament (başarısız ve iptal edilen baskılarda): 40,5 g");
            StringAssert.Contains(ozet, "- Başarısız baskı oranı: %16,7; iptal oranı: %33,3");
            StringAssert.Contains(ozet, "- Aylık harcama: Kas 2026: 50 g (2 baskı); Ara 2026: 150 g (5 baskı)");
            StringAssert.Contains(ozet, "- Malzemeye göre harcama: PLA+: 150 g (%75); PETG: 50 g (%25)");
            StringAssert.Contains(ozet, "- Renge göre harcama: Kırmızı: 120 g (%60); Sarı: 80 g (%40)");
        }

        [TestMethod]
        public void BosRaporOzetiOranHesaplanamadiginiSoyler()
        {
            string ozet = VeriOzeti.Rapor(new BaskiRaporu { Donem = RaporDonemi.TumZamanlar });

            StringAssert.Contains(ozet, "RAPOR (Tüm zamanlar)");
            StringAssert.Contains(ozet, "hesaplanamıyor");
            StringAssert.Contains(ozet, "- Aylık harcama: yok");
        }

        [TestMethod]
        public void TumOzetTarihleBaslarVeYaziciBilgisiIcermez()
        {
            string ozet = VeriOzeti.Hepsi(new[] { Makara(1, "eSUN", "PLA+", "Kırmızı", "#F72323", 500) },
                Array.Empty<BaskiSatiri>(), OrnekRapor(), new DateTime(2026, 12, 20));

            Assert.IsTrue(ozet.StartsWith("Bugünün tarihi: 20 Aralık 2026", StringComparison.Ordinal));
            StringAssert.Contains(ozet, "MAKARALAR (1 adet");
            StringAssert.Contains(ozet, "BASKILAR (0 adet");
            StringAssert.Contains(ozet, "RAPOR (");
            Assert.IsFalse(ozet.Contains("192.168", StringComparison.Ordinal));
        }

        // ---------------------------------------------------------------
        // Görevler
        // ---------------------------------------------------------------

        [TestMethod]
        public void IstekRoluOrtakKurallariVeriyiVeSoruyuTasir()
        {
            YapayZekaIstegi istek = new AsistanGorevi("  Hangi makaram bitmek üzere?  ", "MAKARALAR (1 adet)").IstegiHazirla();

            StringAssert.Contains(istek.Talimat, "Filament Deposu uygulamasının asistanısın");
            StringAssert.Contains(istek.Talimat, "Türkçe yanıt ver");
            StringAssert.Contains(istek.Talimat, "uydurma");
            YapayZekaMesaji mesaj = istek.Mesajlar.Single();
            Assert.IsTrue(mesaj.Kullanicidan);
            Assert.AreEqual("VERİLER\nMAKARALAR (1 adet)\n\nİSTEK\nHangi makaram bitmek üzere?", mesaj.Metin);
        }

        [TestMethod]
        public void AsistanYalnizcaSonKonusmalariGonderir()
        {
            var gecmis = Enumerable.Range(1, 12)
                .Select(i => new YapayZekaMesaji(i % 2 == 1, $"mesaj{i}"))
                .ToList();

            YapayZekaIstegi istek = new AsistanGorevi("Yeni soru", "veri", gecmis).IstegiHazirla();

            Assert.AreEqual(AsistanGorevi.EnFazlaGecmis + 1, istek.Mesajlar.Count);
            Assert.AreEqual("mesaj5", istek.Mesajlar[0].Metin, "en eski dört mesaj unutulur");
            Assert.AreEqual("mesaj12", istek.Mesajlar[^2].Metin);
            StringAssert.Contains(istek.Mesajlar[^1].Metin, "Yeni soru");
        }

        [DataTestMethod]
        [DataRow(null, "Bir soru yaz.")]
        [DataRow("   ", "Bir soru yaz.")]
        [DataRow("Kaç makaram var?", null)]
        public void AsistanSorusuDogrulanir(string? soru, string? beklenen)
        {
            Assert.AreEqual(beklenen, AsistanGorevi.SoruHatasi(soru));
        }

        [TestMethod]
        public void CokUzunSoruKabulEdilmez()
        {
            Assert.IsNull(AsistanGorevi.SoruHatasi(new string('a', AsistanGorevi.EnFazlaSoruUzunlugu)));
            StringAssert.Contains(AsistanGorevi.SoruHatasi(new string('a', AsistanGorevi.EnFazlaSoruUzunlugu + 1))!, "en fazla");
        }

        [TestMethod]
        public void BosSoruylaIstekHazirlanmaz()
        {
            Assert.ThrowsException<ArgumentException>(() => new AsistanGorevi(" ", "veri").IstegiHazirla());
        }

        [TestMethod]
        public void RaporYorumuRaporunSayilariniGonderir()
        {
            var gorev = new RaporYorumuGorevi(OrnekRapor());

            YapayZekaIstegi istek = gorev.IstegiHazirla();

            Assert.AreEqual("Rapor yorumu", gorev.Ad);
            string mesaj = istek.Mesajlar.Single().Metin;
            StringAssert.Contains(mesaj, "- Harcanan filament: 200 g");
            StringAssert.Contains(mesaj, "en fazla beş cümleyle yorumla");
            StringAssert.Contains(istek.Talimat, "raporunu yorumlayan");
        }

        [TestMethod]
        public void MakaraOnerisiFilamentleriPaylaVeMakaralariGonderir()
        {
            var gorev = new MakaraOnerisiGorevi("Benchy",
                new[] { new OneriFilamenti(1, "PLA", "#F72323", 100, 4), new OneriFilamenti(2, "PETG", "#123456", 20.5, null) },
                new[] { Makara(4, "eSUN", "PLA+", "Kırmızı", "#F72323", 749.8, "A4"), Makara(9, "Generic", "PLA", "Siyah", "#000000", 50, aktif: false) },
                guvenlikPayiYuzde: 10);

            string mesaj = gorev.IstegiHazirla().Mesajlar.Single().Metin;

            StringAssert.Contains(mesaj, "BASKI: Benchy");
            StringAssert.Contains(mesaj, "GÜVENLİK PAYI: %10");
            StringAssert.Contains(mesaj, "- Filament 1 | tür: PLA | renk: Kırmızı (#F72323) | gereken: 100 g (payla 110 g) | şu an seçili: Makara #4");
            StringAssert.Contains(mesaj, "- Filament 2 | tür: PETG | renk: #123456 | gereken: 20,5 g (payla 22,6 g) | şu an seçili: yok");
            StringAssert.Contains(mesaj, "- Makara #4 | eSUN PLA+");
            Assert.IsFalse(mesaj.Contains("Makara #9"), "silinmiş makara önerilmez");
        }

        [TestMethod]
        public void MakaralarNumarasiylaDegilAdiVeKonumuylaAnilir()
        {
            // Kullanıcı makarayı listede adı, rengi ve konumuyla görür; "Makara 6" ona bir şey anlatmaz.
            YapayZekaIstegi asistan = new AsistanGorevi("Hangi makaram bitmek üzere?", "veri").IstegiHazirla();
            YapayZekaIstegi oneri = new MakaraOnerisiGorevi("Benchy", new[] { new OneriFilamenti(1, "PLA", "#F72323", 100, null) },
                new[] { Makara(4, "eSUN", "PLA+", "Kırmızı", "#F72323", 749.8, "A4") }, 10).IstegiHazirla();
            YapayZekaIstegi yorum = new RaporYorumuGorevi(OrnekRapor()).IstegiHazirla();

            StringAssert.Contains(asistan.Talimat, "adını, rengini ve konumunu yaz");
            StringAssert.Contains(oneri.Talimat, "adını, rengini ve konumunu yaz");
            StringAssert.Contains(oneri.Mesajlar.Single().Metin, "önerdiğin makara (adı, rengi ve konumuyla)");
            foreach (YapayZekaIstegi istek in new[] { asistan, oneri, yorum })
                StringAssert.Contains(istek.Talimat, "\"sen\" diye hitap et");
        }

        [TestMethod]
        public void FilamentsizMakaraOnerisiIstenemez()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new MakaraOnerisiGorevi("x", Array.Empty<OneriFilamenti>(), Array.Empty<Spool>(), 10));
        }

        [TestMethod]
        public async Task GorevSaglayiciyiCalistirirVeYanitiTemizler()
        {
            var saglayici = new SahteSaglayici("## Özet\n**Kırmızı PLA+** bitmek üzere.\n* Yenisini al\n- `A4` yuvasında");
            YapayZekaGorevi gorev = new AsistanGorevi("Hangi makaram bitmek üzere?", "veri");

            string yanit = await gorev.CalistirAsync(saglayici);

            Assert.AreEqual("Özet\nKırmızı PLA+ bitmek üzere.\n• Yenisini al\n• A4 yuvasında", yanit);
            StringAssert.Contains(saglayici.SonIstek!.Mesajlar[^1].Metin, "Hangi makaram bitmek üzere?");
        }

        [TestMethod]
        public async Task BosYanitHataSayilir()
        {
            YapayZekaGorevi gorev = new RaporYorumuGorevi(OrnekRapor());

            YapayZekaHatasi hata = await Assert.ThrowsExceptionAsync<YapayZekaHatasi>(() => gorev.CalistirAsync(new SahteSaglayici("  \n ")));

            StringAssert.Contains(hata.Message, "boş yanıt");
        }

        [DataTestMethod]
        [DataRow(null, "")]
        [DataRow("düz metin", "düz metin")]
        [DataRow("  # Başlık\r\nsatır  ", "Başlık\nsatır")]
        [DataRow("1. **bir**\n2. __iki__", "1. bir\n2. iki")]
        [DataRow("- a\n  * b", "• a\n  • b")]
        public void MarkdownIsaretleriTemizlenir(string? girdi, string beklenen)
        {
            Assert.AreEqual(beklenen, YapayZekaGorevi.MarkdownTemizle(girdi));
        }
    }
}
