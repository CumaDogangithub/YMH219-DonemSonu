using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using FilamentDeposu.Data;
using FilamentDeposu.Models;

namespace FilamentDeposu.Services
{
    /// <summary>Yazıcıya bağlanmak için gereken bilgiler (erişim kodu düz metin, yalnızca bellekte).</summary>
    public sealed class YaziciAyarlari
    {
        public string IpAdresi { get; set; } = string.Empty;
        public string SeriNo { get; set; } = string.Empty;
        public string ErisimKodu { get; set; } = string.Empty;

        /// <summary>MQTT portu. Bambu yazıcılarında hep 8883; yalnızca testlerde değişir, kaydedilmez.</summary>
        public int Port { get; set; } = YaziciBaglantisi.Port;

        /// <summary>Kayıtlı erişim kodu bu Windows kullanıcısında çözülemedi (ör. veritabanı başka bilgisayardan geldi).</summary>
        public bool ErisimKoduOkunamadi { get; set; }

        /// <summary>Üç bilgi de girilmiş; bağlantı denenebilir.</summary>
        public bool Tamam => IpAdresi.Length > 0 && SeriNo.Length > 0 && ErisimKodu.Length > 0;

        /// <summary>Hiçbir bilgi girilmemiş (yazıcı bağlantısı kullanılmıyor).</summary>
        public bool Bos => IpAdresi.Length == 0 && SeriNo.Length == 0 && ErisimKodu.Length == 0;
    }

    /// <summary>
    /// Erişim kodunu Windows DPAPI ile şifreler: şifreli kodu yalnızca aynı bilgisayardaki aynı Windows
    /// kullanıcısı çözebilir. Veritabanında düz metin tutulmaz.
    /// </summary>
    public static class ErisimKoduSifreleme
    {
        // Şifrelemeye karışan uygulamaya özgü ek değer (başka uygulamaların DPAPI verisiyle karışmasın).
        private static readonly byte[] Ek = Encoding.UTF8.GetBytes("FilamentDeposu/yazici-erisim-kodu");

        public static string Sifrele(string duzMetin)
        {
            if (duzMetin.Length == 0)
                return string.Empty;
            byte[] sifreli = ProtectedData.Protect(Encoding.UTF8.GetBytes(duzMetin), Ek, DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(sifreli);
        }

        /// <summary>Çözer; veri bozuksa ya da başka bir kullanıcıya aitse CryptographicException / FormatException fırlatır.</summary>
        public static string Coz(string sifreli)
        {
            if (sifreli.Length == 0)
                return string.Empty;
            byte[] duz = ProtectedData.Unprotect(Convert.FromBase64String(sifreli), Ek, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(duz);
        }
    }

    /// <summary>Yazıcı bağlantı ayarlarını (PrinterConfigs tablosunun ilk satırı) okur ve kaydeder.</summary>
    public partial class YaziciAyarService
    {
        public const int EnFazlaUzunluk = 32;

        [GeneratedRegex(@"^\d{1,3}(\.\d{1,3}){3}$")]
        private static partial Regex Ipv4Deseni();

        [GeneratedRegex("^[A-Za-z0-9]+$")]
        private static partial Regex HarfRakamDeseni();

        public YaziciAyarlari Getir()
        {
            using var db = new AppDbContext();
            PrinterConfig? kayit = db.PrinterConfigs.OrderBy(p => p.Id).FirstOrDefault();
            if (kayit == null)
                return new YaziciAyarlari();

            var ayarlar = new YaziciAyarlari { IpAdresi = kayit.IpAddress, SeriNo = kayit.SerialNumber };
            try
            {
                ayarlar.ErisimKodu = ErisimKoduSifreleme.Coz(kayit.AccessCode);
            }
            catch (Exception ex) when (ex is CryptographicException or FormatException)
            {
                ayarlar.ErisimKoduOkunamadi = true;
            }
            return ayarlar;
        }

        /// <summary>
        /// Ayarları kaydeder (erişim kodu şifrelenir). Üç alan da boşsa yazıcı bağlantısı kaldırılır.
        /// Geçersiz değerde ArgumentException fırlatır.
        /// </summary>
        public void Kaydet(YaziciAyarlari ayarlar)
        {
            YaziciAyarlari temiz = Duzenle(ayarlar);
            string? hata = DogrulamaHatasi(temiz);
            if (hata != null)
                throw new ArgumentException(hata);

            using var db = new AppDbContext();
            PrinterConfig? kayit = db.PrinterConfigs.OrderBy(p => p.Id).FirstOrDefault();
            if (temiz.Bos)
            {
                if (kayit != null)
                {
                    db.PrinterConfigs.Remove(kayit);
                    db.SaveChanges();
                }
                return;
            }

            if (kayit == null)
            {
                kayit = new PrinterConfig();
                db.PrinterConfigs.Add(kayit);
            }
            kayit.IpAddress = temiz.IpAdresi;
            kayit.SerialNumber = temiz.SeriNo;
            kayit.AccessCode = ErisimKoduSifreleme.Sifrele(temiz.ErisimKodu);
            db.SaveChanges();
        }

        /// <summary>Boşlukları atar, seri numarasını büyük harfe çevirir.</summary>
        public static YaziciAyarlari Duzenle(YaziciAyarlari ayarlar) => new()
        {
            IpAdresi = (ayarlar.IpAdresi ?? string.Empty).Trim(),
            SeriNo = (ayarlar.SeriNo ?? string.Empty).Trim().ToUpperInvariant(),
            ErisimKodu = (ayarlar.ErisimKodu ?? string.Empty).Trim(),
            Port = ayarlar.Port
        };

        /// <summary>Ayarlar geçerliyse null, değilse kullanıcıya gösterilecek hata metni.</summary>
        public static string? DogrulamaHatasi(YaziciAyarlari ayarlar)
        {
            YaziciAyarlari a = Duzenle(ayarlar);
            if (a.Bos)
                return null;
            if (!a.Tamam)
                return "Yazıcı bağlantısı için IP adresi, seri numarası ve erişim kodunun üçü de girilmeli.";
            if (!IpGecerliMi(a.IpAdresi))
                return "IP adresi geçersiz. Yazıcı ekranındaki ağ ayarlarında yazan adresi gir (ör. 192.168.1.50).";
            if (a.SeriNo.Length < 8 || a.SeriNo.Length > EnFazlaUzunluk || !HarfRakamDeseni().IsMatch(a.SeriNo))
                return "Seri numarası geçersiz. Yalnızca harf ve rakamdan oluşur (ör. 0938AD5A1234567).";
            if (a.ErisimKodu.Length < 4 || a.ErisimKodu.Length > EnFazlaUzunluk || !HarfRakamDeseni().IsMatch(a.ErisimKodu))
                return "Erişim kodu geçersiz. Yazıcı ekranındaki ağ ayarlarında yazan 8 haneli kodu gir.";
            return null;
        }

        private static bool IpGecerliMi(string ip) =>
            Ipv4Deseni().IsMatch(ip)
            && IPAddress.TryParse(ip, out IPAddress? adres)
            && adres.AddressFamily == AddressFamily.InterNetwork
            && ip.Split('.').All(parca => int.Parse(parca, CultureInfo.InvariantCulture) <= 255);
    }
}
