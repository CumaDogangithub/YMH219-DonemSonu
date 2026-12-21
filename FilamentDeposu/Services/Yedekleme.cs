using System.IO;
using FilamentDeposu.Data;
using Microsoft.Data.Sqlite;

namespace FilamentDeposu.Services
{
    /// <summary>Yedek alınamadığında ya da geri yüklenemediğinde kullanıcıya gösterilecek açıklamayla fırlatılır.</summary>
    public sealed class YedeklemeHatasi : Exception
    {
        public YedeklemeHatasi(string mesaj, Exception? ic = null) : base(mesaj, ic) { }
    }

    /// <summary>Bir yedekte ne olduğu (kullanıcıya gösterilir).</summary>
    public sealed record YedekOzeti(int MakaraSayisi, int BaskiSayisi);

    /// <summary>
    /// Yedekleme: veritabanının (makaralar, baskı geçmişi, ayarlar) kopyasını tek bir dosyaya alır ve o dosyadan
    /// geri yükler. Yazıcıdan indirilen baskı dosyaları (.3mf) yedeğe girmez.
    /// </summary>
    public static class Yedekleme
    {
        /// <summary>Geri yüklemeden önceki verilerin kopyası (veri klasöründe); yanlış yedek seçildiyse buradan dönülür.</summary>
        public const string OncekiVerilerAdi = "geri_yukleme_oncesi.db";

        private const string HazirlananAdi = "geri_yukleniyor.db";

        public static string OncekiVerilerDosyasi => Path.Combine(VeriKlasoru.Yol, OncekiVerilerAdi);

        /// <summary>Önerilen yedek adı: "filament_deposu_yedek_2026-12-19.db".</summary>
        public static string OnerilenAd(DateTime? simdi = null) =>
            $"filament_deposu_yedek_{simdi ?? DateTime.Now:yyyy-MM-dd}.db";

        /// <summary>
        /// Veritabanının o anki hâlini hedef dosyaya yazar; hedef varsa üzerine yazılır.
        /// Kopya SQLite'ın VACUUM INTO komutuyla alınır: uygulama açıkken de tutarlı, tek dosyalık bir kopya çıkar.
        /// </summary>
        public static YedekOzeti YedekAl(string hedefDosya)
        {
            string canli = Path.GetFullPath(AppDbContext.VeritabaniYolu);
            string hedef = Path.GetFullPath(hedefDosya);
            if (VeriKlasoru.AyniDosya(hedef, canli))
                throw new YedeklemeHatasi("Yedek, uygulamanın kullandığı veritabanı dosyasının üzerine yazılamaz. Başka bir ad ya da klasör seç.");
            if (!File.Exists(canli))
                throw new YedeklemeHatasi("Yedeği alınacak veritabanı bulunamadı.");

            string gecici = hedef + ".yaziliyor";
            try
            {
                File.Delete(gecici);   // VACUUM INTO var olan dosyaya yazmaz
                using (SqliteConnection baglanti = Ac(canli, SqliteOpenMode.ReadWrite))
                using (SqliteCommand komut = baglanti.CreateCommand())
                {
                    komut.CommandText = "VACUUM INTO $hedef";
                    komut.Parameters.AddWithValue("$hedef", gecici);
                    komut.ExecuteNonQuery();
                }
                File.Move(gecici, hedef, overwrite: true);
            }
            catch (Exception ex) when (ex is SqliteException or IOException or UnauthorizedAccessException)
            {
                Sil(gecici);
                throw new YedeklemeHatasi("Yedek alınamadı: " + ex.Message, ex);
            }
            return Incele(hedef);
        }

        /// <summary>
        /// Dosyanın bu uygulamanın veritabanı (yedeği) olup olmadığına bakar; içindeki makara ve baskı sayısını verir.
        /// Değilse ya da okunamıyorsa <see cref="YedeklemeHatasi"/> fırlatır. Dosyayı değiştirmez.
        /// </summary>
        public static YedekOzeti Incele(string dosya)
        {
            if (!File.Exists(dosya))
                throw new YedeklemeHatasi("Yedek dosyası bulunamadı.");
            try
            {
                if (!SqliteDosyasiMi(dosya))
                    throw new YedeklemeHatasi("Seçilen dosya bir Filament Deposu yedeği değil.");

                using SqliteConnection baglanti = Ac(dosya, SqliteOpenMode.ReadOnly);
                if (Sayi(baglanti, "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name IN ('Spools', 'PrintJobs')") < 2)
                    throw new YedeklemeHatasi("Seçilen dosya bir Filament Deposu yedeği değil (makara ve baskı tabloları yok).");

                // Silinen makaralar veritabanında durur (IsActive = 0); kullanıcıya ekranda gördüğü sayı söylenir.
                bool silinenlerAyri = Sayi(baglanti, "SELECT COUNT(*) FROM pragma_table_info('Spools') WHERE name = 'IsActive'") > 0;
                int makara = Sayi(baglanti, "SELECT COUNT(*) FROM \"Spools\"" + (silinenlerAyri ? " WHERE \"IsActive\" = 1" : string.Empty));
                int baski = Sayi(baglanti, "SELECT COUNT(*) FROM \"PrintJobs\"");
                return new YedekOzeti(makara, baski);
            }
            catch (Exception ex) when (ex is SqliteException or IOException or UnauthorizedAccessException)
            {
                throw new YedeklemeHatasi("Yedek dosyası okunamadı: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Yedekteki verileri uygulamanın veritabanının yerine koyar. Sırayla: yedek bir kenarda hazırlanır (eski
        /// sürümden kalmışsa eksik sütunları eklenir), şimdiki veriler <see cref="OncekiVerilerDosyasi"/> dosyasına
        /// kopyalanır, hazırlanan yedek veritabanına yazılır. Bir adım başarısız olursa şimdiki veriler olduğu gibi kalır.
        /// </summary>
        /// <returns>Geri yüklenen yedeğin özeti.</returns>
        public static YedekOzeti GeriYukle(string yedekDosya)
        {
            YedekOzeti ozet = Incele(yedekDosya);
            string canli = Path.GetFullPath(AppDbContext.VeritabaniYolu);
            if (VeriKlasoru.AyniDosya(yedekDosya, canli))
                throw new YedeklemeHatasi("Seçilen dosya uygulamanın şu an kullandığı veritabanı; geri yüklenecek bir şey yok.");

            string hazirlanan = Path.Combine(VeriKlasoru.Yol, HazirlananAdi);
            string oncekiYeni = OncekiVerilerDosyasi + ".yeni";
            bool oncekiAlindi = false;
            try
            {
                // 1) Yedeği veri klasöründe hazırla. Uygulamanın veritabanına ancak açılabildiği görülen yedek yazılır.
                SqliteConnection.ClearAllPools();
                File.Delete(hazirlanan);
                Kopyala(yedekDosya, SqliteOpenMode.ReadOnly, hazirlanan);
                using (var db = new AppDbContext(hazirlanan))
                    SpoolService.SemayiHazirla(db);
                SqliteConnection.ClearAllPools();   // havuzda kalan bağlantı hazırlanan dosyayı açık tutmasın

                // 2) Şimdiki verileri sakla (şimdiki veritabanı okunamıyorsa kopyası da alınamaz; geri yükleme sürer).
                if (File.Exists(canli))
                {
                    try
                    {
                        YedekAl(oncekiYeni);
                        oncekiAlindi = true;
                    }
                    catch (YedeklemeHatasi)
                    {
                    }
                }

                // 3) Hazırlanan yedeği uygulamanın veritabanına yaz (SQLite'ın yedekleme API'si: ya hep ya hiç).
                Kopyala(hazirlanan, SqliteOpenMode.ReadWrite, canli);
            }
            catch (Exception ex) when (ex is not YedeklemeHatasi and not OutOfMemoryException)
            {
                Sil(oncekiYeni);
                throw new YedeklemeHatasi("Yedek geri yüklenemedi; şimdiki veriler değişmedi. (" + (ex.InnerException?.Message ?? ex.Message) + ")", ex);
            }
            finally
            {
                SqliteConnection.ClearAllPools();
                Sil(hazirlanan);
            }

            // Buradan sonrası aksasa da veriler geri yüklenmiştir.
            try
            {
                if (oncekiAlindi)
                    File.Move(oncekiYeni, OncekiVerilerDosyasi, overwrite: true);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Önceki verilerin kopyası ".yeni" adıyla klasörde kalır.
            }

            try
            {
                // Baskı dosyaları şimdiki arşiv klasöründeyse kayıtlardaki yollar oraya çevrilir.
                new BaskiService().ArsivYollariniGuncelle();
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                // Yollar eski kalırsa yalnızca "Bambu Studio'da aç" dosyayı bulamaz; veriler geri yüklendi.
            }
            return ozet;
        }

        // ---- Yardımcılar ----

        /// <summary>Havuzsuz bağlantı: kapatılınca dosya hemen bırakılır (taşınabilsin, silinebilsin).</summary>
        internal static SqliteConnection Ac(string dosya, SqliteOpenMode mod)
        {
            var baglanti = new SqliteConnection(new SqliteConnectionStringBuilder
            {
                DataSource = dosya,
                Mode = mod,
                Pooling = false
            }.ToString());
            baglanti.Open();
            return baglanti;
        }

        /// <summary>Kaynak veritabanının tamamını hedefe yazar (SQLite yedekleme API'si).</summary>
        private static void Kopyala(string kaynakDosya, SqliteOpenMode kaynakModu, string hedefDosya)
        {
            using SqliteConnection kaynak = Ac(kaynakDosya, kaynakModu);
            using SqliteConnection hedef = Ac(hedefDosya, SqliteOpenMode.ReadWriteCreate);
            kaynak.BackupDatabase(hedef);
        }

        /// <summary>SQLite dosyaları "SQLite format 3" yazısıyla başlar.</summary>
        private static bool SqliteDosyasiMi(string dosya)
        {
            byte[] imza = "SQLite format 3\0"u8.ToArray();
            byte[] bas = new byte[imza.Length];
            using FileStream akis = File.OpenRead(dosya);
            return akis.Read(bas, 0, bas.Length) == bas.Length && bas.AsSpan().SequenceEqual(imza);
        }

        private static int Sayi(SqliteConnection baglanti, string sql)
        {
            using SqliteCommand komut = baglanti.CreateCommand();
            komut.CommandText = sql;
            return Convert.ToInt32(komut.ExecuteScalar());
        }

        internal static void Sil(string dosya)
        {
            try
            {
                File.Delete(dosya);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Geçici dosya silinemezse klasörde kalır; bir sonraki sefer üzerine yazılır.
            }
        }
    }
}
