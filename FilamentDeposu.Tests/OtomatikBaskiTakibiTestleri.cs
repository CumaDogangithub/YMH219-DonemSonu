using System.Globalization;
using System.IO;
using System.IO.Compression;
using FilamentDeposu.Data;
using FilamentDeposu.Models;
using FilamentDeposu.Services;
using Microsoft.EntityFrameworkCore;

namespace FilamentDeposu.Tests
{
    /// <summary>
    /// OtomatikBaskiTakibi: yazıcının durumundan baskı başlayınca "Basılıyor" kaydı açıp gramları düşme,
    /// iptal edilen / yarıda kalan baskıda kullanılmayanı geri ekleme. Dosya indirme sahte: hazırlanan
    /// .gcode.3mf dosyası arşive kopyalanır.
    /// </summary>
    [TestClass]
    public class OtomatikBaskiTakibiTestleri : VeritabaniTesti
    {
        private const string Gorev = "1537417623";
        private const string Baglanti = "https://or-cloud-upload-prod.s3.us-west-2.amazonaws.com/users/0/models/0/USa2009b0a8e42b5_1219734138_1.3mf?X-Amz-Expires=3600";
        private const long IptalKodu = 0x0300400C;

        /// <summary>Gerçek FlexiHeartV2 EC dosyası (X2D): 1. filament beyaz PLA 2,17 g, 2. kırmızı PLA 46,01 g.</summary>
        private const string FlexiHeartDilimBilgisi = """
            <?xml version="1.0" encoding="UTF-8"?>
            <config>
              <plate>
                <metadata key="index" value="1"/>
                <metadata key="prediction" value="15264"/>
                <metadata key="weight" value="48.18"/>
                <filament id="1" tray_info_idx="GFA00" type="PLA" color="#FFFFFF" used_m="0.72" used_g="2.17"/>
                <filament id="2" tray_info_idx="GFA01" type="PLA" color="#DE4343" used_m="14.49" used_g="46.01"/>
              </plate>
            </config>
            """;

        private const string IkiPlakaliDilimBilgisi = """
            <?xml version="1.0" encoding="UTF-8"?>
            <config>
              <plate>
                <metadata key="index" value="1"/>
                <metadata key="prediction" value="600"/>
                <filament id="1" type="PLA" color="#F72323" used_m="1" used_g="3"/>
              </plate>
              <plate>
                <metadata key="index" value="2"/>
                <metadata key="prediction" value="5400"/>
                <filament id="1" type="PETG" color="#46A8F9" used_m="4" used_g="12.5"/>
              </plate>
            </config>
            """;

        private readonly BaskiService _baskilar = new();
        private readonly List<string> _indirilenAdresler = new();
        private readonly List<BaskiBildirimi> _bildirimler = new();
        private Exception? _indirmeHatasi;
        private string _kaynakDosya = string.Empty;

        private Spool _kirmizi = null!;   // AMS A4, 771 g
        private Spool _beyaz = null!;     // harici makara, 500 g
        private Spool _petg = null!;      // rafta, 803 g

        [TestInitialize]
        public void Hazirla()
        {
            Makaralar.VeritabaniniHazirla();
            _kirmizi = Makaralar.Ekle(Sablon("eSUN", "PLA+", "#F72323", 1000, 771, konum: "A4"))[0];
            _beyaz = Makaralar.Ekle(Sablon("Generic", "PLA", "#FFFFFF", 1000, 500, konum: YaziciKonumu.Harici))[0];
            _petg = Makaralar.Ekle(Sablon("Sunlu", "PETG", "#46A8F9", 1000, 803))[0];
            _kaynakDosya = DosyaHazirla("FlexiHeart.gcode.3mf", FlexiHeartDilimBilgisi);
        }

        private string DosyaHazirla(string ad, string dilimBilgisi)
        {
            string yol = Path.Combine(Path.GetDirectoryName(VeritabaniDosyasi)!, ad);
            using ZipArchive arsiv = ZipFile.Open(yol, ZipArchiveMode.Create);
            using (var yazici = new StreamWriter(arsiv.CreateEntry("Metadata/slice_info.config").Open()))
                yazici.Write(dilimBilgisi);
            using (var yazici = new StreamWriter(arsiv.CreateEntry("Metadata/plate_1.gcode").Open()))
                yazici.Write("; gcode");
            return yol;
        }

        private OtomatikBaskiTakibi YeniTakip(double? guvenlikPayi = null)
        {
            var takip = new OtomatikBaskiTakibi(_baskilar, Makaralar, (adres, hedef, _) =>
            {
                _indirilenAdresler.Add(adres);
                if (_indirmeHatasi != null)
                    throw _indirmeHatasi;
                Directory.CreateDirectory(Path.GetDirectoryName(hedef)!);
                File.Copy(_kaynakDosya, hedef, overwrite: true);
                return Task.CompletedTask;
            }, guvenlikPayi is double pay ? () => pay : null);
            takip.Bildirim += (_, b) => _bildirimler.Add(b);
            return takip;
        }

        private static YaziciDurumu Durum(string durum, int yuzde = 0, string gorev = Gorev, long hata = 0,
                                          string baglanti = Baglanti, int? plaka = 1, string[]? yuvalar = null) => new()
        {
            Baglanti = BaglantiDurumu.Bagli,
            SonRapor = DateTime.Now,
            BaskiDurumu = durum,
            BaskiAdi = "FlexiHeartV2 EC",
            GorevNo = gorev,
            Yuzde = yuzde,
            HataKodu = hata,
            DosyaBaglantisi = baglanti,
            PlakaNo = plaka,
            FilamentYuvalari = yuvalar ?? new[] { "EXT2", "A4", "", "", "", "" }
        };

        private static List<PrintJob> Kayitlar()
        {
            using var db = new AppDbContext();
            return db.PrintJobs.AsNoTracking().Include(b => b.Filaments).OrderBy(b => b.Id).ToList();
        }

        private static PrintJob TekKayit() => Kayitlar().Single();

        // ===============================================================
        // Kaydı açma
        // ===============================================================

        [TestMethod]
        public async Task BaskiBaslayincaKayitAcilirVeGramlarDusulur()
        {
            OtomatikBaskiTakibi takip = YeniTakip();
            await takip.IsleAsync(Durum("PREPARE"));
            Assert.AreEqual(0, _indirilenAdresler.Count, "hazırlık sırasında kayıt açılmaz (rapor önceki baskıdan kalmış olabilir)");

            await takip.IsleAsync(Durum("RUNNING", yuzde: 1));

            CollectionAssert.AreEqual(new[] { Baglanti }, _indirilenAdresler);
            PrintJob kayit = TekKayit();
            Assert.AreEqual(PrintJob.Basiliyor, kayit.Status);
            Assert.AreEqual(Gorev, kayit.PrinterTaskId);
            Assert.AreEqual("FlexiHeartV2 EC", kayit.ModelName);
            Assert.AreEqual(1, kayit.PlateIndex);
            Assert.AreEqual(15264, kayit.EstimatedSeconds);
            Assert.AreEqual(48.18, kayit.EstimatedGrams, 0.001);
            Assert.AreEqual(48.18, kayit.ActualUsedGrams, 0.001, "gramlar baskı başlarken düşülür");
            Assert.IsNull(kayit.FinishedAt);
            Assert.AreEqual("FlexiHeartV2 EC_1537417623.gcode.3mf", kayit.FileName);
            Assert.IsTrue(BaskiArsivi.ArsivdeMi(kayit.FilePath) && File.Exists(kayit.FilePath), "dosya arşivde saklanır");

            List<PrintJobFilament> satirlar = kayit.Filaments.OrderBy(f => f.FilamentNo).ToList();
            Assert.AreEqual(2, satirlar.Count);
            Assert.AreEqual(_beyaz.Id, satirlar[0].SpoolId, "1. filament harici makaradan (EXT2)");
            Assert.AreEqual(_kirmizi.Id, satirlar[1].SpoolId, "2. filament AMS A4'teki makaradan");
            Assert.AreEqual(46.01, satirlar[1].EstimatedGrams, 0.001);
            Assert.IsTrue(satirlar.All(f => f.UsedGrams == f.EstimatedGrams));
            Assert.AreEqual(724.99, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001);
            Assert.AreEqual(497.83, MakaraGetir(_beyaz.Id).RemainingWeight, 0.001);

            Assert.AreEqual(1, _bildirimler.Count);
            Assert.AreEqual("Baskı başladı", _bildirimler[0].Baslik);
            Assert.IsTrue(_bildirimler[0].KayitDegisti);
            Assert.IsFalse(_bildirimler[0].Uyari);
            Assert.IsFalse(_bildirimler[0].WindowsBildirimi, "filament yetiyorsa Windows bildirimi verilmez");
            StringAssert.EndsWith(takip.KayitNotu, "düşüldü");
        }

        [TestMethod]
        public async Task AyniBaskiIkinciKezKaydedilmez()
        {
            OtomatikBaskiTakibi takip = YeniTakip();
            await takip.IsleAsync(Durum("RUNNING", yuzde: 1));
            await takip.IsleAsync(Durum("RUNNING", yuzde: 5));
            await takip.IsleAsync(Durum("PAUSE", yuzde: 5));
            await takip.IsleAsync(Durum("RUNNING", yuzde: 6));

            Assert.AreEqual(1, Kayitlar().Count);
            Assert.AreEqual(1, _indirilenAdresler.Count);
            Assert.AreEqual(1, _bildirimler.Count);
            Assert.AreEqual(724.99, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001, "gram bir kez düşülür");
        }

        [TestMethod]
        public async Task BaglantiYokkenIslenmez()
        {
            OtomatikBaskiTakibi takip = YeniTakip();
            await takip.IsleAsync(Durum("RUNNING") with { Baglanti = BaglantiDurumu.Koptu });
            await takip.IsleAsync(Durum("RUNNING", gorev: ""));

            Assert.AreEqual(0, Kayitlar().Count);
            Assert.AreEqual(0, _indirilenAdresler.Count);
        }

        // ===============================================================
        // Baskı başında filament yetmeyecekse Windows bildirimi
        // ===============================================================

        private void KalaniAyarla(Spool makara, double gram)
        {
            Spool m = MakaraGetir(makara.Id);
            m.RemainingWeight = gram;
            Makaralar.Guncelle(m);
        }

        private static string G(double gram) => gram.ToString("0.##", CultureInfo.CurrentCulture) + " g";

        private string MakaraAdi(Spool makara)
        {
            Spool m = MakaraGetir(makara.Id);
            return $"{m.DisplayName} ({m.ColorLabel})";
        }

        [TestMethod]
        public async Task FilamentYetmeyecekseWindowsBildirimiVerilir()
        {
            KalaniAyarla(_kirmizi, 30);   // 2. filament 46,01 g istiyor
            OtomatikBaskiTakibi takip = YeniTakip(guvenlikPayi: 10);

            await takip.IsleAsync(Durum("RUNNING", yuzde: 1));

            BaskiBildirimi bildirim = _bildirimler.Single();
            Assert.IsTrue(bildirim.WindowsBildirimi);
            Assert.IsTrue(bildirim.Uyari);
            Assert.IsTrue(bildirim.KayitDegisti);
            Assert.AreEqual("Filament yetmeyecek", bildirim.Baslik);
            StringAssert.StartsWith(bildirim.Metin, "FlexiHeartV2 EC başladı.");
            StringAssert.Contains(bildirim.Metin, $"{MakaraAdi(_kirmizi)}: {G(46.01)} gerekiyor, makarada {G(30)} var.");
            Assert.IsFalse(bildirim.Metin.Contains(MakaraAdi(_beyaz)), "yeten makara yazılmaz");
            StringAssert.EndsWith(takip.KayitNotu, "filament yetmeyecek");
            StringAssert.Contains(takip.KayitAyrintisi, "gerekiyor, makarada");

            // Kayıt yine açılır, gramlar düşülür.
            Assert.AreEqual(PrintJob.Basiliyor, TekKayit().Status);
            Assert.AreEqual(0, MakaraGetir(_kirmizi.Id).RemainingWeight);
            Assert.AreEqual(497.83, MakaraGetir(_beyaz.Id).RemainingWeight, 0.001);
        }

        [TestMethod]
        public async Task GuvenlikPayinaGirenMakaraIcinSinirdaUyarisiVerilir()
        {
            KalaniAyarla(_kirmizi, 48);   // 46,01 g yetiyor ama %10 güvenlik payıyla 50,61 g gerekir
            OtomatikBaskiTakibi takip = YeniTakip(guvenlikPayi: 10);

            await takip.IsleAsync(Durum("RUNNING", yuzde: 1));

            BaskiBildirimi bildirim = _bildirimler.Single();
            Assert.IsTrue(bildirim.WindowsBildirimi);
            Assert.AreEqual("Filament sınırda", bildirim.Baslik);
            StringAssert.Contains(bildirim.Metin, $"{MakaraAdi(_kirmizi)}: {G(46.01)} gerekiyor, makarada {G(48)} var");
            StringAssert.Contains(bildirim.Metin, $"%10 güvenlik payıyla {G(50.61)} gerekir");
            StringAssert.EndsWith(takip.KayitNotu, "filament sınırda");
            Assert.AreEqual(1.99, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001);
        }

        [TestMethod]
        public async Task TamYetenFilamentteGuvenlikPayiYoksaUyarilmaz()
        {
            KalaniAyarla(_kirmizi, 46.01);
            OtomatikBaskiTakibi takip = YeniTakip(guvenlikPayi: 0);

            await takip.IsleAsync(Durum("RUNNING", yuzde: 1));

            BaskiBildirimi bildirim = _bildirimler.Single();
            Assert.IsFalse(bildirim.WindowsBildirimi);
            Assert.AreEqual("Baskı başladı", bildirim.Baslik);
            Assert.AreEqual(0, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001);
        }

        [TestMethod]
        public async Task YetmeyecegiBildirilenBaskiIptalEdilinceMakaraEskiGraminaDoner()
        {
            KalaniAyarla(_kirmizi, 30);
            OtomatikBaskiTakibi takip = YeniTakip();
            await takip.IsleAsync(Durum("RUNNING"));
            Assert.AreEqual(0, MakaraGetir(_kirmizi.Id).RemainingWeight);

            await takip.IsleAsync(Durum("FAILED", hata: IptalKodu));

            Assert.AreEqual(30, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001, "makarada olmayan 16,01 g geri eklenmez");
            Assert.AreEqual(500, MakaraGetir(_beyaz.Id).RemainingWeight, 0.001);
            Assert.AreEqual("Baskı iptal edildi", _bildirimler.Last().Baslik);
            StringAssert.StartsWith(takip.KayitNotu, $"{G(32.17)} geri eklendi");
        }

        // ===============================================================
        // Bitiş: tamamlandıysa öyle kalır, yarıda kaldıysa kullanılmayan geri eklenir
        // ===============================================================

        [TestMethod]
        public async Task BaskiBitinceDusulenGramlarOlduguGibiKalir()
        {
            OtomatikBaskiTakibi takip = YeniTakip();
            await takip.IsleAsync(Durum("RUNNING", yuzde: 10));
            await takip.IsleAsync(Durum("RUNNING", yuzde: 60));
            await takip.IsleAsync(Durum("FINISH", yuzde: 100));
            await takip.IsleAsync(Durum("FINISH", yuzde: 100));   // yazıcı aynı durumu bildirmeye devam eder

            PrintJob kayit = TekKayit();
            Assert.AreEqual(PrintJob.Tamamlandi, kayit.Status);
            Assert.IsNotNull(kayit.FinishedAt);
            Assert.AreEqual(48.18, kayit.ActualUsedGrams, 0.001);
            Assert.AreEqual(724.99, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001, "bitişte ayrıca düşülmez");
            Assert.AreEqual(497.83, MakaraGetir(_beyaz.Id).RemainingWeight, 0.001);

            Assert.AreEqual(2, _bildirimler.Count);
            Assert.AreEqual("Baskı bitti", _bildirimler[1].Baslik);
            Assert.IsTrue(_bildirimler[1].KayitDegisti);
            StringAssert.StartsWith(takip.KayitNotu, "Tamamlandı");
        }

        [TestMethod]
        public async Task IptalEdilinceKullanilmayanFilamentGeriEklenir()
        {
            OtomatikBaskiTakibi takip = YeniTakip();
            await takip.IsleAsync(Durum("RUNNING", yuzde: 40));
            await takip.IsleAsync(Durum("FAILED", yuzde: 0, hata: IptalKodu));   // yazıcı yüzdeyi sıfırlasa da

            PrintJob kayit = TekKayit();
            Assert.AreEqual(PrintJob.IptalEdildi, kayit.Status);
            Assert.AreEqual(19.27, kayit.ActualUsedGrams, 0.001, "%40 kullanıldı: 0,87 + 18,40");
            Assert.AreEqual(752.6, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001, "771 - 46,01 + 27,61");
            Assert.AreEqual(499.13, MakaraGetir(_beyaz.Id).RemainingWeight, 0.001, "500 - 2,17 + 1,30");
            Assert.AreEqual("Baskı iptal edildi", _bildirimler.Last().Baslik);
            StringAssert.Contains(_bildirimler.Last().Metin, "geri eklendi");
            StringAssert.EndsWith(takip.KayitNotu, "geri eklendi");
        }

        [TestMethod]
        public async Task HemenIptalEdilenBaskininTumGramiGeriEklenir()
        {
            OtomatikBaskiTakibi takip = YeniTakip();
            await takip.IsleAsync(Durum("RUNNING", yuzde: 0));
            await takip.IsleAsync(Durum("FAILED", yuzde: 0, hata: IptalKodu));

            Assert.AreEqual(0, TekKayit().ActualUsedGrams);
            Assert.AreEqual(771, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001);
            Assert.AreEqual(500, MakaraGetir(_beyaz.Id).RemainingWeight, 0.001);
        }

        [TestMethod]
        public async Task IptalKoduSonradanGelirseDurumIptalOlur()
        {
            OtomatikBaskiTakibi takip = YeniTakip();
            await takip.IsleAsync(Durum("RUNNING", yuzde: 40));
            await takip.IsleAsync(Durum("FAILED", yuzde: 40));   // yazıcı önce durumu, sonra iptal kodunu gönderebiliyor

            Assert.AreEqual(PrintJob.Basarisiz, TekKayit().Status);
            Assert.AreEqual("Baskı durdu", _bildirimler.Last().Baslik);
            double kalan = MakaraGetir(_kirmizi.Id).RemainingWeight;

            await takip.IsleAsync(Durum("FAILED", yuzde: 40, hata: IptalKodu));

            Assert.AreEqual(PrintJob.IptalEdildi, TekKayit().Status);
            Assert.AreEqual(19.27, TekKayit().ActualUsedGrams, 0.001);
            Assert.AreEqual(kalan, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001, "gram yeniden hesaplanmaz");
            Assert.IsTrue(_bildirimler.Last().Sessiz && _bildirimler.Last().KayitDegisti);
        }

        [TestMethod]
        public async Task UygulamaAcilincaBasarisizGorunenIptalDuzeltilir()
        {
            OtomatikBaskiTakibi ilk = YeniTakip();
            await ilk.IsleAsync(Durum("RUNNING", yuzde: 0));
            await ilk.IsleAsync(Durum("FAILED", yuzde: 0));

            await YeniTakip().IsleAsync(Durum("FAILED", yuzde: 0, hata: IptalKodu));   // uygulama yeniden açıldı

            Assert.AreEqual(PrintJob.IptalEdildi, TekKayit().Status);
        }

        [TestMethod]
        public async Task HatayaDusenBaskiBasarisizSayilir()
        {
            OtomatikBaskiTakibi takip = YeniTakip();
            await takip.IsleAsync(Durum("RUNNING", yuzde: 70));
            await takip.IsleAsync(Durum("FAILED", yuzde: 75, hata: 0x07008011));

            PrintJob kayit = TekKayit();
            Assert.AreEqual(PrintJob.Basarisiz, kayit.Status);
            Assert.AreEqual(Math.Round(2.17 * 0.75, 2) + Math.Round(46.01 * 0.75, 2), kayit.ActualUsedGrams, 0.001);
            Assert.AreEqual(771 - Math.Round(46.01 * 0.75, 2), MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001);
            Assert.AreEqual("Baskı yarıda kaldı", _bildirimler.Last().Baslik);
        }

        // ===============================================================
        // Uygulama yeniden açıldı / kapalıyken olanlar
        // ===============================================================

        [TestMethod]
        public async Task UygulamaBaskiSurerkenYenidenAcilincaKayitDevamEder()
        {
            await YeniTakip().IsleAsync(Durum("RUNNING", yuzde: 20));

            OtomatikBaskiTakibi yeni = YeniTakip();   // uygulama kapanıp açıldı
            await yeni.IsleAsync(Durum("RUNNING", yuzde: 30));
            Assert.AreEqual(724.99, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001, "gram ikinci kez düşülmez");
            await yeni.IsleAsync(Durum("FAILED", yuzde: 0, hata: IptalKodu));

            Assert.AreEqual(1, _indirilenAdresler.Count, "dosya yeniden indirilmez");
            PrintJob kayit = TekKayit();
            Assert.AreEqual(PrintJob.IptalEdildi, kayit.Status);
            Assert.AreEqual(Math.Round(2.17 * 0.3, 2) + Math.Round(46.01 * 0.3, 2), kayit.ActualUsedGrams, 0.001,
                "yeniden açılınca görülen en yüksek yüzde (%30)");
        }

        [TestMethod]
        public async Task YedekGeriYuklenipKayitSilinirseBaskiYenidenKaydedilir()
        {
            OtomatikBaskiTakibi takip = YeniTakip();
            await takip.IsleAsync(Durum("RUNNING", yuzde: 20));
            int ilkKayit = TekKayit().Id;

            // Baskıdan önce alınmış yedek geri yüklendi: veritabanında bu baskının kaydı yok, gramlar düşülmemiş.
            _baskilar.BaskiSil(ilkKayit);
            takip.Sifirla();
            await takip.IsleAsync(Durum("RUNNING", yuzde: 30));

            PrintJob kayit = TekKayit();
            Assert.AreEqual(PrintJob.Basiliyor, kayit.Status);
            Assert.AreNotEqual(ilkKayit, kayit.Id, "takip eski kayıt numarasını unutur, yeni kayıt açar");
            Assert.AreEqual(724.99, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001, "gramlar bir kez düşülür");

            await takip.IsleAsync(Durum("FINISH", yuzde: 100));
            Assert.AreEqual(PrintJob.Tamamlandi, TekKayit().Status);
        }

        [TestMethod]
        public async Task YedekGeriYuklenipKayitDuruyorsaTakipDevamEder()
        {
            OtomatikBaskiTakibi takip = YeniTakip();
            await takip.IsleAsync(Durum("RUNNING", yuzde: 20));

            takip.Sifirla();   // geri yüklenen yedekte bu baskının "Basılıyor" kaydı var
            Assert.AreEqual(string.Empty, takip.KayitNotu);
            await takip.IsleAsync(Durum("RUNNING", yuzde: 30));
            await takip.IsleAsync(Durum("FINISH", yuzde: 100));

            Assert.AreEqual(1, _indirilenAdresler.Count, "dosya yeniden indirilmez");
            Assert.AreEqual(PrintJob.Tamamlandi, TekKayit().Status);
            Assert.AreEqual(724.99, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001, "gram ikinci kez düşülmez");
        }

        [TestMethod]
        public async Task UygulamaKapaliykenBitenBaskiAcilistaKapatilir()
        {
            await YeniTakip().IsleAsync(Durum("RUNNING", yuzde: 20));
            await YeniTakip().IsleAsync(Durum("FINISH", yuzde: 100));

            Assert.AreEqual(PrintJob.Tamamlandi, TekKayit().Status);
            Assert.AreEqual(724.99, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001);
        }

        [TestMethod]
        public async Task BitisiGorulmeyenBaskininSonucuBilinmiyorOlur()
        {
            await YeniTakip().IsleAsync(Durum("RUNNING", yuzde: 20));

            // Uygulama kapalıyken baskı bitti ve yenisi başladı.
            OtomatikBaskiTakibi yeni = YeniTakip();
            await yeni.IsleAsync(Durum("RUNNING", yuzde: 3, gorev: "1537999999", baglanti: Baglanti + "&yeni"));

            List<PrintJob> kayitlar = Kayitlar();
            Assert.AreEqual(2, kayitlar.Count);
            Assert.AreEqual(PrintJob.Bilinmiyor, kayitlar[0].Status);
            Assert.AreEqual(48.18, kayitlar[0].ActualUsedGrams, 0.001, "sonucu bilinmeyen baskıda başta düşülen gram kalır");
            Assert.AreEqual(PrintJob.Basiliyor, kayitlar[1].Status);
            Assert.AreEqual(771 - 2 * 46.01, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001, "iki baskı da düşüldü");
            Assert.IsTrue(_bildirimler.Any(b => b.Uyari && b.Baslik == "Baskının sonucu bilinmiyor"));
        }

        [TestMethod]
        public async Task BaslangiciGorulmeyenBaskiKaydedilmez()
        {
            OtomatikBaskiTakibi takip = YeniTakip();
            await takip.IsleAsync(Durum("FINISH", yuzde: 100));
            await takip.IsleAsync(Durum("FAILED", yuzde: 50, hata: IptalKodu));

            Assert.AreEqual(0, Kayitlar().Count);
            Assert.AreEqual(0, _indirilenAdresler.Count);
            Assert.AreEqual(0, _bildirimler.Count);
        }

        // ===============================================================
        // Kayıt açılamayan durumlar
        // ===============================================================

        [TestMethod]
        public async Task DosyaBaglantisiYoksaKayitAcilmazVeBirKezBildirilir()
        {
            OtomatikBaskiTakibi takip = YeniTakip();
            await takip.IsleAsync(Durum("RUNNING", baglanti: ""));
            await takip.IsleAsync(Durum("RUNNING", yuzde: 2, baglanti: ""));
            await takip.IsleAsync(Durum("FINISH", yuzde: 100, baglanti: ""));

            Assert.AreEqual(0, Kayitlar().Count);
            Assert.AreEqual(0, _indirilenAdresler.Count);
            Assert.AreEqual(1, _bildirimler.Count);
            Assert.IsTrue(_bildirimler[0].Uyari);
            StringAssert.Contains(_bildirimler[0].Metin, "dosya bağlantısını göndermedi");
        }

        [TestMethod]
        public async Task IndirilemezseBirKezDenenirVeBildirilir()
        {
            _indirmeHatasi = new BaskiIndirmeHatasi("Dosya bağlantısının süresi dolmuş.");
            OtomatikBaskiTakibi takip = YeniTakip();
            await takip.IsleAsync(Durum("RUNNING", yuzde: 1));
            await takip.IsleAsync(Durum("RUNNING", yuzde: 2));

            Assert.AreEqual(0, Kayitlar().Count);
            Assert.AreEqual(1, _indirilenAdresler.Count, "her raporda yeniden denenmez");
            Assert.AreEqual(1, _bildirimler.Count);
            StringAssert.Contains(_bildirimler[0].Metin, "süresi dolmuş");
            Assert.AreEqual("Kaydedilemedi", takip.KayitNotu);
        }

        [TestMethod]
        public async Task OncekiBaskininBaglantisiYenidenKullanilmaz()
        {
            OtomatikBaskiTakibi takip = YeniTakip();
            await takip.IsleAsync(Durum("RUNNING", yuzde: 50));
            await takip.IsleAsync(Durum("FINISH", yuzde: 100));
            // Yazıcının belleğinden başlatılan baskıda yeni bağlantı gelmedi; birikmiş raporda eskisi duruyor.
            await takip.IsleAsync(Durum("RUNNING", yuzde: 1, gorev: "1538000000"));

            Assert.AreEqual(1, Kayitlar().Count);
            Assert.AreEqual(1, _indirilenAdresler.Count);
            StringAssert.Contains(_bildirimler.Last().Metin, "önceki baskıya ait");
        }

        [TestMethod]
        public async Task MakarasiBulunamayanFilamentNotaYazilir()
        {
            Makaralar.PasifeAl(_beyaz.Id);
            OtomatikBaskiTakibi takip = YeniTakip();
            await takip.IsleAsync(Durum("RUNNING", yuzde: 1));

            PrintJob kayit = TekKayit();
            Assert.AreEqual(1, kayit.Filaments.Count);
            Assert.AreEqual(_kirmizi.Id, kayit.Filaments[0].SpoolId);
            Assert.AreEqual(724.99, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001);
            StringAssert.Contains(kayit.Note, "1. filament");
            StringAssert.Contains(kayit.Note, "harici 2");
            Assert.IsTrue(_bildirimler.Single().Uyari);
        }

        [TestMethod]
        public async Task HicMakaraBulunamazsaKayitAcilmazVeDosyaSilinir()
        {
            Makaralar.PasifeAl(new[] { _beyaz.Id, _kirmizi.Id });
            OtomatikBaskiTakibi takip = YeniTakip();
            await takip.IsleAsync(Durum("RUNNING", yuzde: 1));

            Assert.AreEqual(0, Kayitlar().Count);
            Assert.IsFalse(File.Exists(BaskiArsivi.DosyaYolu("FlexiHeartV2 EC", Gorev)), "sahipsiz dosya arşivde kalmaz");
            StringAssert.Contains(_bildirimler.Single().Metin, "uyan makara bulunamadı");
        }

        // ===============================================================
        // Plaka ve makara eşleştirme
        // ===============================================================

        [TestMethod]
        public async Task BasilanPlakaninFilamentleriOkunur()
        {
            _kaynakDosya = DosyaHazirla("IkiPlaka.gcode.3mf", IkiPlakaliDilimBilgisi);
            OtomatikBaskiTakibi takip = YeniTakip();
            await takip.IsleAsync(Durum("RUNNING", yuzde: 1, plaka: 2, yuvalar: new[] { "A1" }));

            PrintJob kayit = TekKayit();
            Assert.AreEqual(2, kayit.PlateIndex);
            Assert.AreEqual(5400, kayit.EstimatedSeconds);
            Assert.AreEqual(_petg.Id, kayit.Filaments.Single().SpoolId, "A1 uygulamada boş: tür ve renge göre raftaki PETG");
            Assert.AreEqual(12.5, kayit.EstimatedGrams, 0.001);
            Assert.AreEqual(790.5, MakaraGetir(_petg.Id).RemainingWeight, 0.001);
        }

        [TestMethod]
        public void YuvadakiMakaraninTuruUymuyorsaTurVeRenkleEslestirilir()
        {
            Makaralar.KonumDegistir(_petg.Id, "A1");
            List<Spool> makaralar = Makaralar.AktifMakaralariGetir();
            var kirmiziPla = new DosyaFilamenti { No = 2, Tur = "PLA", RenkKodu = "#DE4343", Gram = 46.01 };

            Assert.AreEqual(_kirmizi.Id, OtomatikBaskiTakibi.MakaraBul("A1", kirmiziPla, makaralar),
                "A1'deki PETG değil, rengi yakın PLA makarası");
            Assert.AreEqual(_kirmizi.Id, OtomatikBaskiTakibi.MakaraBul("A4", kirmiziPla, makaralar));
            Assert.IsNull(OtomatikBaskiTakibi.MakaraBul("A4", new DosyaFilamenti { No = 1, Tur = "PA-CF", RenkKodu = "#161616", Gram = 5 }, makaralar));
        }

        [TestMethod]
        public async Task YalnizcaHttpsBaglantisindanIndirilir()
        {
            string hedef = BaskiArsivi.DosyaYolu("Kalp", "1");
            var hata = await Assert.ThrowsExceptionAsync<BaskiIndirmeHatasi>(() => BaskiArsivi.IndirAsync("http://ornek.com/a.3mf", hedef));
            StringAssert.Contains(hata.Message, "https");
            await Assert.ThrowsExceptionAsync<BaskiIndirmeHatasi>(() => BaskiArsivi.IndirAsync("ftp://192.168.1.104/a.3mf", hedef));
            Assert.IsFalse(File.Exists(hedef));
        }

        [TestMethod]
        public void SuresiDolanBaglantiAnlasilirAciklanir()
        {
            StringAssert.Contains(BaskiArsivi.DurumKoduMesaji(System.Net.HttpStatusCode.Forbidden), "süresi dolmuş");
            StringAssert.Contains(BaskiArsivi.DurumKoduMesaji(System.Net.HttpStatusCode.InternalServerError), "500");
        }

        [TestMethod]
        public void ArsivDosyaAdiTemizlenir()
        {
            string yol = BaskiArsivi.DosyaYolu("  Kalp / Anahtarlık  ", "42");
            Assert.IsTrue(BaskiArsivi.ArsivdeMi(yol));
            Assert.AreEqual("Kalp _ Anahtarlık_42.gcode.3mf", Path.GetFileName(yol));
            Assert.IsFalse(BaskiArsivi.ArsivdeMi(Path.Combine(Path.GetDirectoryName(VeritabaniDosyasi)!, "baskilar-yedek", "x.3mf")));
            Assert.IsFalse(BaskiArsivi.ArsivdeMi(""));
        }
    }
}
