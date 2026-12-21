using System.IO;
using FilamentDeposu.Data;
using FilamentDeposu.Models;
using FilamentDeposu.Services;
using Microsoft.Data.Sqlite;

namespace FilamentDeposu.Tests
{
    /// <summary>
    /// VeriKlasoru: verilerin programın klasöründen veri klasörüne (uygulamada %LocalAppData%\FilamentDeposu)
    /// taşınması. Testte ikisi de geçici klasörün altındadır.
    /// </summary>
    [TestClass]
    public class VeriKlasoruTestleri : VeritabaniTesti
    {
        private readonly BaskiService _baskilar = new();
        private string _programKlasoru = string.Empty;   // verilerin eskiden durduğu yer
        private string _eskiDb = string.Empty;
        private string _yeniDb = string.Empty;           // veri klasöründeki veritabanı (klasör henüz yok)

        [TestInitialize]
        public void Hazirla()
        {
            _programKlasoru = Path.Combine(Klasor, "program");
            Directory.CreateDirectory(_programKlasoru);
            _eskiDb = Path.Combine(_programKlasoru, AppDbContext.DosyaAdi);
            _yeniDb = Path.Combine(Klasor, "veriler", AppDbContext.DosyaAdi);
            AppDbContext.VeritabaniYolu = _yeniDb;
        }

        /// <summary>
        /// Programın klasöründe bir makara, arşivde dosyası olan bir yazıcı baskısı ve kullanıcının kendi
        /// dosyasından kaydettiği bir baskı oluşturur.
        /// </summary>
        private (string EskiArsivDosyasi, string KullanicininDosyasi) EskiVerileriKur()
        {
            AppDbContext.VeritabaniYolu = _eskiDb;
            Makaralar.VeritabaniniHazirla();
            Spool makara = Makaralar.Ekle(Sablon("Bambu Lab", "PLA Basic", "#F72323", 1000, 640))[0];

            string arsivDosyasi = BaskiArsivi.DosyaYolu("Benchy", "1537417623");   // program/baskilar/…
            Directory.CreateDirectory(Path.GetDirectoryName(arsivDosyasi)!);
            File.WriteAllText(arsivDosyasi, "yazıcıdan indirilen dosya");
            _baskilar.BaskiKaydet(Baski("Benchy", arsivDosyasi, makara.Id, gorevNo: "1537417623"));

            string kullanicininDosyasi = Path.Combine(Klasor, "masaüstü", "Kutu.gcode.3mf");
            _baskilar.BaskiKaydet(Baski("Kutu", kullanicininDosyasi, makara.Id));

            SqliteConnection.ClearAllPools();
            AppDbContext.VeritabaniYolu = _yeniDb;
            return (arsivDosyasi, kullanicininDosyasi);
        }

        private static YeniBaski Baski(string model, string dosyaYolu, int makaraId, string gorevNo = "") => new()
        {
            ModelAdi = model,
            DosyaAdi = Path.GetFileName(dosyaYolu),
            DosyaYolu = dosyaYolu,
            PlakaNo = 1,
            Durum = PrintJob.Tamamlandi,
            YaziciGorevNo = gorevNo,
            Filamentler = { new BaskiFilamentGirdisi { MakaraId = makaraId, Tur = "PLA", TahminiGram = 40, KullanilanGram = 40 } }
        };

        private static Dictionary<string, string> BaskiDosyaYollari()
        {
            using var db = new AppDbContext();
            return db.PrintJobs.ToDictionary(b => b.ModelName, b => b.FilePath);
        }

        [TestMethod]
        public void EskiVerilerVeriKlasoruneKopyalanir()
        {
            (string eskiDosya, string kullanicininDosyasi) = EskiVerileriKur();

            VeriKlasoruSonucu sonuc = VeriKlasoru.Hazirla(_programKlasoru);

            Assert.IsTrue(sonuc.Tasindi);
            Assert.IsNull(sonuc.Hata);
            Assert.AreEqual(1, sonuc.BaskiDosyasi);
            Assert.AreEqual(_yeniDb, AppDbContext.VeritabaniYolu);
            Assert.IsTrue(File.Exists(_yeniDb));

            Spool makara = Makaralar.AktifMakaralariGetir().Single();
            Assert.AreEqual("Bambu Lab", makara.Brand);
            Assert.AreEqual(560, makara.RemainingWeight, 0.001, "640 g − iki baskıda 40'ar g");

            string yeniDosya = Path.Combine(Klasor, "veriler", BaskiArsivi.KlasorAdi, Path.GetFileName(eskiDosya));
            Assert.IsTrue(File.Exists(yeniDosya), "baskı dosyası yeni arşive kopyalanır");
            Dictionary<string, string> yollar = BaskiDosyaYollari();
            Assert.AreEqual(yeniDosya, yollar["Benchy"], "kayıt yeni arşivdeki dosyayı gösterir");
            Assert.AreEqual(kullanicininDosyasi, yollar["Kutu"], "kullanıcının kendi dosyasının yoluna dokunulmaz");

            Assert.IsTrue(File.Exists(_eskiDb), "eski veritabanı silinmez");
            Assert.IsTrue(File.Exists(eskiDosya), "eski baskı dosyası silinmez");
        }

        [TestMethod]
        public void IkinciAcilistaYenidenTasinmaz()
        {
            EskiVerileriKur();
            VeriKlasoru.Hazirla(_programKlasoru);
            Makaralar.Ekle(Sablon("eSUN", "PLA+", "#FFFFFF", 1000, 1000));   // taşındıktan sonra eklenen makara

            VeriKlasoruSonucu sonuc = VeriKlasoru.Hazirla(_programKlasoru);

            Assert.IsFalse(sonuc.Tasindi);
            Assert.AreEqual(2, Makaralar.AktifMakaralariGetir().Count, "veri klasöründeki veritabanının üzerine yazılmaz");
        }

        [TestMethod]
        public void EskiVeriYoksaYalnizcaKlasorOlusur()
        {
            VeriKlasoruSonucu sonuc = VeriKlasoru.Hazirla(_programKlasoru);

            Assert.IsFalse(sonuc.Tasindi);
            Assert.IsNull(sonuc.Hata);
            Assert.IsTrue(Directory.Exists(Path.GetDirectoryName(_yeniDb)));
            Assert.IsFalse(File.Exists(_yeniDb), "veritabanını uygulama ilk açılışta oluşturur");
            Assert.AreEqual(_yeniDb, AppDbContext.VeritabaniYolu);
        }

        [TestMethod]
        public void EskiSurumVeritabaniTasinincaYukseltilir()
        {
            AppDbContext.VeritabaniYolu = _eskiDb;
            VeritabaniDosyasindaCalistir(_eskiDb, EskiSema.IlkSurumMakaralar + EskiSema.EskiBaskilarVeYazicilar + """
                INSERT INTO Spools (Brand, Material, Color, InitialWeight, RemainingWeight, IsActive, CreatedAt)
                VALUES ('Bambu Lab', 'PLA Basic', 'Siyah', 1000, 640, 1, '2026-11-01 10:00:00');
                """);
            AppDbContext.VeritabaniYolu = _yeniDb;

            VeriKlasoruSonucu sonuc = VeriKlasoru.Hazirla(_programKlasoru);

            Assert.IsTrue(sonuc.Tasindi);
            Assert.AreEqual("#000000", Makaralar.AktifMakaralariGetir().Single().ColorHex);
        }

        [TestMethod]
        public void EskiVeritabaniKopyalanamazsaEskiKonumlaDevamEdilir()
        {
            File.WriteAllText(_eskiDb, "bu bir veritabanı değil, yeterince uzun bir metin dosyası…");

            VeriKlasoruSonucu sonuc = VeriKlasoru.Hazirla(_programKlasoru);

            Assert.IsFalse(sonuc.Tasindi);
            Assert.IsNotNull(sonuc.Hata);
            Assert.AreEqual(_eskiDb, AppDbContext.VeritabaniYolu, "veriler kaybolmuş gibi görünmesin: eski konum kullanılır");
            Assert.IsFalse(File.Exists(_yeniDb));
            Assert.AreEqual(0, Directory.GetFiles(Path.GetDirectoryName(_yeniDb)!).Length, "yarım kopya bırakılmaz");
        }

        [TestMethod]
        public void VeriKlasoruProgramKlasoruyseBirSeyYapilmaz()
        {
            EskiVerileriKur();
            AppDbContext.VeritabaniYolu = _eskiDb;

            VeriKlasoruSonucu sonuc = VeriKlasoru.Hazirla(_programKlasoru);

            Assert.IsFalse(sonuc.Tasindi);
            Assert.IsNull(sonuc.Hata);
            Assert.AreEqual(_programKlasoru, VeriKlasoru.Yol);
        }

        private static void VeritabaniDosyasindaCalistir(string dosya, string sql)
        {
            using var baglanti = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = dosya, Pooling = false }.ToString());
            baglanti.Open();
            using SqliteCommand komut = baglanti.CreateCommand();
            komut.CommandText = sql;
            komut.ExecuteNonQuery();
        }
    }
}
