using System.IO;
using FilamentDeposu.Data;
using FilamentDeposu.Models;
using FilamentDeposu.Services;
using Microsoft.Data.Sqlite;

// Testler aynı statik veritabanı yolunu (AppDbContext.VeritabaniYolu) kullandığı için sırayla çalışır.
[assembly: DoNotParallelize]

namespace FilamentDeposu.Tests
{
    /// <summary>Testler başlamadan önce bir kez çalışır.</summary>
    [TestClass]
    public static class TestBaslangici
    {
        /// <summary>
        /// Hiçbir test uygulamanın gerçek veritabanına (%LocalAppData%\FilamentDeposu) dokunmasın: varsayılan yol,
        /// var olmayan bir geçici klasöre çevrilir. Veritabanı kullanan testler kendi dosyasını ayrıca verir
        /// (<see cref="VeritabaniTesti"/>); vermeyi unutan test gerçek verileri bozmak yerine hata alır.
        /// </summary>
        [AssemblyInitialize]
        public static void GercekVeritabaniniKoru(TestContext _)
        {
            AppDbContext.VeritabaniYolu = Path.Combine(Path.GetTempPath(), "FilamentDeposuTestleri", "kullanilmaz", AppDbContext.DosyaAdi);
        }
    }

    /// <summary>
    /// Veritabanı kullanan testlerin temeli: her test boş, geçici bir veritabanı dosyasıyla başlar
    /// ve test bitince bu dosya silinir. Uygulamanın gerçek veritabanına dokunulmaz.
    /// </summary>
    public abstract class VeritabaniTesti
    {
        private string _klasor = string.Empty;

        /// <summary>Testin geçici klasörü (test bitince silinir).</summary>
        protected string Klasor => _klasor;

        protected string VeritabaniDosyasi { get; private set; } = string.Empty;
        protected SpoolService Makaralar { get; } = new();

        [TestInitialize]
        public void VeritabaniniKur()
        {
            _klasor = Path.Combine(Path.GetTempPath(), "FilamentDeposuTestleri", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_klasor);
            VeritabaniDosyasi = Path.Combine(_klasor, "filament_takip.db");
            AppDbContext.VeritabaniYolu = VeritabaniDosyasi;
        }

        [TestCleanup]
        public void VeritabaniniSil()
        {
            SqliteConnection.ClearAllPools();   // havuzdaki bağlantılar dosyayı kilitlemesin
            try
            {
                Directory.Delete(_klasor, recursive: true);
            }
            catch (IOException)
            {
                // Windows dosyayı geç bırakırsa geçici klasörde kalır; testin sonucunu etkilemez.
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        /// <summary>Veritabanına doğrudan SQL yazar (eski sürümlerin şemasını kurmak için).</summary>
        protected void SqlCalistir(string sql)
        {
            using var baglanti = new SqliteConnection($"Data Source={VeritabaniDosyasi}");
            baglanti.Open();
            using var komut = baglanti.CreateCommand();
            komut.CommandText = sql;
            komut.ExecuteNonQuery();
        }

        protected static Spool Sablon(string marka, string malzeme, string renkKodu, double toplam, double kalan,
                                      string konum = "", string not = "") =>
            new()
            {
                Brand = marka,
                Material = malzeme,
                ColorHex = renkKodu,
                Color = FilamentKatalogu.RenkAdiniBul(renkKodu),
                InitialWeight = toplam,
                RemainingWeight = kalan,
                Note = not,
                Slot = konum
            };

        protected Spool MakaraGetir(int id) => Makaralar.AktifMakaralariGetir().Single(m => m.Id == id);
    }

    /// <summary>Eski sürümlerin veritabanı şemaları (yükseltme testleri için).</summary>
    internal static class EskiSema
    {
        /// <summary>İlk sürüm: renk kodu, çap, not, yazıcıda bilgisi yok.</summary>
        public const string IlkSurumMakaralar = """
            CREATE TABLE "Spools" ("Id" INTEGER NOT NULL CONSTRAINT "PK_Spools" PRIMARY KEY AUTOINCREMENT,
                "Brand" TEXT NOT NULL, "Material" TEXT NOT NULL, "Color" TEXT NOT NULL,
                "InitialWeight" REAL NOT NULL, "RemainingWeight" REAL NOT NULL,
                "IsActive" INTEGER NOT NULL, "CreatedAt" TEXT NOT NULL);
            """;

        /// <summary>Aşama 2 sürümü: renk kodu, çap, not ve "yazıcıda" var; AMS konumu (Slot) yok.</summary>
        public const string KonumsuzMakaralar = """
            CREATE TABLE "Spools" ("Id" INTEGER NOT NULL CONSTRAINT "PK_Spools" PRIMARY KEY AUTOINCREMENT,
                "Brand" TEXT NOT NULL, "Material" TEXT NOT NULL, "Color" TEXT NOT NULL,
                "ColorHex" TEXT NOT NULL DEFAULT '#FFFFFF', "Diameter" REAL NOT NULL DEFAULT 1.75,
                "Note" TEXT NOT NULL DEFAULT '', "IsLoaded" INTEGER NOT NULL DEFAULT 0,
                "InitialWeight" REAL NOT NULL, "RemainingWeight" REAL NOT NULL,
                "IsActive" INTEGER NOT NULL, "CreatedAt" TEXT NOT NULL);
            """;

        /// <summary>Aşama 4 öncesi: baskıda tek makara, dosya/plaka/süre bilgisi yok.</summary>
        public const string EskiBaskilarVeYazicilar = """
            CREATE TABLE "PrinterConfigs" ("Id" INTEGER NOT NULL CONSTRAINT "PK_PrinterConfigs" PRIMARY KEY AUTOINCREMENT,
                "Name" TEXT NOT NULL, "IpAddress" TEXT NOT NULL, "AccessCode" TEXT NOT NULL, "SerialNumber" TEXT NOT NULL);
            CREATE TABLE "PrintJobs" ("Id" INTEGER NOT NULL CONSTRAINT "PK_PrintJobs" PRIMARY KEY AUTOINCREMENT,
                "ModelName" TEXT NOT NULL, "SpoolId" INTEGER NOT NULL, "EstimatedGrams" REAL NOT NULL,
                "ActualUsedGrams" REAL NOT NULL, "Status" TEXT NOT NULL, "PrintDate" TEXT NOT NULL,
                CONSTRAINT "FK_PrintJobs_Spools_SpoolId" FOREIGN KEY ("SpoolId") REFERENCES "Spools" ("Id") ON DELETE CASCADE);
            """;
    }
}
