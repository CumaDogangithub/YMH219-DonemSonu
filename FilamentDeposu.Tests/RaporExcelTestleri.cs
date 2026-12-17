using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Xml.Linq;
using FilamentDeposu.Models;
using FilamentDeposu.Services;

namespace FilamentDeposu.Tests
{
    /// <summary>RaporExcel: raporun Excel dosyası. Dosya kaydedilip içindeki sayfalar ve hücreler geri okunur.</summary>
    [TestClass]
    public class RaporExcelTestleri
    {
        private static readonly DateTime Olusturulma = new(2026, 12, 17, 14, 30, 0);
        private string _klasor = string.Empty;

        [TestInitialize]
        public void KlasorAc()
        {
            _klasor = Path.Combine(Path.GetTempPath(), "FilamentDeposuTestleri", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_klasor);
        }

        [TestCleanup]
        public void KlasoruSil()
        {
            try
            {
                Directory.Delete(_klasor, recursive: true);
            }
            catch (IOException)
            {
            }
        }

        private static BaskiRaporu OrnekRapor() => new()
        {
            Donem = RaporDonemi.Son12Ay,
            Baslangic = new DateTime(2026, 11, 1),
            BaskiSayisi = 5,
            TamamlananSayisi = 3,
            IptalSayisi = 2,
            ToplamGram = 144.5,
            BosaGidenGram = 52.5,
            BasarisizOrani = 0,
            IptalOrani = 40,
            Aylik = [new(new DateTime(2026, 11, 1), 0, 0), new(new DateTime(2026, 12, 1), 144.5, 5)],
            Malzemeler = [new("PLA Silk+", 92), new("PLA", 52.5)],
            Renkler = [new("Altın", 92, "#D4AF37"), new("Siyah", 52.5, "#000000")],
            Sonuclar = [new(PrintJob.Tamamlandi, "Tamamlandı", 3, 92), new(PrintJob.IptalEdildi, "İptal", 2, 52.5)]
        };

        private List<Sayfa> KaydetVeOku(BaskiRaporu rapor)
        {
            string dosya = Path.Combine(_klasor, "rapor.xlsx");
            RaporExcel.Kaydet(rapor, dosya, Olusturulma);
            return Oku(dosya);
        }

        [TestMethod]
        public void SayfalarSirayla()
        {
            List<Sayfa> sayfalar = KaydetVeOku(OrnekRapor());

            // DevExpress'in deneme sürümü dosyanın sonuna kendi uyarı sayfasını ("Evaluation Warning") ekler;
            // raporun sayfaları baştadır.
            CollectionAssert.AreEqual(new[] { "Özet", "Aylık", "Malzemeler", "Renkler", "Sonuçlar" },
                sayfalar.Take(5).Select(s => s.Ad).ToArray());
        }

        [TestMethod]
        public void OzetSayfasindaSayilarVeOranlar()
        {
            Sayfa ozet = KaydetVeOku(OrnekRapor())[0];

            Assert.AreEqual("Son 12 ay (Kas 2026 – Ara 2026)", ozet.Hucreler["B2"]);
            Assert.AreEqual(Olusturulma.ToOADate(), Sayi(ozet.Hucreler["B3"]), 0.0001, "oluşturulma tarihi Excel tarihi olarak");
            Assert.AreEqual(5, Sayi(ozet.Yanindaki("Toplam baskı")));
            Assert.AreEqual(2, Sayi(ozet.Yanindaki("İptal edilen")));
            Assert.AreEqual(144.5, Sayi(ozet.Yanindaki("Harcanan filament (g)")), 0.001);
            Assert.AreEqual(52.5, Sayi(ozet.Yanindaki("Boşa giden filament (g)")), 0.001);
            Assert.AreEqual(0, Sayi(ozet.Yanindaki("Başarısız baskı oranı")), 0.0001);
            Assert.AreEqual(0.4, Sayi(ozet.Yanindaki("İptal oranı")), 0.0001, "%40, Excel'de yüzde biçimiyle");
        }

        [TestMethod]
        public void AylikSayfasindaHerAyBirSatirVeToplam()
        {
            Sayfa aylik = KaydetVeOku(OrnekRapor())[1];

            Assert.AreEqual("Ay", aylik.Hucreler["A1"]);
            Assert.AreEqual(new DateTime(2026, 11, 1).ToOADate(), Sayi(aylik.Hucreler["A2"]), 0.0001, "ay, Excel tarihi olarak");
            Assert.AreEqual(0, Sayi(aylik.Hucreler["C2"]));
            Assert.AreEqual(5, Sayi(aylik.Hucreler["B3"]));
            Assert.AreEqual(144.5, Sayi(aylik.Hucreler["C3"]), 0.001);
            Assert.AreEqual("Toplam", aylik.Hucreler["A4"]);
            Assert.AreEqual(5, Sayi(aylik.Hucreler["B4"]));
            Assert.AreEqual(144.5, Sayi(aylik.Hucreler["C4"]), 0.001);
        }

        [TestMethod]
        public void DagilimlardaGramVeOran()
        {
            List<Sayfa> sayfalar = KaydetVeOku(OrnekRapor());
            Sayfa malzemeler = sayfalar[2], renkler = sayfalar[3], sonuclar = sayfalar[4];

            Assert.AreEqual("PLA Silk+", malzemeler.Hucreler["A2"]);
            Assert.AreEqual(92, Sayi(malzemeler.Hucreler["B2"]), 0.001);
            Assert.AreEqual(92 / 144.5, Sayi(malzemeler.Hucreler["C2"]), 0.0001);
            Assert.AreEqual("Toplam", malzemeler.Hucreler["A4"]);
            Assert.AreEqual(144.5, Sayi(malzemeler.Hucreler["B4"]), 0.001);
            Assert.AreEqual(1, Sayi(malzemeler.Hucreler["C4"]), 0.0001);

            Assert.AreEqual("Altın", renkler.Hucreler["A2"]);
            Assert.AreEqual("#D4AF37", renkler.Hucreler["B2"]);
            Assert.AreEqual(52.5, Sayi(renkler.Hucreler["C3"]), 0.001);

            Assert.AreEqual("Tamamlandı", sonuclar.Hucreler["A2"]);
            Assert.AreEqual(2, Sayi(sonuclar.Hucreler["B3"]));
            Assert.AreEqual(0.4, Sayi(sonuclar.Hucreler["D3"]), 0.0001, "baskıların %40'ı iptal");
            Assert.AreEqual(5, Sayi(sonuclar.Hucreler["B4"]));
        }

        [TestMethod]
        public void BaskiYokkenBosDonemYazilir()
        {
            var rapor = new BaskiRaporu
            {
                Donem = RaporDonemi.TumZamanlar,
                Aylik = [new(new DateTime(2026, 12, 1), 0, 0)]
            };

            List<Sayfa> sayfalar = KaydetVeOku(rapor);

            Assert.AreEqual("Tüm zamanlar (Ara 2026)", sayfalar[0].Hucreler["B2"]);
            Assert.AreEqual("—", sayfalar[0].Yanindaki("Başarısız baskı oranı"), "oran hesaplanamıyor");
            Assert.AreEqual(RaporExcel.BosDonem, sayfalar[2].Hucreler["A2"]);
            Assert.AreEqual(RaporExcel.BosDonem, sayfalar[3].Hucreler["A2"]);
            Assert.AreEqual(RaporExcel.BosDonem, sayfalar[4].Hucreler["A2"]);
        }

        [TestMethod]
        public void VarOlanDosyaninUzerineYazilir()
        {
            string dosya = Path.Combine(_klasor, "rapor.xlsx");
            File.WriteAllText(dosya, "eski içerik");

            RaporExcel.Kaydet(OrnekRapor(), dosya, Olusturulma);

            Sayfa ozet = Oku(dosya)[0];
            Assert.AreEqual("Özet", ozet.Ad);
            Assert.AreEqual(5, Sayi(ozet.Yanindaki("Toplam baskı")));
        }

        private static double Sayi(string metin) => double.Parse(metin, CultureInfo.InvariantCulture);

        // ---- Excel dosyasını okuma (xlsx bir zip: sayfalar ve paylaşılan metinler XML) ----

        private sealed record Sayfa(string Ad, Dictionary<string, string> Hucreler)
        {
            /// <summary>A sütununda <paramref name="etiket"/> yazan satırın B hücresi.</summary>
            public string Yanindaki(string etiket)
            {
                string adres = Hucreler.Single(h => h.Value == etiket && h.Key.StartsWith('A')).Key;
                return Hucreler["B" + adres[1..]];
            }
        }

        private static List<Sayfa> Oku(string dosya)
        {
            XNamespace ana = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
            XNamespace iliski = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
            XNamespace paket = "http://schemas.openxmlformats.org/package/2006/relationships";

            using ZipArchive zip = ZipFile.OpenRead(dosya);
            XDocument Xml(string yol)
            {
                using Stream akis = zip.GetEntry(yol)!.Open();
                return XDocument.Load(akis);
            }

            List<string> metinler = zip.GetEntry("xl/sharedStrings.xml") == null
                ? new List<string>()
                : Xml("xl/sharedStrings.xml").Root!.Elements(ana + "si")
                    .Select(si => string.Concat(si.Descendants(ana + "t").Select(t => t.Value)))
                    .ToList();

            Dictionary<string, string> hedefler = Xml("xl/_rels/workbook.xml.rels").Root!
                .Elements(paket + "Relationship")
                .ToDictionary(r => (string)r.Attribute("Id")!, r => (string)r.Attribute("Target")!);

            var sayfalar = new List<Sayfa>();
            foreach (XElement sayfa in Xml("xl/workbook.xml").Root!.Element(ana + "sheets")!.Elements(ana + "sheet"))
            {
                string hedef = hedefler[(string)sayfa.Attribute(iliski + "id")!];
                hedef = hedef.StartsWith('/') ? hedef[1..] : "xl/" + hedef;

                var hucreler = new Dictionary<string, string>();
                foreach (XElement c in Xml(hedef).Descendants(ana + "c"))
                {
                    string deger = (string?)c.Attribute("t") switch
                    {
                        "s" => metinler[int.Parse(c.Element(ana + "v")!.Value)],
                        "inlineStr" => string.Concat(c.Descendants(ana + "t").Select(t => t.Value)),
                        _ => c.Element(ana + "v")?.Value ?? string.Empty
                    };
                    hucreler[(string)c.Attribute("r")!] = deger;
                }
                sayfalar.Add(new Sayfa((string)sayfa.Attribute("name")!, hucreler));
            }
            return sayfalar;
        }
    }
}
