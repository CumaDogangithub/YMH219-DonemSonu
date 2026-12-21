using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace FilamentDeposu.Services
{
    /// <summary>
    /// Yapay zeka ayarları: Gemini API anahtarı ve model adı (AppSettings tablosunda). Anahtar, yazıcının erişim
    /// kodu gibi Windows DPAPI ile şifrelenir; veritabanında düz metin tutulmaz, kaynak koduna ve repoya girmez.
    /// </summary>
    public partial class YapayZekaAyarService
    {
        public const string AnahtarAyari = "YapayZekaApiAnahtari";
        public const string ModelAyari = "YapayZekaModeli";
        public const int EnFazlaAnahtarUzunlugu = 200;
        public const int EnFazlaModelUzunlugu = 60;

        [GeneratedRegex(@"^[A-Za-z0-9._\-]+$")]
        private static partial Regex ModelDeseni();

        /// <summary>Kayıtlı bir API anahtarı var mı (çözülüp çözülemediğine bakılmaz).</summary>
        public bool AnahtarVar => !string.IsNullOrEmpty(AyarService.Oku(AnahtarAyari));

        /// <summary>Kullanılacak model; kaydedilmemişse varsayılan.</summary>
        public string Model()
        {
            string? model = AyarService.Oku(ModelAyari);
            return ModelHatasi(model) == null ? model!.Trim() : GeminiSaglayici.VarsayilanModel;
        }

        public static string? AnahtarHatasi(string? anahtar)
        {
            string deger = (anahtar ?? string.Empty).Trim();
            if (deger.Length == 0)
                return "API anahtarı boş olamaz.";
            if (deger.Length > EnFazlaAnahtarUzunlugu)
                return $"API anahtarı en fazla {EnFazlaAnahtarUzunlugu} karakter olabilir.";
            if (deger.Any(char.IsWhiteSpace))
                return "API anahtarında boşluk olamaz.";
            return null;
        }

        public static string? ModelHatasi(string? model)
        {
            string deger = (model ?? string.Empty).Trim();
            if (deger.Length == 0)
                return "Model adı boş olamaz.";
            if (deger.Length > EnFazlaModelUzunlugu)
                return $"Model adı en fazla {EnFazlaModelUzunlugu} karakter olabilir.";
            if (!ModelDeseni().IsMatch(deger))
                return "Model adında yalnızca harf, rakam, nokta ve tire olabilir (ör. gemini-3.8-flash).";
            return null;
        }

        /// <summary>
        /// Ayarları kaydeder. <paramref name="yeniAnahtar"/> boşsa kayıtlı anahtar değişmez (pencere kayıtlı
        /// anahtarı göstermez; kullanıcı yalnızca değiştirmek isterse yenisini yazar).
        /// </summary>
        public void Kaydet(string? yeniAnahtar, string? model)
        {
            string? hata = ModelHatasi(model);
            if (hata == null && !string.IsNullOrWhiteSpace(yeniAnahtar))
                hata = AnahtarHatasi(yeniAnahtar);
            if (hata != null)
                throw new ArgumentException(hata);

            AyarService.Yaz(ModelAyari, model!.Trim());
            if (!string.IsNullOrWhiteSpace(yeniAnahtar))
                AyarService.Yaz(AnahtarAyari, ErisimKoduSifreleme.Sifrele(yeniAnahtar.Trim()));
        }

        public void AnahtariSil() => AyarService.Sil(AnahtarAyari);

        /// <summary>
        /// Kayıtlı ayarlarla çalışan sağlayıcı. Anahtar yoksa ya da çözülemiyorsa (veritabanı başka bir
        /// bilgisayardan ya da Windows kullanıcısından geldi) <see cref="YapayZekaHatasi"/> fırlatır.
        /// </summary>
        /// <param name="model">Kayıtlı model yerine denenecek model (ayarlar penceresindeki "Bağlantıyı test et").</param>
        public IYapayZekaSaglayici SaglayiciOlustur(string? model = null) =>
            new GeminiSaglayici(AnahtariCoz(), string.IsNullOrWhiteSpace(model) ? Model() : model);

        private static string AnahtariCoz()
        {
            string? sifreli = AyarService.Oku(AnahtarAyari);
            if (string.IsNullOrEmpty(sifreli))
                throw new YapayZekaHatasi(GeminiSaglayici.AnahtarYokMesaji);
            try
            {
                return ErisimKoduSifreleme.Coz(sifreli);
            }
            catch (Exception ex) when (ex is CryptographicException or FormatException)
            {
                throw new YapayZekaHatasi(
                    "Kayıtlı API anahtarı bu bilgisayarda çözülemedi. Ayarlar → Yapay Zeka'dan anahtarı yeniden gir.", ex);
            }
        }
    }
}
