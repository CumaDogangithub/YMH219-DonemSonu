using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using FilamentDeposu.Services;

namespace FilamentDeposu
{
    /// <summary>
    /// Uygulamanın renkleri, yazı tipleri ve ortak çizim yardımcıları.
    /// Rengi değiştirmek istersen yalnızca bu dosyayı düzenlemen yeterli.
    /// </summary>
    internal static class Tema
    {
        // ---- Renkler (turuncu vurgu, açık tema) ----
        public static readonly Color Vurgu = Color.FromArgb(249, 115, 22);       // #F97316
        public static readonly Color VurguKoyu = Color.FromArgb(234, 88, 12);    // #EA580C
        public static readonly Color VurguAcik = Color.FromArgb(255, 237, 213);  // #FFEDD5
        public static readonly Color Uyari = Color.FromArgb(220, 38, 38);        // az kalan (kırmızı)
        public static readonly Color UyariAcik = Color.FromArgb(254, 226, 226);
        public static readonly Color KoyuYazi = Color.FromArgb(31, 41, 55);      // #1F2937
        public static readonly Color GriYazi = Color.FromArgb(107, 114, 128);    // #6B7280
        public static readonly Color Kenar = Color.FromArgb(229, 231, 235);      // #E5E7EB
        public static readonly Color AcikZemin = Color.FromArgb(249, 250, 251);  // #F9FAFB
        public static readonly Color CubukZemini = Color.FromArgb(229, 231, 235);
        public static readonly Color SatirSecili = Color.FromArgb(255, 241, 230);   // seçili satır (çok açık turuncu)
        public static readonly Color SatirUstunde = Color.FromArgb(255, 249, 243);  // fare üstündeki satır
        public static readonly Color Basari = Color.FromArgb(22, 163, 74);          // "hazır" yazısı (yeşil)
        public static readonly Color BasariKoyu = Color.FromArgb(21, 128, 61);      // "Yeter" yazısı
        public static readonly Color BasariAcik = Color.FromArgb(220, 252, 231);    // "Yeter" zemini
        public static readonly Color Sinirda = Color.FromArgb(180, 83, 9);          // "Sınırda" yazısı (koyu amber)
        public static readonly Color SinirdaAcik = Color.FromArgb(254, 243, 199);   // "Sınırda" zemini

        // ---- Yazı tipleri ----
        public static readonly Font Normal = new("Segoe UI", 9F);
        public static readonly Font Kucuk = new("Segoe UI", 8F);
        public static readonly Font KalinNormal = new("Segoe UI Semibold", 9.5F);
        public static readonly Font Baslik = new("Segoe UI Semibold", 12F);
        public static readonly Font BuyukSayi = new("Segoe UI Semibold", 18F);
        public static readonly Font Kod = new("Consolas", 8.5F);

        public static readonly StringFormat SolOrta = new(StringFormatFlags.NoWrap)
        {
            Trimming = StringTrimming.EllipsisCharacter,
            LineAlignment = StringAlignment.Center
        };

        public static readonly StringFormat Ortali = new()
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        public static readonly Font BolumBasligi = new("Segoe UI Semibold", 8F);

        // ---- Segoe MDL2 Assets simgeleri (Windows 10/11'de hazır gelir) ----
        public const string SimgeEkle = "\uE710";
        public const string SimgeYenile = "\uE72C";
        public const string SimgeIndir = "\uE896";
        public const string SimgeGecmis = "\uE81C";
        public const string SimgeDuzenle = "\uE70F";
        public const string SimgeSil = "\uE74D";
        public const string SimgeKopyala = "\uE8C8";
        public const string SimgeYazici = "\uE749";
        public const string SimgeUyari = "\uE7BA";
        public const string SimgeKutuphane = "\uE8F1";
        public const string SimgeOnay = "\uE73E";
        public const string SimgeAyarlar = "\uE713";
        public const string SimgeHesap = "\uE8EF";    // "Yetecek mi?" düğmesi (hesap makinesi)
        public const string SimgeDosya = "\uE8E5";    // dosya aç
        public const string SimgeDisAc = "\uE8A7";    // başka programda aç
        public const string SimgeGrafik = "\uE9D2";   // raporlar (alan grafiği)
        public const string SimgeAsistan = "\uE99A";  // yapay zeka (robot)
        public const string SimgeGonder = "\uE724";   // soruyu gönder

        private static readonly Dictionary<string, Bitmap> _simgeOnbellegi = new();

        /// <summary>Simge yazı tipindeki bir karakterden düğmelerde kullanılacak küçük resim üretir.</summary>
        public static Bitmap Simge(string karakter, Color renk, int boyut)
        {
            string anahtar = $"{karakter}|{renk.ToArgb()}|{boyut}";
            if (_simgeOnbellegi.TryGetValue(anahtar, out Bitmap? hazir))
                return hazir;

            var resim = new Bitmap(boyut, boyut);
            using (Graphics g = Graphics.FromImage(resim))
            using (var font = new Font("Segoe MDL2 Assets", boyut * 0.78f, GraphicsUnit.Pixel))
            using (var firca = new SolidBrush(renk))
            {
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                g.DrawString(karakter, font, firca, new RectangleF(0, 0, boyut, boyut), Ortali);
            }
            _simgeOnbellegi[anahtar] = resim;
            return resim;
        }

        /// <summary>Uygulama logosu: turuncu zemin üstünde beyaz filament makarası.</summary>
        public static Bitmap Logo(int boyut)
        {
            var resim = new Bitmap(boyut, boyut);
            using Graphics g = Graphics.FromImage(resim);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            YuvarlakDoldur(g, Vurgu, new Rectangle(0, 0, boyut - 1, boyut - 1), boyut / 4);

            float kalinlik = Math.Max(2f, boyut / 10f);
            using var beyaz = new Pen(Color.White, kalinlik);
            int dis = (int)(boyut * 0.22f);
            g.DrawEllipse(beyaz, Rectangle.Inflate(new Rectangle(0, 0, boyut, boyut), -dis, -dis));
            int ic = (int)(boyut * 0.40f);
            using var dolgu = new SolidBrush(Color.White);
            g.FillEllipse(dolgu, Rectangle.Inflate(new Rectangle(0, 0, boyut, boyut), -ic, -ic));
            return resim;
        }

        /// <summary>Logonun simge (Icon) hâli: sistem tepsisindeki simge için. Kullanan Dispose etmeli.</summary>
        public static Icon LogoSimgesi(int boyut)
        {
            using Bitmap resim = Logo(boyut);
            IntPtr tutamac = resim.GetHicon();
            try
            {
                using Icon gecici = Icon.FromHandle(tutamac);
                return (Icon)gecici.Clone();   // kopya kendi tutamacını taşır
            }
            finally
            {
                DestroyIcon(tutamac);
            }
        }

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool DestroyIcon(IntPtr tutamac);

        /// <summary>Renk kutularının içinde gösterilen küçük yuvarlak köşeli renk karesi.</summary>
        public static Bitmap RenkKaresi(Color renk, int boyut)
        {
            var resim = new Bitmap(boyut, boyut);
            using Graphics g = Graphics.FromImage(resim);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(0, 0, boyut - 1, boyut - 1);
            YuvarlakDoldur(g, renk, r, Math.Max(2, boyut / 5));
            YuvarlakCiz(g, AcikRenkMi(renk) ? Kenar : Color.FromArgb(40, 0, 0, 0), 1f, r, Math.Max(2, boyut / 5));
            return resim;
        }

        // ---- Yardımcılar ----

        public static Color RenkCevir(string? kod)
        {
            if (!SpoolService.RenkKoduGecerliMi(kod))
                return Color.White;
            return ColorTranslator.FromHtml(kod!);
        }

        public static string RenkKodu(Color renk) => $"#{renk.R:X2}{renk.G:X2}{renk.B:X2}";

        /// <summary>Beyaz gibi açık renkler zeminde kaybolmasın diye kenarlık çizmek için.</summary>
        public static bool AcikRenkMi(Color renk) => renk.GetBrightness() > 0.85f;

        /// <summary>Doluluk çubuğu / halka rengi: az kaldıysa kırmızı, değilse turuncu.</summary>
        public static Color DolulukRengi(bool azKaldi) => azKaldi ? Uyari : Vurgu;

        public static GraphicsPath YuvarlakKose(Rectangle r, int yaricap)
        {
            int cap = Math.Max(1, Math.Min(yaricap * 2, Math.Min(r.Width, r.Height)));
            var yol = new GraphicsPath();
            yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
            yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
            yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        public static void YuvarlakDoldur(Graphics g, Color renk, Rectangle r, int yaricap)
        {
            using var yol = YuvarlakKose(r, yaricap);
            using var firca = new SolidBrush(renk);
            g.FillPath(firca, yol);
        }

        public static void YuvarlakCiz(Graphics g, Color renk, float kalinlik, Rectangle r, int yaricap)
        {
            using var yol = YuvarlakKose(r, yaricap);
            using var kalem = new Pen(renk, kalinlik);
            g.DrawPath(kalem, yol);
        }

        /// <summary>Ortası boş doluluk halkası (0–100) ve ortasında yüzde yazısı.</summary>
        public static void HalkaCiz(Graphics g, Rectangle alan, double yuzde, Color renk, float kalinlik, Font yaziFontu)
        {
            yuzde = Math.Clamp(yuzde, 0, 100);
            var halka = Rectangle.Inflate(alan, -(int)Math.Ceiling(kalinlik / 2), -(int)Math.Ceiling(kalinlik / 2));

            using (var zemin = new Pen(CubukZemini, kalinlik))
                g.DrawEllipse(zemin, halka);

            if (yuzde > 0)
            {
                using var dolu = new Pen(renk, kalinlik) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawArc(dolu, halka, -90, (float)(360 * yuzde / 100));
            }

            using var yazi = new SolidBrush(KoyuYazi);
            g.DrawString($"%{yuzde:0}", yaziFontu, yazi, alan, Ortali);
        }
    }
}
