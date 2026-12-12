using FilamentDeposu.Data;
using FilamentDeposu.Models;
using FilamentDeposu.Services;

namespace FilamentDeposu.Tests
{
    /// <summary>VeritabaniniHazirla: yeni veritabanı oluşturma ve eski sürümleri veri kaybetmeden yükseltme.</summary>
    [TestClass]
    public class VeritabaniYukseltmeTestleri : VeritabaniTesti
    {
        [TestMethod]
        public void YeniVeritabaniTumTablolarlaOlusturulur()
        {
            Makaralar.VeritabaniniHazirla();
            Makaralar.VeritabaniniHazirla();   // ikinci kez çağırmak zararsız olmalı

            using var db = new AppDbContext();
            Assert.AreEqual(0, db.Spools.Count());
            Assert.AreEqual(0, db.PrintJobs.Count());
            Assert.AreEqual(0, db.PrintJobFilaments.Count());
            Assert.AreEqual(0, db.CatalogEntries.Count());
            Assert.AreEqual(0, db.AppSettings.Count());
        }

        [TestMethod]
        public void IlkSurumdekiMakaralarKorunurVeYeniSutunlarEklenir()
        {
            SqlCalistir(EskiSema.IlkSurumMakaralar + EskiSema.EskiBaskilarVeYazicilar + """
                INSERT INTO Spools (Brand, Material, Color, InitialWeight, RemainingWeight, IsActive, CreatedAt)
                VALUES ('Bambu Lab', 'PLA Basic', 'Siyah', 1000, 640, 1, '2026-11-01 10:00:00'),
                       ('eSUN', 'PETG', 'Fuşya', 1000, 900, 1, '2026-11-02 10:00:00');
                """);

            Makaralar.VeritabaniniHazirla();
            List<Spool> makaralar = Makaralar.AktifMakaralariGetir();

            Assert.AreEqual(2, makaralar.Count, "eski makaralar silinmemeli");
            Assert.AreEqual("#000000", makaralar.Single(m => m.Color == "Siyah").ColorHex, "bilinen renk adı koda çevrilir");
            Assert.AreEqual("#FFFFFF", makaralar.Single(m => m.Color == "Fuşya").ColorHex, "bilinmeyen renk adı → varsayılan beyaz");
            Assert.IsTrue(makaralar.All(m => m.Diameter == 1.75 && m.Note == "" && !m.IsLoaded && m.Slot == ""));
        }

        [TestMethod]
        public void YazicidakiEskiMakaraHariciKonumunaGecer()
        {
            SqlCalistir(EskiSema.KonumsuzMakaralar + EskiSema.EskiBaskilarVeYazicilar + """
                INSERT INTO Spools (Brand, Material, Color, ColorHex, IsLoaded, InitialWeight, RemainingWeight, IsActive, CreatedAt)
                VALUES ('Sunlu', 'PETG', 'Açık Mavi', '#46A8F9', 1, 1000, 806, 1, '2026-11-01 10:00:00'),
                       ('Sunlu', 'PETG', 'Kırmızı', '#F72323', 0, 1000, 1000, 1, '2026-11-02 10:00:00'),
                       ('eSUN', 'PLA+', 'Lacivert', '#0A2989', 0, 1000, 700, 0, '2026-11-03 10:00:00');
                """);

            Makaralar.VeritabaniniHazirla();
            Makaralar.VeritabaniniHazirla();   // ikinci açılışta bir şey değişmemeli

            List<Spool> aktifler = Makaralar.AktifMakaralariGetir();
            Assert.AreEqual(2, aktifler.Count);
            Assert.AreEqual(YaziciKonumu.Harici, aktifler.Single(m => m.Color == "Açık Mavi").Slot, "yazıcıdaki makara → Harici");
            Assert.AreEqual(YaziciKonumu.Raf, aktifler.Single(m => m.Color == "Kırmızı").Slot);

            using var db = new AppDbContext();
            Assert.AreEqual(3, db.Spools.Count(), "silinmiş (pasif) makara da korunur");
        }

        [TestMethod]
        public void DusulemeyenGramSutunuEklenir()
        {
            // Önceki sürümün veritabanı: filament satırları var, "ShortGrams" sütunu yok.
            Makaralar.VeritabaniniHazirla();
            Spool makara = Makaralar.Ekle(Sablon("eSUN", "PLA+", "#FFFFFF", 1000, 500))[0];
            var baskilar = new BaskiService();
            int baski = baskilar.BaskiKaydet(new YeniBaski
            {
                ModelAdi = "Kanca",
                Durum = PrintJob.Tamamlandi,
                Filamentler = { new BaskiFilamentGirdisi { MakaraId = makara.Id, TahminiGram = 20, KullanilanGram = 20 } }
            }).BaskiId;
            SqlCalistir("ALTER TABLE \"PrintJobFilaments\" DROP COLUMN \"ShortGrams\";");

            Makaralar.VeritabaniniHazirla();

            using (var db = new AppDbContext())
                Assert.AreEqual(0, db.PrintJobFilaments.Single().ShortGrams);
            Assert.IsTrue(baskilar.BaskiSil(baski));
            Assert.AreEqual(500, MakaraGetir(makara.Id).RemainingWeight, 0.001, "eski satırın tüm gramı geri eklenir");
        }

        [TestMethod]
        public void EskiBaskilarFilamentSatirinaCevrilir()
        {
            SqlCalistir(EskiSema.IlkSurumMakaralar + EskiSema.EskiBaskilarVeYazicilar + """
                INSERT INTO Spools (Brand, Material, Color, InitialWeight, RemainingWeight, IsActive, CreatedAt)
                VALUES ('Bambu Lab', 'PLA Basic', 'Siyah', 1000, 640, 1, '2026-11-01 10:00:00');
                INSERT INTO PrintJobs (ModelName, SpoolId, EstimatedGrams, ActualUsedGrams, Status, PrintDate)
                VALUES ('Benchy', 1, 15, 14.2, 'Completed', '2026-11-03 10:00:00'),
                       ('Kanca', 1, 8, 8, 'Completed', '2026-11-04 10:00:00');
                """);

            Makaralar.VeritabaniniHazirla();
            Makaralar.VeritabaniniHazirla();   // satırlar çoğalmamalı

            using (var db = new AppDbContext())
            {
                List<PrintJobFilament> satirlar = db.PrintJobFilaments.OrderBy(f => f.PrintJobId).ToList();
                Assert.AreEqual(2, satirlar.Count);
                Assert.AreEqual(1, satirlar[0].SpoolId);
                Assert.AreEqual(15, satirlar[0].EstimatedGrams, 0.001);
                Assert.AreEqual(14.2, satirlar[0].UsedGrams, 0.001);

                PrintJob ilk = db.PrintJobs.OrderBy(b => b.Id).First();
                Assert.AreEqual("", ilk.FileName);
                Assert.AreEqual("", ilk.FilePath);
                Assert.AreEqual(0, ilk.PlateIndex);
                Assert.AreEqual(0, ilk.EstimatedSeconds);
                Assert.IsNull(ilk.FinishedAt);
                Assert.AreEqual("", ilk.PrinterTaskId, "eski baskılar elle girilmiş sayılır");
            }

            List<BaskiSatiri> gecmis = new BaskiService().TumBaskilariGetir();
            Assert.AreEqual(2, gecmis.Count);
            Assert.AreEqual("Kanca", gecmis[0].Model, "yeni baskı önce");
            Assert.IsTrue(gecmis.All(b => b.Filament == "Bambu Lab PLA Basic" && b.Durum == "Tamamlandı"));
            Assert.AreEqual(2, new BaskiService().MakaraninSonBaskilari(1).Count);
            Assert.AreEqual(AyarService.VarsayilanGuvenlikPayi, new AyarService().GuvenlikPayi(), "ayar tablosu oluşturulur");
        }
    }
}
