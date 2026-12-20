using System.IO;
using FilamentDeposu.Data;
using Microsoft.Data.Sqlite;

namespace FilamentDeposu.Services
{
    /// <summary>Uygulama açılırken veri klasörünün hazırlanmasının sonucu.</summary>
    /// <param name="Tasindi">Eski konumdaki veriler bu açılışta veri klasörüne kopyalandı.</param>
    /// <param name="BaskiDosyasi">Kopyalanan baskı dosyası (.3mf) sayısı.</param>
    /// <param name="Hata">Veri klasörü kullanılamadıysa nedeni; o zaman eski konumla devam edilir.</param>
    public sealed record VeriKlasoruSonucu(bool Tasindi, int BaskiDosyasi, string? Hata);

    /// <summary>
    /// Verilerin (veritabanı, yazıcıdan indirilen baskı dosyaları) durduğu klasör: %LocalAppData%\FilamentDeposu.
    /// Eskiden veriler programın klasöründeydi (Visual Studio'da bin\Debug); o klasör silinince veriler de gidiyordu.
    /// </summary>
    public static class VeriKlasoru
    {
        /// <summary>Verilerin şu an durduğu klasör (veritabanı dosyasının klasörü).</summary>
        public static string Yol =>
            Path.GetDirectoryName(Path.GetFullPath(AppDbContext.VeritabaniYolu)) ?? AppContext.BaseDirectory;

        /// <summary>
        /// Uygulama açılırken bir kez çağrılır: veri klasörünü oluşturur. Veritabanı orada yoksa ve eski konumda
        /// (programın klasörü) varsa, veritabanını ve baskı dosyalarını veri klasörüne kopyalar; eski dosyalara
        /// dokunmaz. Veri klasörü kullanılamıyorsa eski konumla devam edilir (veriler kaybolmuş gibi görünmesin).
        /// </summary>
        /// <param name="eskiKlasor">Verilerin eskiden durduğu klasör (programın klasörü).</param>
        public static VeriKlasoruSonucu Hazirla(string eskiKlasor)
        {
            string yeniDb = Path.GetFullPath(AppDbContext.VeritabaniYolu);
            string eskiDb = Path.GetFullPath(Path.Combine(eskiKlasor, Path.GetFileName(yeniDb)));
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(yeniDb)!);
                if (File.Exists(yeniDb) || !File.Exists(eskiDb) || AyniDosya(eskiDb, yeniDb))
                    return new VeriKlasoruSonucu(false, 0, null);

                VeritabaniniKopyala(eskiDb, yeniDb);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SqliteException)
            {
                AppDbContext.VeritabaniYolu = eskiDb;
                return new VeriKlasoruSonucu(false, 0, ex.Message);
            }

            // Veritabanı yerinde. Bundan sonrası aksarsa uygulama yine yeni konumla açılır;
            // kayıtlar eski klasördeki baskı dosyalarını göstermeye devam eder.
            int dosya = 0;
            try
            {
                dosya = BaskiDosyalariniKopyala(Path.Combine(eskiKlasor, BaskiArsivi.KlasorAdi), BaskiArsivi.Klasor);
                new SpoolService().VeritabaniniHazirla();
                new BaskiService().ArsivYollariniGuncelle();
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
            }
            return new VeriKlasoruSonucu(true, dosya, null);
        }

        internal static bool AyniDosya(string a, string b) =>
            string.Equals(Path.GetFullPath(a), Path.GetFullPath(b), StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Veritabanını SQLite'ın yedekleme API'siyle kopyalar (dosya kopyalamaktan farkı: henüz ana dosyaya
        /// işlenmemiş değişiklikler de gelir). Önce geçici dosyaya yazılır; yarıda kalan kopya veritabanı sayılmaz.
        /// </summary>
        private static void VeritabaniniKopyala(string kaynakDosya, string hedefDosya)
        {
            string gecici = hedefDosya + ".tasiniyor";
            try
            {
                File.Delete(gecici);
                using (SqliteConnection kaynak = Yedekleme.Ac(kaynakDosya, SqliteOpenMode.ReadWrite))
                using (SqliteConnection hedef = Yedekleme.Ac(gecici, SqliteOpenMode.ReadWriteCreate))
                {
                    kaynak.BackupDatabase(hedef);
                }
                File.Move(gecici, hedefDosya);
            }
            catch
            {
                Yedekleme.Sil(gecici);
                throw;
            }
        }

        private static int BaskiDosyalariniKopyala(string eskiArsiv, string yeniArsiv)
        {
            if (!Directory.Exists(eskiArsiv))
                return 0;
            Directory.CreateDirectory(yeniArsiv);
            int kopyalanan = 0;
            foreach (string dosya in Directory.GetFiles(eskiArsiv, "*.3mf"))
            {
                string hedef = Path.Combine(yeniArsiv, Path.GetFileName(dosya));
                if (File.Exists(hedef))
                    continue;
                File.Copy(dosya, hedef);
                kopyalanan++;
            }
            return kopyalanan;
        }
    }
}
