using System.IO;
using System.Net;
using System.Net.Http;
using FilamentDeposu.Data;

namespace FilamentDeposu.Services
{
    /// <summary>Baskı dosyası indirilemediğinde kullanıcıya gösterilecek açıklamayla fırlatılır.</summary>
    public sealed class BaskiIndirmeHatasi : Exception
    {
        public BaskiIndirmeHatasi(string mesaj, Exception? ic = null) : base(mesaj, ic) { }
    }

    /// <summary>
    /// Yazıcıdan otomatik kaydedilen baskıların dosyaları (.gcode.3mf): veritabanının yanındaki "baskilar"
    /// klasöründe saklanır. "Bambu Studio'da aç" bu dosyayı açar; baskı silinince dosyası da silinir.
    /// </summary>
    public static class BaskiArsivi
    {
        public const string KlasorAdi = "baskilar";

        /// <summary>İndirilecek dosyanın en büyük boyutu (daha büyüğü yarıda kesilir).</summary>
        public const long EnBuyukBoyut = 1024L * 1024 * 1024;

        private const int AdUzunlugu = 60;

        private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromMinutes(10) };

        /// <summary>Arşiv klasörü: veritabanı dosyasının bulunduğu klasördeki "baskilar".</summary>
        public static string Klasor =>
            Path.Combine(Path.GetDirectoryName(Path.GetFullPath(AppDbContext.VeritabaniYolu)) ?? AppContext.BaseDirectory, KlasorAdi);

        /// <summary>Baskının arşivdeki dosya yolu: "&lt;baskı adı&gt;_&lt;görev no&gt;.gcode.3mf".</summary>
        public static string DosyaYolu(string baskiAdi, string gorevNo)
        {
            string ad = Temizle(baskiAdi);
            string gorev = Temizle(gorevNo);
            if (ad.Length == 0)
                ad = "baski";
            return Path.Combine(Klasor, $"{ad}_{gorev}.gcode.3mf");
        }

        /// <summary>Dosya adında kullanılamayan karakterleri "_" yapar, boşlukları sadeleştirir, uzunluğu sınırlar.</summary>
        private static string Temizle(string? metin)
        {
            char[] yasak = Path.GetInvalidFileNameChars();
            string temiz = new string((metin ?? string.Empty).Select(c => yasak.Contains(c) || char.IsControl(c) ? '_' : c).ToArray());
            temiz = string.Join(' ', temiz.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Trim('.', ' ');
            return temiz.Length > AdUzunlugu ? temiz[..AdUzunlugu].TrimEnd('.', ' ') : temiz;
        }

        /// <summary>Yol arşiv klasörünün içinde mi (yalnızca uygulamanın indirdiği dosyalar silinebilsin diye).</summary>
        public static bool ArsivdeMi(string? yol)
        {
            if (string.IsNullOrWhiteSpace(yol))
                return false;
            try
            {
                string tam = Path.GetFullPath(yol);
                string kok = Path.GetFullPath(Klasor).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
                return tam.StartsWith(kok, StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                return false;
            }
        }

        /// <summary>Arşivdeki dosyayı siler; arşiv dışındaki (kullanıcının seçtiği) dosyalara dokunmaz.</summary>
        public static void Sil(string? yol)
        {
            if (!ArsivdeMi(yol))
                return;
            try
            {
                File.Delete(yol!);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Dosya açıksa ya da silinemiyorsa kayıt yine de silinmiş olsun; dosya klasörde kalır.
            }
        }

        /// <summary>
        /// Bulut bağlantısındaki dosyayı indirir ve hedefe kaydeder (önce geçici dosyaya, bitince yerine taşınır).
        /// İndirilemezse <see cref="BaskiIndirmeHatasi"/> fırlatır.
        /// </summary>
        public static async Task IndirAsync(string adres, string hedef, CancellationToken iptal = default)
        {
            if (!Uri.TryCreate(adres, UriKind.Absolute, out Uri? uri) || uri.Scheme != Uri.UriSchemeHttps)
                throw new BaskiIndirmeHatasi("Yazıcının bildirdiği dosya bağlantısı geçerli bir https adresi değil.");

            string gecici = hedef + ".indiriliyor";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(hedef)!);
                using HttpResponseMessage cevap = await Http.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, iptal).ConfigureAwait(false);
                if (!cevap.IsSuccessStatusCode)
                    throw new BaskiIndirmeHatasi(DurumKoduMesaji(cevap.StatusCode));
                if (cevap.Content.Headers.ContentLength > EnBuyukBoyut)
                    throw new BaskiIndirmeHatasi("Baskı dosyası çok büyük (1 GB'tan fazla).");

                await using (Stream kaynak = await cevap.Content.ReadAsStreamAsync(iptal).ConfigureAwait(false))
                await using (FileStream dosya = File.Create(gecici))
                {
                    byte[] tampon = new byte[81920];
                    long toplam = 0;
                    int okunan;
                    while ((okunan = await kaynak.ReadAsync(tampon, iptal).ConfigureAwait(false)) > 0)
                    {
                        toplam += okunan;
                        if (toplam > EnBuyukBoyut)
                            throw new BaskiIndirmeHatasi("Baskı dosyası çok büyük (1 GB'tan fazla).");
                        await dosya.WriteAsync(tampon.AsMemory(0, okunan), iptal).ConfigureAwait(false);
                    }
                }
                File.Move(gecici, hedef, overwrite: true);
            }
            catch (BaskiIndirmeHatasi)
            {
                GeciciyiSil(gecici);
                throw;
            }
            catch (OperationCanceledException ex) when (!iptal.IsCancellationRequested)
            {
                GeciciyiSil(gecici);
                throw new BaskiIndirmeHatasi("Baskı dosyası indirilirken zaman aşımı oldu.", ex);
            }
            catch (HttpRequestException ex)
            {
                GeciciyiSil(gecici);
                throw new BaskiIndirmeHatasi("Baskı dosyası indirilemedi; internet bağlantısını kontrol et. (" + ex.Message + ")", ex);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                GeciciyiSil(gecici);
                throw new BaskiIndirmeHatasi("Baskı dosyası kaydedilemedi: " + ex.Message, ex);
            }
        }

        /// <summary>Bulut sunucusunun cevabına göre Türkçe açıklama.</summary>
        public static string DurumKoduMesaji(HttpStatusCode kod) => kod switch
        {
            HttpStatusCode.Forbidden => "Dosya bağlantısının süresi dolmuş (bağlantı baskı başladıktan sonra yaklaşık 1 saat geçerli).",
            HttpStatusCode.NotFound => "Baskı dosyası bulutta bulunamadı.",
            _ => $"Baskı dosyası indirilemedi (sunucu cevabı {(int)kod})."
        };

        private static void GeciciyiSil(string yol)
        {
            try
            {
                if (File.Exists(yol))
                    File.Delete(yol);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
            }
        }
    }
}
