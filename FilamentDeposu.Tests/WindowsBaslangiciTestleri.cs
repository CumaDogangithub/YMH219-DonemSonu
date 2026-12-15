using FilamentDeposu.Services;
using Microsoft.Win32;

namespace FilamentDeposu.Tests
{
    /// <summary>
    /// WindowsBaslangici: "Windows açılınca başlat" ayarı. Testler gerçek başlangıç listesine değil,
    /// HKCU altında geçici bir anahtara yazar ve test bitince onu siler.
    /// </summary>
    [TestClass]
    public class WindowsBaslangiciTestleri
    {
        private const string ProgramYolu = @"C:\Uygulamalar\Filament Deposu\FilamentDeposu.exe";
        private readonly string _anahtar = @"Software\FilamentDeposuTest\" + Guid.NewGuid().ToString("N");

        private WindowsBaslangici Baslangic(string programYolu = ProgramYolu) => new(_anahtar, programYolu);

        private static void YalnizcaWindowsta()
        {
            if (!OperatingSystem.IsWindows())
                Assert.Inconclusive("Kayıt defteri yalnızca Windows'ta var; bu test yalnızca Windows'ta çalışır.");
        }

        private string? KayittakiKomut()
        {
            if (!OperatingSystem.IsWindows())
                return null;
            using RegistryKey? anahtar = Registry.CurrentUser.OpenSubKey(_anahtar);
            return anahtar?.GetValue(WindowsBaslangici.DegerAdi) as string;
        }

        [TestCleanup]
        public void Temizle()
        {
            if (OperatingSystem.IsWindows())
                Registry.CurrentUser.DeleteSubKeyTree(@"Software\FilamentDeposuTest", throwOnMissingSubKey: false);
        }

        [TestMethod]
        public void KomutTirnakliYolVeTepsideArgumaniDir() =>
            Assert.AreEqual($"\"{ProgramYolu}\" --tepside", Baslangic().Komut);

        [DataTestMethod]
        [DataRow("\"C:\\Uygulamalar\\Filament Deposu\\FilamentDeposu.exe\" --tepside", @"C:\Uygulamalar\Filament Deposu\FilamentDeposu.exe")]
        [DataRow("  \"C:\\a b\\x.exe\"", @"C:\a b\x.exe")]
        [DataRow(@"C:\Uygulamalar\x.exe --tepside", @"C:\Uygulamalar\x.exe")]
        [DataRow(@"C:\x.exe", @"C:\x.exe")]
        [DataRow("\"", "")]
        [DataRow("", "")]
        public void KomuttakiProgramYoluOkunur(string komut, string yol) =>
            Assert.AreEqual(yol, WindowsBaslangici.ProgramYolu(komut));

        [TestMethod]
        public void AyniProgramBuyukKucukHarfeBakmaz()
        {
            WindowsBaslangici baslangic = Baslangic();
            Assert.IsTrue(baslangic.AyniProgram("\"c:\\uygulamalar\\filament deposu\\FILAMENTDEPOSU.EXE\" --tepside"));
            Assert.IsFalse(baslangic.AyniProgram("\"D:\\Baska\\FilamentDeposu.exe\" --tepside"));
        }

        [TestMethod]
        public void BaslangictaKapalidir()
        {
            YalnizcaWindowsta();
            Assert.IsFalse(Baslangic().AcikMi());
        }

        [TestMethod]
        public void AcilincaKomutYazilirKapaninceSilinir()
        {
            YalnizcaWindowsta();
            WindowsBaslangici baslangic = Baslangic();

            baslangic.Ayarla(true);
            Assert.IsTrue(baslangic.AcikMi());
            Assert.AreEqual(baslangic.Komut, KayittakiKomut());

            baslangic.Ayarla(false);
            Assert.IsFalse(baslangic.AcikMi());
            Assert.IsNull(KayittakiKomut());

            baslangic.Ayarla(false);   // zaten kapalıyken hata vermez
            Assert.IsFalse(baslangic.AcikMi());
        }

        [TestMethod]
        public void BaskaKonumdakiProgramAcikSayilmaz()
        {
            YalnizcaWindowsta();
            Baslangic(@"D:\Baska\FilamentDeposu.exe").Ayarla(true);

            Assert.IsFalse(Baslangic().AcikMi(), "kayıt başka bir kopyayı başlatıyor");

            Baslangic().Ayarla(true);   // bu kopya işaretlenince kayıt bu kopyayı gösterir
            Assert.AreEqual(Baslangic().Komut, KayittakiKomut());
        }
    }
}
