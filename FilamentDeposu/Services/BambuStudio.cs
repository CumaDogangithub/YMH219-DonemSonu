using System.Diagnostics;
using System.IO;
using Microsoft.Win32;

namespace FilamentDeposu.Services
{
    /// <summary>Bilgisayardaki Bambu Studio'yu bulur ve bir dosyayı onunla açar.</summary>
    public static class BambuStudio
    {
        public const string ExeAdi = "bambu-studio.exe";

        private const string UygulamaYollari = @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\" + ExeAdi;
        private static readonly string[] KaldirmaAnahtarlari =
        {
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
            @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
        };

        /// <summary>
        /// Bambu Studio'nun exe yolu; kurulu değilse null.
        /// Sırayla bakar: Windows'un uygulama yolları kaydı, "Program ekle/kaldır" kayıtları, varsayılan kurulum klasörleri.
        /// </summary>
        public static string? ExeYolu()
        {
            foreach (string? aday in Adaylar())
            {
                // Yalnızca bambu-studio.exe kabul edilir (kayıtlarda kaldırma programının yolu da olabilir).
                if (!string.IsNullOrWhiteSpace(aday)
                    && string.Equals(Path.GetFileName(aday), ExeAdi, StringComparison.OrdinalIgnoreCase)
                    && File.Exists(aday))
                    return aday;
            }
            return null;
        }

        /// <summary>Dosyayı Bambu Studio ile açar (Bambu Studio açıksa dosya ona gönderilir ya da yeni pencere açılır).</summary>
        public static void Ac(string exeYolu, string dosyaYolu)
        {
            var bilgi = new ProcessStartInfo(exeYolu)
            {
                UseShellExecute = false,
                WorkingDirectory = Path.GetDirectoryName(exeYolu) ?? string.Empty
            };
            bilgi.ArgumentList.Add(dosyaYolu);   // boşluklu yollar için tırnakları kendisi ekler
            using Process? surec = Process.Start(bilgi);
        }

        private static IEnumerable<string?> Adaylar()
        {
            yield return KayitDegeri(Registry.LocalMachine, UygulamaYollari, null);
            yield return KayitDegeri(Registry.CurrentUser, UygulamaYollari, null);

            foreach (RegistryKey kok in new[] { Registry.LocalMachine, Registry.CurrentUser })
            {
                foreach (string anahtar in KaldirmaAnahtarlari)
                {
                    foreach (string? yol in KaldirmaKaydindanYollar(kok, anahtar))
                        yield return yol;
                }
            }

            foreach (Environment.SpecialFolder klasor in new[]
                     {
                         Environment.SpecialFolder.ProgramFiles,
                         Environment.SpecialFolder.ProgramFilesX86,
                         Environment.SpecialFolder.LocalApplicationData
                     })
            {
                string kok = Environment.GetFolderPath(klasor);
                if (kok.Length > 0)
                    yield return Path.Combine(kok, "Bambu Studio", ExeAdi);
            }
        }

        /// <summary>"Bambu Studio" adlı kurulum kaydından exe yolunu çıkarır (InstallLocation ya da DisplayIcon).</summary>
        private static List<string?> KaldirmaKaydindanYollar(RegistryKey kok, string anahtarYolu)
        {
            var yollar = new List<string?>();
            try
            {
                using RegistryKey? anahtar = kok.OpenSubKey(anahtarYolu);
                if (anahtar == null)
                    return yollar;

                foreach (string altAd in anahtar.GetSubKeyNames())
                {
                    using RegistryKey? alt = anahtar.OpenSubKey(altAd);
                    if (alt?.GetValue("DisplayName") is not string ad
                        || !ad.Contains("Bambu Studio", StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (alt.GetValue("InstallLocation") is string konum && konum.Trim().Length > 0)
                        yollar.Add(Path.Combine(konum.Trim().Trim('"'), ExeAdi));

                    // DisplayIcon genelde "C:\...\bambu-studio.exe,0" biçimindedir.
                    if (alt.GetValue("DisplayIcon") is string simge && simge.Trim().Length > 0)
                    {
                        string yol = simge.Trim().Trim('"');
                        int virgul = yol.LastIndexOf(',');
                        if (virgul > yol.LastIndexOf('\\'))
                            yol = yol[..virgul].Trim('"');
                        if (yol.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                            yollar.Add(yol);
                    }
                }
            }
            catch (Exception ex) when (ex is System.Security.SecurityException or IOException or UnauthorizedAccessException)
            {
                // Kayıt defteri okunamazsa bir sonraki yönteme geçilir.
            }
            return yollar;
        }

        private static string? KayitDegeri(RegistryKey kok, string anahtarYolu, string? degerAdi)
        {
            try
            {
                using RegistryKey? anahtar = kok.OpenSubKey(anahtarYolu);
                return (anahtar?.GetValue(degerAdi) as string)?.Trim().Trim('"');
            }
            catch (Exception ex) when (ex is System.Security.SecurityException or IOException or UnauthorizedAccessException)
            {
                return null;
            }
        }
    }
}
