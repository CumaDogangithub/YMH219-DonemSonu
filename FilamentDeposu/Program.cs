using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using FilamentDeposu.Models;
using FilamentDeposu.Services;

namespace FilamentDeposu
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // Windows açılınca "--tepside" ile başlatılır: pencere açılmaz, uygulama sistem tepsisinde çalışır.
            bool tepside = args.Any(a => string.Equals(a, WindowsBaslangici.TepsideArgumani, StringComparison.OrdinalIgnoreCase));

            // Uygulama zaten çalışıyorsa (ör. tepside) ikinci kopya açılmaz, çalışanın penceresi açılır:
            // iki kopya aynı baskıyı iki kez kaydeder, gramlar iki kez düşerdi.
            using var tekKopya = new TekKopya();
            if (!tekKopya.Ilk)
            {
                if (!tepside)
                    tekKopya.IlkKopyayaHaberVer();
                return;
            }

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Açık tema + turuncu vurgu rengi (renkler Tema.cs içinde)
            WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9F);
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
            WindowsFormsSettings.SetAccentColor(Tema.Vurgu);

            // Mesaj kutusu düğmeleri ve arama çubuğu Türkçe olsun (Yes/No → Evet/Hayır)
            TurkceYerellestirme.Uygula();

            var anaPencere = new Form1(tepside);
            tekKopya.HaberGelince(anaPencere.BaskaKopyaAcilmakIstendi);
            Application.Run(anaPencere);
        }
    }
}
