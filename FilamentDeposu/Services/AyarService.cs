using System.Globalization;
using FilamentDeposu.Data;
using FilamentDeposu.Models;

namespace FilamentDeposu.Services
{
    /// <summary>Uygulama ayarları (AppSettings tablosu).</summary>
    public class AyarService
    {
        public const string GuvenlikPayiAnahtari = "GuvenlikPayiYuzde";
        public const string TepsiBilgisiAnahtari = "TepsiBilgisiGosterildi";
        public const string OtomatikEklemeAnahtari = "OtomatikMakaraEkle";
        public const double VarsayilanGuvenlikPayi = 10;
        public const double EnFazlaGuvenlikPayi = 50;

        /// <summary>"Yetecek mi?" hesabında makarada gerekenden fazla olması istenen pay (%).</summary>
        public double GuvenlikPayi()
        {
            string? deger = Oku(GuvenlikPayiAnahtari);
            return double.TryParse(deger, NumberStyles.Float, CultureInfo.InvariantCulture, out double yuzde)
                   && yuzde >= 0 && yuzde <= EnFazlaGuvenlikPayi
                ? yuzde
                : VarsayilanGuvenlikPayi;
        }

        public void GuvenlikPayiniKaydet(double yuzde)
        {
            if (!double.IsFinite(yuzde) || yuzde < 0 || yuzde > EnFazlaGuvenlikPayi)
                throw new ArgumentOutOfRangeException(nameof(yuzde), $"Güvenlik payı %0 ile %{EnFazlaGuvenlikPayi:0} arasında olmalı.");
            Yaz(GuvenlikPayiAnahtari, Math.Round(yuzde, 1).ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Pencere ilk kez kapatılınca "uygulama tepside çalışmaya devam ediyor" bilgisi gösterildi mi?
        /// (Bir kez gösterilir.)
        /// </summary>
        public bool TepsiBilgisiGosterildi() => Oku(TepsiBilgisiAnahtari) == "1";

        public void TepsiBilgisiGosterildiOlarakIsaretle() => Yaz(TepsiBilgisiAnahtari, "1");

        /// <summary>
        /// Yazıcıya takılı olup uygulamada karşılığı olmayan filament makaralara kendiliğinden eklensin mi?
        /// (Varsayılan: evet; "AMS'den oku" penceresinden kapatılabilir.)
        /// </summary>
        public bool OtomatikMakaraEkle() => Oku(OtomatikEklemeAnahtari) != "0";

        public void OtomatikMakaraEkleKaydet(bool acik) => Yaz(OtomatikEklemeAnahtari, acik ? "1" : "0");

        /// <summary>Ayarın değeri; hiç kaydedilmemişse null. (Yapay zeka ayarları da bu tabloyu kullanır.)</summary>
        internal static string? Oku(string anahtar)
        {
            using var db = new AppDbContext();
            return db.AppSettings.Find(anahtar)?.Value;
        }

        internal static void Yaz(string anahtar, string deger)
        {
            using var db = new AppDbContext();
            AppSetting? ayar = db.AppSettings.Find(anahtar);
            if (ayar == null)
                db.AppSettings.Add(new AppSetting { Key = anahtar, Value = deger });
            else
                ayar.Value = deger;
            db.SaveChanges();
        }

        internal static void Sil(string anahtar)
        {
            using var db = new AppDbContext();
            AppSetting? ayar = db.AppSettings.Find(anahtar);
            if (ayar == null)
                return;
            db.AppSettings.Remove(ayar);
            db.SaveChanges();
        }
    }
}
