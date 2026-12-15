using Microsoft.Win32;

namespace FilamentDeposu.Services
{
    /// <summary>
    /// "Windows açılınca başlat" ayarı: uygulamayı bu Windows kullanıcısının oturum açılışında çalışan programlarına
    /// (HKCU\Software\Microsoft\Windows\CurrentVersion\Run) "--tepside" argümanıyla ekler ya da oradan çıkarır.
    /// Yönetici izni gerekmez. Ayar yalnızca kayıt defterinde tutulur.
    /// </summary>
    public class WindowsBaslangici
    {
        /// <summary>Bu argümanla açılan uygulama penceresini göstermez, sistem tepsisinde başlar.</summary>
        public const string TepsideArgumani = "--tepside";
        public const string CalistirAnahtari = @"Software\Microsoft\Windows\CurrentVersion\Run";
        public const string DegerAdi = "FilamentDeposu";

        private readonly string _anahtar;
        private readonly string _programYolu;

        /// <param name="anahtar">HKCU altındaki anahtar; testler kendi anahtarını verir.</param>
        /// <param name="programYolu">Başlatılacak program; verilmezse çalışan programın kendisi.</param>
        public WindowsBaslangici(string anahtar = CalistirAnahtari, string? programYolu = null)
        {
            _anahtar = anahtar;
            _programYolu = programYolu ?? Environment.ProcessPath
                           ?? throw new InvalidOperationException("Programın dosya yolu bulunamadı.");
        }

        /// <summary>Windows'un oturum açılınca çalıştıracağı komut: "C:\…\FilamentDeposu.exe" --tepside</summary>
        public string Komut => $"\"{_programYolu}\" {TepsideArgumani}";

        /// <summary>Bu program Windows açılınca başlayacak mı? Kayıt başka bir konumdaki programı gösteriyorsa hayır.</summary>
        public bool AcikMi()
        {
            if (!OperatingSystem.IsWindows())
                return false;
            using RegistryKey? anahtar = Registry.CurrentUser.OpenSubKey(_anahtar);
            return anahtar?.GetValue(DegerAdi) is string komut && AyniProgram(komut);
        }

        public void Ayarla(bool acik)
        {
            if (!OperatingSystem.IsWindows())
                throw new PlatformNotSupportedException("Windows açılınca başlatma yalnızca Windows'ta ayarlanabilir.");
            using RegistryKey anahtar = Registry.CurrentUser.CreateSubKey(_anahtar, writable: true);
            if (acik)
                anahtar.SetValue(DegerAdi, Komut, RegistryValueKind.String);
            else
                anahtar.DeleteValue(DegerAdi, throwOnMissingValue: false);
        }

        /// <summary>Kayıttaki komut bu programı mı çalıştırıyor? (Yol tırnaklı ya da tırnaksız; büyük/küçük harf fark etmez.)</summary>
        public bool AyniProgram(string komut)
        {
            string yol = ProgramYolu(komut);
            return yol.Length > 0 && string.Equals(yol, _programYolu, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Komuttaki program yolu: tırnak içindeki kısım ya da ilk boşluğa kadarı.</summary>
        public static string ProgramYolu(string komut)
        {
            komut = komut.Trim();
            if (komut.StartsWith('"'))
            {
                int son = komut.IndexOf('"', 1);
                return son > 1 ? komut[1..son] : string.Empty;
            }
            int bosluk = komut.IndexOf(' ');
            return bosluk < 0 ? komut : komut[..bosluk];
        }
    }
}
