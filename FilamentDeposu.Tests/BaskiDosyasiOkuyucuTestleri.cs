using System.IO;
using System.IO.Compression;
using System.Xml.Linq;
using FilamentDeposu.Services;

namespace FilamentDeposu.Tests
{
    /// <summary>BaskiDosyasiOkuyucu: Bambu Studio'nun .gcode.3mf dosyasından plaka, süre ve filament gramlarını okuma.</summary>
    [TestClass]
    public class BaskiDosyasiOkuyucuTestleri
    {
        /// <summary>
        /// Bambu Studio 02.09 ile X2D için dilimlenmiş gerçek bir dosyanın (FlexiHeartV2 EC) slice_info.config içeriği.
        /// Bambu Studio'da görünen: 4 sa 14 dk, toplam 48,18 g.
        /// </summary>
        private const string GercekX2dDilimBilgisi = """
            <?xml version="1.0" encoding="UTF-8"?>
            <config>
              <header>
                <header_item key="X-BBL-Client-Type" value="slicer"/>
                <header_item key="X-BBL-Client-Version" value="02.09.01.70"/>
              </header>
              <plate>
                <metadata key="index" value="1"/>
                <metadata key="extruder_type" value="0 1"/>
                <metadata key="printer_model_id" value="N6"/>
                <metadata key="nozzle_diameters" value="0.4,0.4"/>
                <metadata key="prediction" value="15264"/>
                <metadata key="weight" value="48.18"/>
                <metadata key="first_layer_time" value="976,356689"/>
                <metadata key="filament_maps" value="2 1 1"/>
                <object identify_id="252" name="Heart" skipped="false" />
                <filament id="1" tray_info_idx="GFA00" type="PLA" color="#FFFFFF" used_m="0.72" used_g="2.17" group_id="1" nozzle_diameter="0.40" volume_type="Standard" used_for_object="true" used_for_support="false" directly_used="true" total_load_time="29.00" total_unload_time="0.00"/>
                <filament id="2" tray_info_idx="GFA01" type="PLA" color="#DE4343" used_m="14.49" used_g="46.01" group_id="0" nozzle_diameter="0.40" volume_type="Standard" used_for_object="true" used_for_support="false" directly_used="true" total_load_time="29.00" total_unload_time="0.00"/>
                <warning msg="not_support_traditional_timelapse" level="2" error_code ="10018003"  />
                <nozzle id="0" extruder_id="1" nozzle_diameter="0.4" volume_type="Standard"/>
                <layer_filament_lists>
                  <layer_filament_list filament_list="1" layer_ranges="0 15" />
                </layer_filament_lists>
              </plate>
            </config>
            """;

        private const string CokPlakaliDilimBilgisi = """
            <?xml version="1.0" encoding="UTF-8"?>
            <config>
              <plate>
                <metadata key="index" value="1"/>
                <metadata key="prediction" value="4823"/>
                <metadata key="weight" value="18.46"/>
                <filament id="1" type="PLA" color="#ff0000" used_m="4.823" used_g="14.21"/>
                <filament id="2" type="PLA" color="#FFFFFFFF" used_m="1.432" used_g="4.25"/>
              </plate>
              <plate>
                <metadata key="index" value="2"/>
              </plate>
              <plate>
                <metadata key="index" value="3"/>
                <metadata key="prediction" value="600.4"/>
                <filament id="1" type="PETG" color="#00AE42" used_m="1" used_g="3.5"/>
              </plate>
            </config>
            """;

        private string _klasor = string.Empty;

        [TestInitialize]
        public void Hazirla()
        {
            _klasor = Path.Combine(Path.GetTempPath(), "FilamentDeposuTestleri", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_klasor);
        }

        [TestCleanup]
        public void Temizle()
        {
            try { Directory.Delete(_klasor, recursive: true); }
            catch (IOException) { }
        }

        [TestMethod]
        public void GercekX2dDosyasininDegerleriBambuStudioIleAyni()
        {
            BaskiDosyasi dosya = BaskiDosyasiOkuyucu.Coz(XDocument.Parse(GercekX2dDilimBilgisi));

            Assert.AreEqual(1, dosya.Plakalar.Count);
            DosyaPlakasi plaka = dosya.Plakalar[0];
            Assert.AreEqual(1, plaka.No);
            Assert.AreEqual(15264, plaka.TahminiSaniye, "4 sa 14 dk 24 sn");
            Assert.AreEqual(48.18, plaka.ToplamGram, 0.001);
            Assert.AreEqual(2, plaka.Filamentler.Count);

            DosyaFilamenti beyaz = plaka.Filamentler[0];
            Assert.AreEqual(1, beyaz.No);
            Assert.AreEqual("PLA", beyaz.Tur);
            Assert.AreEqual("#FFFFFF", beyaz.RenkKodu);
            Assert.AreEqual(2.17, beyaz.Gram, 0.001);
            Assert.AreEqual(0.72, beyaz.Metre, 0.001);

            DosyaFilamenti kirmizi = plaka.Filamentler[1];
            Assert.AreEqual("#DE4343", kirmizi.RenkKodu);
            Assert.AreEqual(46.01, kirmizi.Gram, 0.001);
        }

        [TestMethod]
        public void DilimlenmemisPlakaAtlanirVeEksikDegerlerTamamlanir()
        {
            BaskiDosyasi dosya = BaskiDosyasiOkuyucu.Coz(XDocument.Parse(CokPlakaliDilimBilgisi));

            CollectionAssert.AreEqual(new List<int> { 1, 3 }, dosya.Plakalar.Select(p => p.No).ToList(), "filamentsiz 2. plaka atlanır");
            Assert.AreEqual("#FF0000", dosya.Plakalar[0].Filamentler[0].RenkKodu, "renk kodu büyük harf");
            Assert.AreEqual("#FFFFFF", dosya.Plakalar[0].Filamentler[1].RenkKodu, "alfa kanalı (#RRGGBBAA) atılır");
            Assert.AreEqual(4.82, dosya.Plakalar[0].Filamentler[0].Metre, 0.001, "metre 2 basamağa yuvarlanır");
            Assert.AreEqual(3.5, dosya.Plakalar[1].ToplamGram, 0.001, "weight yoksa filamentlerin toplamı");
            Assert.AreEqual(600, dosya.Plakalar[1].TahminiSaniye, "süre tam saniyeye yuvarlanır");
            Assert.AreEqual("Plaka 3", dosya.Plakalar[1].ToString());
        }

        [TestMethod]
        public void HicDilimlenmisPlakaYoksaAnlasilirHataVerir()
        {
            var hata = Assert.ThrowsException<BaskiDosyasiHatasi>(() =>
                BaskiDosyasiOkuyucu.Coz(XDocument.Parse("""<config><plate><metadata key="index" value="1"/></plate></config>""")));
            StringAssert.Contains(hata.Message, "dilimleme bilgisi yok");
        }

        [TestMethod]
        public void GcodeUcmfDosyasiOkunur()
        {
            string yol = Path.Combine(_klasor, "Benchy Kırmızı.gcode.3mf");
            using (ZipArchive zip = ZipFile.Open(yol, ZipArchiveMode.Create))
            {
                using (var yazici = new StreamWriter(zip.CreateEntry("Metadata/slice_info.config").Open()))
                    yazici.Write(GercekX2dDilimBilgisi);
                using (var yazici = new StreamWriter(zip.CreateEntry("Metadata/plate_1.gcode").Open()))
                    yazici.Write("; gcode");
            }

            BaskiDosyasi dosya = BaskiDosyasiOkuyucu.Oku(yol);

            Assert.AreEqual(Path.GetFullPath(yol), dosya.Yol);
            Assert.AreEqual("Benchy Kırmızı.gcode.3mf", dosya.DosyaAdi);
            Assert.AreEqual("Benchy Kırmızı", dosya.ModelAdi);
            Assert.AreEqual(48.18, dosya.Plakalar[0].ToplamGram, 0.001);
        }

        [TestMethod]
        public void ProjeDosyasiDilimlemeBilgisiYokHatasiVerir()
        {
            string yol = Path.Combine(_klasor, "proje.3mf");
            using (ZipArchive zip = ZipFile.Open(yol, ZipArchiveMode.Create))
            using (var yazici = new StreamWriter(zip.CreateEntry("3D/3dmodel.model").Open()))
                yazici.Write("<model/>");

            var hata = Assert.ThrowsException<BaskiDosyasiHatasi>(() => BaskiDosyasiOkuyucu.Oku(yol));
            StringAssert.Contains(hata.Message, "dilimleme bilgisi yok");
            StringAssert.Contains(hata.Message, "Dışa Aktar", "Türkçe Bambu Studio menü yolu anlatılır");
        }

        [TestMethod]
        public void ZipOlmayanDosyaAnlasilirHataVerir()
        {
            string yol = Path.Combine(_klasor, "bozuk.3mf");
            File.WriteAllText(yol, "bu bir zip değil");

            var hata = Assert.ThrowsException<BaskiDosyasiHatasi>(() => BaskiDosyasiOkuyucu.Oku(yol));
            StringAssert.Contains(hata.Message, "ZIP");
        }

        [DataTestMethod]
        [DataRow(@"C:\Baskılar\vazo.3mf", "vazo")]
        [DataRow("a.b.gcode.3mf", "a.b")]
        [DataRow("/home/x/Kanca.GCODE.3MF", "Kanca")]
        public void ModelAdiDosyaAdindanCikarilir(string yol, string beklenen) =>
            Assert.AreEqual(beklenen, BaskiDosyasiOkuyucu.ModelAdi(yol));
    }
}
