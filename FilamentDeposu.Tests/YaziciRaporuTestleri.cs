using FilamentDeposu.Models;
using FilamentDeposu.Services;
using Newtonsoft.Json.Linq;

namespace FilamentDeposu.Tests
{
    /// <summary>YaziciRaporu: yazıcının MQTT raporlarını biriktirme ve ekrandaki özete çevirme.</summary>
    [TestClass]
    public class YaziciRaporuTestleri
    {
        /// <summary>Tek nozullu yazıcının (X1/P1 biçimi) "pushall" cevabı, kısaltılmış.</summary>
        internal const string TekNozulTamDurum = """
            {"print": {
              "command": "push_status", "msg": 0, "sequence_id": "1",
              "gcode_state": "RUNNING", "subtask_name": "Benchy", "gcode_file": "/data/Metadata/plate_1.gcode",
              "mc_percent": 45, "mc_remaining_time": 72, "layer_num": 120, "total_layer_num": 300,
              "print_error": 0,
              "nozzle_temper": 219.6, "nozzle_target_temper": 220,
              "bed_temper": "55.5", "bed_target_temper": 55, "chamber_temper": 31,
              "ams": {
                "tray_now": "2",
                "ams": [{"id": "0", "humidity": "4", "temp": "29.1", "tray": [
                  {"id": "0", "tray_type": "PLA", "tray_sub_brands": "PLA Basic", "tray_color": "F72323FF", "remain": 80, "tray_info_idx": "GFA00"},
                  {"id": "1", "tray_type": "PLA", "tray_sub_brands": "", "tray_color": "FFFFFFFF", "remain": -1, "tray_info_idx": "GFL99"},
                  {"id": "2", "tray_type": "PETG", "tray_sub_brands": "PETG HF", "tray_color": "00AE42FF", "remain": 55, "tray_info_idx": "GFG02"},
                  {"id": "3"}
                ]}]
              },
              "vt_tray": {"id": "254", "tray_type": "PETG", "tray_color": "161616FF", "remain": 0}
            }}
            """;

        private static JObject Biriktir(params string[] mesajlar)
        {
            var durum = new JObject();
            foreach (string mesaj in mesajlar)
                YaziciRaporu.Isle(durum, mesaj);
            return durum;
        }

        [TestMethod]
        public void TamDurumOkunur()
        {
            YaziciDurumu d = YaziciRaporu.Coz(Biriktir(TekNozulTamDurum));

            Assert.AreEqual("RUNNING", d.BaskiDurumu);
            Assert.AreEqual("Basılıyor", d.BaskiDurumuMetni);
            Assert.IsTrue(d.BaskiSuruyor);
            Assert.AreEqual("Benchy", d.BaskiAdi);
            Assert.AreEqual(45, d.Yuzde);
            Assert.AreEqual(72, d.KalanDakika, "mc_remaining_time dakikadır");
            Assert.AreEqual(120, d.Katman);
            Assert.AreEqual(300, d.ToplamKatman);
            Assert.AreEqual(0, d.HataKodu);

            Assert.AreEqual(1, d.Nozullar.Count);
            Assert.AreEqual(219.6, d.Nozullar[0].Anlik, 0.001);
            Assert.AreEqual(220, d.Nozullar[0].Hedef, 0.001);
            Assert.AreEqual(55.5, d.Tabla!.Value, 0.001, "metin olarak gelen sayı da okunur");
            Assert.AreEqual(55, d.TablaHedef!.Value, 0.001);
            Assert.AreEqual(31, d.Hazne!.Value, 0.001);
        }

        [TestMethod]
        public void AmsYuvalariVeHariciMakaraUygulamaKonumlariylaGelir()
        {
            YaziciDurumu d = YaziciRaporu.Coz(Biriktir(TekNozulTamDurum));

            CollectionAssert.AreEqual(new List<string> { "A1", "A2", "A3", "A4", "EXT" }, d.Yuvalar.Select(y => y.Konum).ToList());

            YaziciYuvasi a1 = d.Yuvalar[0];
            Assert.AreEqual("PLA", a1.Tur);
            Assert.AreEqual("PLA Basic", a1.AltTur);
            Assert.AreEqual("#F72323", a1.RenkKodu, "sondaki saydamlık atılır");
            Assert.AreEqual(80, a1.KalanYuzde);
            Assert.AreEqual("GFA00", a1.FilamentKodu);
            Assert.IsFalse(a1.Bos);

            Assert.IsNull(d.Yuvalar[1].KalanYuzde, "remain -1: bilinmiyor");
            Assert.IsTrue(d.Yuvalar[2].Kullaniliyor, "tray_now 2 → A3");
            Assert.IsFalse(d.Yuvalar[0].Kullaniliyor);
            Assert.IsTrue(d.Yuvalar[3].Bos, "yalnızca id'si olan yuva boştur");

            YaziciYuvasi harici = d.Yuvalar[4];
            Assert.IsTrue(harici.Harici);
            Assert.AreEqual("Harici", harici.Ad);
            Assert.AreEqual("PETG", harici.Tur);
            Assert.IsNull(harici.KalanYuzde, "harici makarada kalan ölçülmez (yazıcı 0 gönderir)");
        }

        [TestMethod]
        public void KismiGuncellemeEskiAlanlariKorur()
        {
            JObject durum = Biriktir(TekNozulTamDurum,
                """{"print": {"mc_percent": 46, "mc_remaining_time": 70, "layer_num": 123, "command": "push_status", "msg": 1}}""");

            YaziciDurumu d = YaziciRaporu.Coz(durum);
            Assert.AreEqual(46, d.Yuzde);
            Assert.AreEqual(70, d.KalanDakika);
            Assert.AreEqual(123, d.Katman);
            Assert.AreEqual("Benchy", d.BaskiAdi, "gelmeyen alan korunur");
            Assert.AreEqual(5, d.Yuvalar.Count);
        }

        [TestMethod]
        public void TepsisizAmsGuncellemesiYuvalariSilmez()
        {
            JObject durum = Biriktir(TekNozulTamDurum,
                """{"print": {"ams": {"ams": [{"id": "0", "humidity": "3", "temp": "30.2"}]}}}""");

            YaziciDurumu d = YaziciRaporu.Coz(durum);
            Assert.AreEqual(5, d.Yuvalar.Count);
            Assert.AreEqual("PLA", d.Yuvalar[0].Tur);
            Assert.AreEqual("3", (string?)durum.SelectToken("print.ams.ams[0].humidity"));
        }

        [TestMethod]
        public void BosalanYuvaBosGorunur()
        {
            JObject durum = Biriktir(TekNozulTamDurum, """
                {"print": {"ams": {"ams": [{"id": "0", "tray": [
                  {"id": "0"},
                  {"id": "1", "tray_type": "PLA", "tray_color": "FFFFFFFF", "remain": -1},
                  {"id": "2", "tray_type": "PETG", "tray_color": "00AE42FF", "remain": 54},
                  {"id": "3"}
                ]}]}}}
                """);

            YaziciDurumu d = YaziciRaporu.Coz(durum);
            Assert.IsTrue(d.Yuvalar[0].Bos, "makarası çıkarılan A1'in eski bilgisi kalmamalı");
            Assert.AreEqual(string.Empty, d.Yuvalar[0].Tur);
            Assert.AreEqual(54, d.Yuvalar[2].KalanYuzde);
        }

        [TestMethod]
        public void CiftNozulluYaziciOkunur()
        {
            // H2D/X2D biçimi: nozullar device.extruder.info'da, sıcaklık paketli (üst 16 bit hedef, alt 16 bit anlık);
            // harici makaralar vir_slot listesinde (254, 255); AMS "info" alanının 8–11. bitleri bağlı nozul.
            const string ciftNozul = """
                {"print": {
                  "gcode_state": "IDLE", "mc_percent": 0, "bed_temper": 24.8, "bed_target_temper": 0,
                  "device": {"extruder": {"state": 2, "info": [
                    {"id": 0, "temp": 14418135},
                    {"id": 1, "temp": 25}
                  ]}},
                  "ams": {"tray_now": "255", "ams": [{"id": "0", "info": "1103", "tray": [
                    {"id": "0", "tray_type": "PLA", "tray_color": "2850E0FF"},
                    {"id": "1"}, {"id": "2"}, {"id": "3"}
                  ]}]},
                  "vir_slot": [
                    {"id": "254", "tray_type": "PETG", "tray_color": "00AE42FF", "remain": -1},
                    {"id": "255", "tray_type": ""}
                  ]
                }}
                """;

            YaziciDurumu d = YaziciRaporu.Coz(Biriktir(ciftNozul));

            Assert.AreEqual("Hazır", d.BaskiDurumuMetni);
            Assert.IsFalse(d.BaskiSuruyor);
            Assert.AreEqual(2, d.Nozullar.Count);
            Assert.AreEqual(215, d.Nozullar[0].Anlik, 0.001, "14418135 = 220 << 16 | 215");
            Assert.AreEqual(220, d.Nozullar[0].Hedef, 0.001);
            Assert.AreEqual(25, d.Nozullar[1].Anlik, 0.001);
            Assert.AreEqual(0, d.Nozullar[1].Hedef, 0.001);

            CollectionAssert.AreEqual(new List<string> { "A1", "A2", "A3", "A4", "EXT", "EXT2" }, d.Yuvalar.Select(y => y.Konum).ToList());
            Assert.AreEqual(1, d.Yuvalar[0].NozulNo, "info 0x1103 → nozul 1");
            Assert.AreEqual("PETG", d.Yuvalar[4].Tur);
            Assert.AreEqual("Harici 2", d.Yuvalar[5].Ad);
            Assert.IsTrue(d.Yuvalar[5].Bos);
            Assert.IsFalse(d.Yuvalar.Any(y => y.Kullaniliyor), "tray_now 255: kullanılan yuva yok");
        }

        /// <summary>
        /// Gerçek bir X2D'nin (LAN Only kapalı, bulut modunda) "pushall" cevabından çözümlenen alanlar.
        /// Ağ bilgileri gibi diğer alanlar çıkarıldı. AMS sol nozula (1) bağlı.
        /// </summary>
        private const string GercekX2dRaporu = """
            {"print": {
              "gcode_state": "IDLE", "mc_percent": 0, "mc_remaining_time": 0, "layer_num": 0, "total_layer_num": 0,
              "subtask_name": "", "gcode_file": "", "print_error": 0,
              "nozzle_temper": 21.0, "nozzle_target_temper": 0.0, "bed_temper": 24.0, "bed_target_temper": 0.0,
              "device": {
                "extruder": {"state": 274, "info": [
                  {"id": 0, "temp": 21, "snow": 65280, "info": 1438},
                  {"id": 1, "temp": 23, "snow": 65279, "info": 1032}
                ]},
                "bed": {"info": {"temp": 24}, "state": 0},
                "ctc": {"info": {"temp": 25}, "state": 0}
              },
              "ams": {"tray_now": "255", "tray_tar": "255", "ams": [{"id": "0", "info": "11001103", "humidity": "2", "temp": "26.0", "tray": [
                {"id": "0", "tray_type": "PA-CF", "tray_sub_brands": "", "tray_color": "161616FF", "remain": -1, "tray_info_idx": "GFN98", "state": 11},
                {"id": "1", "tray_type": "PLA", "tray_sub_brands": "", "tray_color": "2850E0FF", "remain": -1, "tray_info_idx": "GFL95", "state": 11},
                {"id": "2", "tray_type": "PLA", "tray_sub_brands": "", "tray_color": "C1C1C1FF", "remain": -1, "tray_info_idx": "GFL95", "state": 11},
                {"id": "3", "tray_type": "PLA", "tray_sub_brands": "", "tray_color": "F72323FF", "remain": -1, "tray_info_idx": "GFL95", "state": 11}
              ]}]},
              "vir_slot": [
                {"id": "254", "tray_type": "TPU", "tray_sub_brands": "", "tray_color": "FFFFFFFF", "remain": 0, "tray_info_idx": "GFU99"},
                {"id": "255", "tray_type": "PLA", "tray_sub_brands": "", "tray_color": "FFFFFFFF", "remain": 0, "tray_info_idx": "GFL99"}
              ]
            }}
            """;

        [TestMethod]
        public void GercekX2dRaporuOkunur()
        {
            YaziciDurumu d = YaziciRaporu.Coz(Biriktir(GercekX2dRaporu));

            Assert.AreEqual("Hazır", d.BaskiDurumuMetni);
            Assert.IsFalse(d.BaskiSuruyor);
            Assert.AreEqual(2, d.Nozullar.Count, "çift nozul: device.extruder.info kullanılır");
            Assert.AreEqual(21, d.Nozullar[0].Anlik, 0.001);
            Assert.AreEqual(23, d.Nozullar[1].Anlik, 0.001);
            Assert.IsTrue(d.Nozullar.All(n => n.Hedef == 0));
            Assert.AreEqual(24, d.Tabla!.Value, 0.001);
            Assert.AreEqual(25, d.Hazne!.Value, 0.001, "X2D hazne sıcaklığını device.ctc'de gönderir");

            CollectionAssert.AreEqual(new List<string> { "A1", "A2", "A3", "A4", "EXT", "EXT2" }, d.Yuvalar.Select(y => y.Konum).ToList());
            CollectionAssert.AreEqual(new List<string> { "#161616", "#2850E0", "#C1C1C1", "#F72323", "#FFFFFF", "#FFFFFF" },
                d.Yuvalar.Select(y => y.RenkKodu).ToList());
            Assert.AreEqual("PA-CF", d.Yuvalar[0].Tur);
            Assert.IsTrue(d.Yuvalar.Take(4).All(y => y.NozulNo == 1), "AMS sol nozula bağlı (info 0x11001103)");
            Assert.IsTrue(d.Yuvalar.All(y => y.KalanYuzde == null), "AMS -1 (bilinmiyor), harici makarada ölçüm yok");
            Assert.AreEqual("TPU", d.Yuvalar[4].Tur);
            Assert.IsFalse(d.Yuvalar.Any(y => y.Kullaniliyor || y.Bos));
        }

        /// <summary>
        /// Gerçek X2D'nin bulut baskısı sırasındaki raporundan baskı görevi alanları (FlexiHeartV2 EC, 2 filament:
        /// 1. harici makara 255, 2. AMS A4). İndirme bağlantısının imzası çıkarıldı.
        /// </summary>
        private const string GercekX2dBaskiRaporu = """
            {"print": {
              "gcode_state": "RUNNING", "mc_percent": 12, "subtask_name": "FlexiHeartV2 EC",
              "gcode_file": "/data/Metadata/plate_1.gcode", "print_type": "cloud",
              "task_id": "1537417623", "subtask_id": "1537417623", "job_id": "1537417623", "lan_task_id": "0",
              "plate_idx": 1, "profile_id": "1219734138", "model_id": "USa2009b0a8e42b5",
              "url": "https://or-cloud-upload-prod.s3.us-west-2.amazonaws.com/users/0/models/0/USa2009b0a8e42b5_1219734138_1.3mf?X-Amz-Expires=3600",
              "mapping": [65280, 3],
              "ams_mapping": [-1, 3, -1, -1, -1, -1],
              "ams_mapping2": [{"ams_id": 255, "slot_id": 0}, {"ams_id": 0, "slot_id": 3}, {"ams_id": 255, "slot_id": 255},
                               {"ams_id": 255, "slot_id": 255}, {"ams_id": 255, "slot_id": 255}, {"ams_id": 255, "slot_id": 255}]
            }}
            """;

        [TestMethod]
        public void BaskiGoreviAlanlariOkunur()
        {
            YaziciDurumu d = YaziciRaporu.Coz(Biriktir(GercekX2dBaskiRaporu));

            Assert.AreEqual("1537417623", d.GorevNo);
            StringAssert.StartsWith(d.DosyaBaglantisi, "https://");
            Assert.AreEqual(1, d.PlakaNo);
            CollectionAssert.AreEqual(new List<string> { "EXT2", "A4", "", "", "", "" }, d.FilamentYuvalari.ToList(),
                "ams_mapping2 tercih edilir: 255/0 ikinci harici makara, 0/3 AMS A4, 255/255 kullanılmıyor");
        }

        [TestMethod]
        public void EskiBicimAmsEslemesiOkunur()
        {
            JObject durum = Biriktir("""{"print": {"gcode_state": "RUNNING", "task_id": "77", "ams_mapping": [0, 5, 254, -1]}}""");
            YaziciDurumu d = YaziciRaporu.Coz(durum);

            CollectionAssert.AreEqual(new List<string> { "A1", "B2", "EXT", "" }, d.FilamentYuvalari.ToList(),
                "tek nozul: ünite × 4 + yuva, 254 harici makara, -1 kullanılmıyor");
            Assert.AreEqual("", d.DosyaBaglantisi);
            Assert.IsNull(d.PlakaNo);
        }

        [DataTestMethod]
        [DataRow("1537417623", "1537417623", "1537417623")]
        [DataRow("0", "88", "88")]
        [DataRow("0", "0", "")]
        [DataRow("", "", "")]
        public void GorevNumarasi(string gorev, string altGorev, string beklenen)
        {
            JObject durum = Biriktir($$$"""{"print": {"gcode_state": "IDLE", "task_id": "{{{gorev}}}", "subtask_id": "{{{altGorev}}}"}}""");
            Assert.AreEqual(beklenen, YaziciRaporu.Coz(durum).GorevNo);
        }

        [DataTestMethod]
        [DataRow(0, 0, "A1")]
        [DataRow(0, 3, "A4")]
        [DataRow(1, 2, "B3")]
        [DataRow(128, 0, "HT1")]
        [DataRow(254, 0, "EXT")]
        [DataRow(255, 0, "EXT2")]
        [DataRow(255, 255, "")]
        [DataRow(4, 0, "")]
        public void EslemeKonumu(int ams, int yuva, string beklenen) =>
            Assert.AreEqual(beklenen, YaziciRaporu.EslemeKonumu(ams, yuva));

        [TestMethod]
        public void BitenBaskiSurmuyorSayilir()
        {
            JObject durum = Biriktir(TekNozulTamDurum, """{"print": {"gcode_state": "FINISH", "mc_percent": 100}}""");
            YaziciDurumu d = YaziciRaporu.Coz(durum);
            Assert.IsFalse(d.BaskiSuruyor);
            Assert.AreEqual("Bitti", d.BaskiDurumuMetni);
        }

        [DataTestMethod]
        [DataRow("bu json değil")]
        [DataRow("""{"info": {"command": "get_version"}}""")]
        [DataRow("""{"print": 5}""")]
        public void PrintBolumuOlmayanMesajAtlanir(string mesaj)
        {
            var durum = new JObject();
            Assert.IsFalse(YaziciRaporu.Isle(durum, mesaj));
            Assert.AreEqual(0, durum.Count);
        }

        [DataTestMethod]
        [DataRow(0, 0, "A1")]
        [DataRow(0, 3, "A4")]
        [DataRow(3, 3, "D4")]
        [DataRow(4, 0, "")]
        [DataRow(0, 4, "")]
        [DataRow(128, 0, "HT1")]
        [DataRow(129, 0, "HT2")]
        [DataRow(128, 1, "")]
        public void AmsKonumu(int unite, int yuva, string beklenen) =>
            Assert.AreEqual(beklenen, YaziciRaporu.AmsKonumu(unite, yuva));

        [DataTestMethod]
        [DataRow("F72323FF", "#F72323")]
        [DataRow("00000000", "#000000")]
        [DataRow("#abcdef", "#ABCDEF")]
        [DataRow("ABC", "")]
        [DataRow("GGGGGGFF", "")]
        [DataRow("", "")]
        public void RenkKodu(string ham, string beklenen) =>
            Assert.AreEqual(beklenen, YaziciRaporu.RenkKodu(ham));

        [TestMethod]
        public void BaglantiBilgisiOzeteEklenir()
        {
            var zaman = new DateTime(2026, 12, 7, 20, 30, 0);
            YaziciDurumu d = YaziciRaporu.Coz(Biriktir(TekNozulTamDurum), BaglantiDurumu.Koptu, "koptu", zaman);
            Assert.AreEqual(BaglantiDurumu.Koptu, d.Baglanti);
            Assert.AreEqual("koptu", d.Mesaj);
            Assert.AreEqual(zaman, d.SonRapor);
            Assert.IsTrue(d.VeriVar);
            Assert.IsFalse(YaziciDurumu.Ayarlanmadi().VeriVar);
        }
    }
}
