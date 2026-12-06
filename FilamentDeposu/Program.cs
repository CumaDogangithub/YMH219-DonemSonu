using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using FilamentDeposu.Models;

namespace FilamentDeposu
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Açık tema + turuncu vurgu rengi (renkler Tema.cs içinde)
            WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9F);
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
            WindowsFormsSettings.SetAccentColor(Tema.Vurgu);

            // Mesaj kutusu düğmeleri ve arama çubuğu Türkçe olsun (Yes/No → Evet/Hayır)
            TurkceYerellestirme.Uygula();

            Application.Run(new Form1());
        }
    }
}
