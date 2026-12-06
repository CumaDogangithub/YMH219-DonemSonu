using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Globalization;
using FilamentDeposu.Models;
using FilamentDeposu.Services;

namespace FilamentDeposu.Forms
{
    /// <summary>
    /// Bir makarayı kart olarak çizer: üstte renk şeridi, adı, renk kodu ve ortada doluluk halkası.
    /// Ana ekranın sağındaki "Seçili makara" panelinde ve ekleme penceresindeki önizlemede kullanılır.
    /// </summary>
    internal sealed class MakaraOnizleme : Control
    {
        private Spool? _makara;
        private string _bosMetin = "Listeden bir makara seç.";

        public MakaraOnizleme()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Spool? Makara
        {
            get => _makara;
            set { _makara = value; Invalidate(); }
        }

        /// <summary>Makara yokken kartın ortasında yazan metin.</summary>
        [DefaultValue("Listeden bir makara seç.")]
        public string BosMetin
        {
            get => _bosMetin;
            set { _bosMetin = value ?? string.Empty; Invalidate(); }
        }

        /// <summary>false ise kartın beyaz zemini ve kenarlığı çizilmez (zaten bir kartın içindeyken).</summary>
        [DefaultValue(true)]
        public bool Cerceve { get; set; } = true;

        private int S(int piksel) => (int)Math.Round(piksel * DeviceDpi / 96f);

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var kart = new Rectangle(1, 1, Width - 3, Height - 3);
            int yaricap = S(12);
            if (Cerceve)
            {
                Tema.YuvarlakDoldur(g, Color.White, kart, yaricap);
                Tema.YuvarlakCiz(g, Tema.Kenar, 1f, kart, yaricap);
            }

            using var gri = new SolidBrush(Tema.GriYazi);
            using var koyu = new SolidBrush(Tema.KoyuYazi);

            if (Makara == null)
            {
                g.DrawString(BosMetin, Tema.Normal, gri, kart, Tema.Ortali);
                return;
            }

            Spool m = Makara;
            int ic = S(16);
            int genislik = kart.Width - 2 * ic;

            // 1) Renk şeridi (renk seçilmediyse açık gri)
            bool renkVar = SpoolService.RenkKoduGecerliMi(m.ColorHex);
            Color renk = renkVar ? Tema.RenkCevir(m.ColorHex) : Tema.Kenar;
            var serit = new Rectangle(kart.X + S(8), kart.Y + S(8), kart.Width - S(16), S(64));
            Tema.YuvarlakDoldur(g, renk, serit, S(8));
            if (Tema.AcikRenkMi(renk))
                Tema.YuvarlakCiz(g, Tema.Kenar, 1f, serit, S(8));

            // Şeridin üstünde durum etiketleri (sağ üst)
            int etiketSag = serit.Right - S(8);
            if (m.AzKaldi)
                etiketSag = EtiketCiz(g, "Az kaldı", Tema.Uyari, etiketSag, serit.Y + S(8)) - S(6);
            if (m.IsLoaded)
                EtiketCiz(g, m.KonumKisa, Tema.VurguKoyu, etiketSag, serit.Y + S(8));

            // 2) Ad ve alt bilgi
            int y = serit.Bottom + S(12);
            string ad = m.DisplayName.Length > 0 ? m.DisplayName : "Marka · Malzeme";
            g.DrawString(ad, Tema.Baslik, koyu, new Rectangle(kart.X + ic, y, genislik, S(26)), Tema.SolOrta);
            y += S(26);

            string renkMetni = renkVar ? m.ColorHex.ToUpperInvariant() : "renk seçilmedi";
            if (!string.IsNullOrWhiteSpace(m.Color))
                renkMetni = m.Color + "  ·  " + renkMetni;
            string alt = $"{renkMetni}  ·  {m.Diameter.ToString("0.00", CultureInfo.InvariantCulture)} mm";
            g.DrawString(alt, Tema.Kucuk, gri, new Rectangle(kart.X + ic, y, genislik, S(18)), Tema.SolOrta);
            y += S(18) + S(14);

            // 3) Doluluk halkası
            int kalanYukseklik = kart.Bottom - y - S(54);
            int halkaBoyu = Math.Max(S(40), Math.Min(Math.Min(genislik, kalanYukseklik), S(124)));
            var halka = new Rectangle(kart.X + (kart.Width - halkaBoyu) / 2, y, halkaBoyu, halkaBoyu);
            Tema.HalkaCiz(g, halka, m.RemainingPercent, Tema.DolulukRengi(m.AzKaldi), S(10), Tema.Baslik);
            y = halka.Bottom + S(10);

            // 4) Gram ve not
            string gram = $"{m.RemainingWeight:0.#} g / {m.InitialWeight:0.#} g kaldı";
            g.DrawString(gram, Tema.KalinNormal, koyu, new Rectangle(kart.X + ic, y, genislik, S(22)), Tema.Ortali);
            y += S(22);

            if (!string.IsNullOrWhiteSpace(m.Note))
                g.DrawString(m.Note, Tema.Kucuk, gri, new Rectangle(kart.X + ic, y, genislik, S(18)), Tema.Ortali);
        }

        /// <summary>Sağ kenarı <paramref name="sag"/> olan yuvarlak etiketi çizer, sol kenarını döndürür.</summary>
        private int EtiketCiz(Graphics g, string metin, Color yaziRengi, int sag, int ust)
        {
            SizeF boyut = g.MeasureString(metin, Tema.Kucuk);
            int w = (int)Math.Ceiling(boyut.Width) + S(14);
            int h = S(20);
            var r = new Rectangle(sag - w, ust, w, h);
            Tema.YuvarlakDoldur(g, Color.White, r, h / 2);
            using var firca = new SolidBrush(yaziRengi);
            g.DrawString(metin, Tema.Kucuk, firca, r, Tema.Ortali);
            return r.Left;
        }
    }
}
