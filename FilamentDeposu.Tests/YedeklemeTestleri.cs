using System.IO;
using FilamentDeposu.Data;
using FilamentDeposu.Models;
using FilamentDeposu.Services;
using Microsoft.Data.Sqlite;

namespace FilamentDeposu.Tests
{
    /// <summary>Yedekleme: veritabanının yedeğini alma, yedeği inceleme ve yedekten geri yükleme.</summary>
    [TestClass]
    public class YedeklemeTestleri : VeritabaniTesti
    {
        private readonly BaskiService _baskilar = new();
        private readonly AyarService _ayarlar = new();
        private Spool _kirmizi = null!;   // 640 g
        private Spool _beyaz = null!;     // 500 g
        private string _yedek = string.Empty;

        [TestInitialize]
        public void Hazirla()
        {
            Makaralar.VeritabaniniHazirla();
            _kirmizi = Makaralar.Ekle(Sablon("Bambu Lab", "PLA Basic", "#F72323", 1000, 640))[0];
            _beyaz = Makaralar.Ekle(Sablon("eSUN", "PLA+", "#FFFFFF", 1000, 500))[0];
            _baskilar.BaskiKaydet(Baski("Benchy", _kirmizi.Id, 40));   // kırmızı 600 g'a iner
            _ayarlar.GuvenlikPayiniKaydet(15);
            _yedek = Path.Combine(Klasor, "yedekler", "yedek.db");
            Directory.CreateDirectory(Path.GetDirectoryName(_yedek)!);
        }

        private static YeniBaski Baski(string model, int makaraId, double gram) => new()
        {
            ModelAdi = model,
            Durum = PrintJob.Tamamlandi,
            Filamentler = { new BaskiFilamentGirdisi { MakaraId = makaraId, Tur = "PLA", TahminiGram = gram, KullanilanGram = gram } }
        };

        // ===============================================================
        // Yedek alma
        // ===============================================================

        [TestMethod]
        public void YedekAlincaDosyaOlusurVeIcindekilerSayilir()
        {
            Makaralar.PasifeAl(_beyaz.Id);   // silinen makara veritabanında durur ama sayılmaz

            YedekOzeti ozet = Yedekleme.YedekAl(_yedek);

            Assert.IsTrue(File.Exists(_yedek));
            Assert.AreEqual(new YedekOzeti(MakaraSayisi: 1, BaskiSayisi: 1), ozet);
            Assert.AreEqual(ozet, Yedekleme.Incele(_yedek));
            CollectionAssert.AreEqual(new[] { "yedek.db" }, Directory.GetFiles(Path.GetDirectoryName(_yedek)!).Select(Path.GetFileName).ToArray(),
                "yedek tek dosyadır; yanında geçici dosya kalmaz");
            Assert.AreEqual(600, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001, "yedek almak verileri değiştirmez");
        }

        [TestMethod]
        public void YedekVarOlanDosyaninUzerineYazilir()
        {
            File.WriteAllText(_yedek, "eski içerik");

            Yedekleme.YedekAl(_yedek);

            Assert.AreEqual(2, Yedekleme.Incele(_yedek).MakaraSayisi);
        }

        [TestMethod]
        public void YedekVeritabanininKendiUzerineAlinamaz()
        {
            Assert.ThrowsException<YedeklemeHatasi>(() => Yedekleme.YedekAl(VeritabaniDosyasi));
            Assert.AreEqual(2, Makaralar.AktifMakaralariGetir().Count, "veritabanı bozulmamalı");
        }

        [TestMethod]
        public void OlmayanKlasoreYedekAlinamaz()
        {
            YedeklemeHatasi hata = Assert.ThrowsException<YedeklemeHatasi>(
                () => Yedekleme.YedekAl(Path.Combine(Klasor, "yok", "yedek.db")));
            StringAssert.StartsWith(hata.Message, "Yedek alınamadı");
        }

        [TestMethod]
        public void OnerilenAdTarihIcerir()
        {
            Assert.AreEqual("filament_deposu_yedek_2026-12-19.db", Yedekleme.OnerilenAd(new DateTime(2026, 12, 19, 0, 39, 0)));
        }

        // ===============================================================
        // Geri yükleme
        // ===============================================================

        [TestMethod]
        public void GeriYukleyinceVerilerYedektekiHaleDoner()
        {
            Yedekleme.YedekAl(_yedek);

            // Yedekten sonra: yeni makara, yeni baskı, silinen makara, değişen ayar
            Makaralar.Ekle(Sablon("Sunlu", "PETG", "#00AE42", 1000, 1000));
            _baskilar.BaskiKaydet(Baski("Kutu", _kirmizi.Id, 100));
            Makaralar.PasifeAl(_beyaz.Id);
            _ayarlar.GuvenlikPayiniKaydet(30);

            YedekOzeti ozet = Yedekleme.GeriYukle(_yedek);

            Assert.AreEqual(new YedekOzeti(2, 1), ozet);
            List<Spool> makaralar = Makaralar.AktifMakaralariGetir();
            CollectionAssert.AreEquivalent(new[] { "Bambu Lab", "eSUN" }, makaralar.Select(m => m.Brand).ToArray());
            Assert.AreEqual(600, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001);
            Assert.AreEqual("Benchy", _baskilar.TumBaskilariGetir().Single().Model);
            Assert.AreEqual(15, _ayarlar.GuvenlikPayi());
        }

        [TestMethod]
        public void GeriYuklemedenOncekiVerilerSaklanir()
        {
            Yedekleme.YedekAl(_yedek);
            Makaralar.Ekle(Sablon("Sunlu", "PETG", "#00AE42", 1000, 1000));   // yedekte olmayan üçüncü makara

            Yedekleme.GeriYukle(_yedek);

            Assert.AreEqual(2, Makaralar.AktifMakaralariGetir().Count);
            Assert.AreEqual(3, Yedekleme.Incele(Yedekleme.OncekiVerilerDosyasi).MakaraSayisi, "geri yüklemeden önceki veriler");

            // Yanlış yedek seçildiyse: önceki veriler geri yüklenir; bu kez yedekten gelenler saklanır
            Yedekleme.GeriYukle(Yedekleme.OncekiVerilerDosyasi);

            Assert.AreEqual(3, Makaralar.AktifMakaralariGetir().Count);
            Assert.AreEqual(2, Yedekleme.Incele(Yedekleme.OncekiVerilerDosyasi).MakaraSayisi);
            SqliteConnection.ClearAllPools();   // açık bağlantının -wal / -shm dosyaları kapansın
            CollectionAssert.AreEquivalent(new[] { AppDbContext.DosyaAdi, Yedekleme.OncekiVerilerAdi },
                Directory.GetFiles(Klasor).Select(Path.GetFileName).ToArray(), "veri klasöründe geçici dosya kalmaz");
        }

        [TestMethod]
        public void GeriYuklenenYedekYedekDosyasiniDegistirmez()
        {
            Yedekleme.YedekAl(_yedek);
            byte[] once = File.ReadAllBytes(_yedek);

            Yedekleme.GeriYukle(_yedek);
            Makaralar.Ekle(Sablon("Sunlu", "PETG", "#00AE42", 1000, 1000));

            CollectionAssert.AreEqual(once, File.ReadAllBytes(_yedek));
            CollectionAssert.AreEqual(new[] { "yedek.db" }, Directory.GetFiles(Path.GetDirectoryName(_yedek)!).Select(Path.GetFileName).ToArray());
        }

        [TestMethod]
        public void EskiSurumYedekGeriYuklenirkenYukseltilir()
        {
            using (var baglanti = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = _yedek, Pooling = false }.ToString()))
            {
                baglanti.Open();
                using SqliteCommand komut = baglanti.CreateCommand();
                komut.CommandText = EskiSema.IlkSurumMakaralar + EskiSema.EskiBaskilarVeYazicilar + """
                    INSERT INTO Spools (Brand, Material, Color, InitialWeight, RemainingWeight, IsActive, CreatedAt)
                    VALUES ('Sunlu', 'PETG', 'Siyah', 1000, 806, 1, '2026-11-01 10:00:00');
                    INSERT INTO PrintJobs (ModelName, SpoolId, EstimatedGrams, ActualUsedGrams, Status, PrintDate)
                    VALUES ('Kanca', 1, 12, 12, 'Completed', '2026-11-02 10:00:00');
                    """;
                komut.ExecuteNonQuery();
            }

            YedekOzeti ozet = Yedekleme.GeriYukle(_yedek);

            Assert.AreEqual(new YedekOzeti(1, 1), ozet);
            Spool makara = Makaralar.AktifMakaralariGetir().Single();
            Assert.AreEqual("Sunlu", makara.Brand);
            Assert.AreEqual("#000000", makara.ColorHex, "eksik sütunlar eklenir, renk adı koda çevrilir");
            Assert.AreEqual("Kanca", _baskilar.TumBaskilariGetir().Single().Model);
            Assert.AreEqual(AyarService.VarsayilanGuvenlikPayi, _ayarlar.GuvenlikPayi(), "yedekte ayar yok");
        }

        [TestMethod]
        public void YedekOlmayanDosyaGeriYuklenmez()
        {
            string metin = Path.Combine(Klasor, "notlar.db");
            File.WriteAllText(metin, "Bu bir veritabanı değil; içinde yalnızca yazı var.");
            string baskaVeritabani = Path.Combine(Klasor, "baska.db");
            using (var baglanti = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = baskaVeritabani, Pooling = false }.ToString()))
            {
                baglanti.Open();
                using SqliteCommand komut = baglanti.CreateCommand();
                komut.CommandText = "CREATE TABLE Notlar (Id INTEGER PRIMARY KEY, Metin TEXT)";
                komut.ExecuteNonQuery();
            }

            Assert.ThrowsException<YedeklemeHatasi>(() => Yedekleme.GeriYukle(metin), "metin dosyası");
            Assert.ThrowsException<YedeklemeHatasi>(() => Yedekleme.GeriYukle(baskaVeritabani), "başka bir programın veritabanı");
            Assert.ThrowsException<YedeklemeHatasi>(() => Yedekleme.GeriYukle(Path.Combine(Klasor, "yok.db")), "olmayan dosya");
            Assert.ThrowsException<YedeklemeHatasi>(() => Yedekleme.GeriYukle(VeritabaniDosyasi), "veritabanının kendisi");

            Assert.AreEqual(2, Makaralar.AktifMakaralariGetir().Count, "veriler değişmemeli");
            Assert.AreEqual(600, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001);
            Assert.IsFalse(File.Exists(Yedekleme.OncekiVerilerDosyasi), "geri yükleme başlamadıysa önceki veriler dosyası da yazılmaz");
        }

        [TestMethod]
        public void GeriYukleninceBaskiDosyalariSimdikiArsivdenBulunur()
        {
            // Yedek başka bir klasördeki ("eski bilgisayar") veritabanından alınmış: kayıt oradaki arşivi gösteriyor
            string eskiArsivDosyasi = Path.Combine(Klasor, "eski", BaskiArsivi.KlasorAdi, "Benchy_1537417623.gcode.3mf");
            string kullanicininDosyasi = Path.Combine(Klasor, "masaüstü", "Kutu.gcode.3mf");
            YeniBaski yazicidan = Baski("Benchy (yazıcıdan)", _kirmizi.Id, 10);
            yazicidan.DosyaYolu = eskiArsivDosyasi;
            YeniBaski elle = Baski("Kutu", _kirmizi.Id, 10);
            elle.DosyaYolu = kullanicininDosyasi;
            _baskilar.BaskiKaydet(yazicidan);
            _baskilar.BaskiKaydet(elle);
            Yedekleme.YedekAl(_yedek);

            // Dosyanın kendisi şimdiki arşiv klasöründe duruyor
            string simdikiDosya = Path.Combine(BaskiArsivi.Klasor, Path.GetFileName(eskiArsivDosyasi));
            Directory.CreateDirectory(BaskiArsivi.Klasor);
            File.WriteAllText(simdikiDosya, "3mf");

            Yedekleme.GeriYukle(_yedek);

            using var db = new AppDbContext();
            Dictionary<string, string> yollar = db.PrintJobs.ToDictionary(b => b.ModelName, b => b.FilePath);
            Assert.AreEqual(simdikiDosya, yollar["Benchy (yazıcıdan)"]);
            Assert.AreEqual(kullanicininDosyasi, yollar["Kutu"], "kullanıcının kendi dosyasının yoluna dokunulmaz");
            Assert.AreEqual(string.Empty, yollar["Benchy"], "dosyası olmayan baskı");
        }
    }
}
