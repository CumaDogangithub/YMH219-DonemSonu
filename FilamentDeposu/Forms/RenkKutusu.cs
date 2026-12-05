using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace FilamentDeposu.Forms
{
    /// <summary>
    /// Ekleme penceresindeki "sık kullanılan renkler" satırında tıklanabilir küçük yuvarlak renk.
    /// Seçiliyken etrafına turuncu halka çizilir.
    /// </summary>
    internal sealed class RenkKutusu : Control
    {
        private bool _secili;

        public string Kod { get; }
        public string Ad { get; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Secili
        {
            get => _secili;
            set
            {
                if (_secili == value) return;
                _secili = value;
                Invalidate();
            }
        }

        public RenkKutusu(string kod, string ad, int boyut)
        {
            Kod = kod.ToUpperInvariant();
            Ad = ad;
            Size = new Size(boyut, boyut);
            Margin = new Padding(0, 0, boyut / 5, 0);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color renk = Tema.RenkCevir(Kod);
            var dis = new Rectangle(1, 1, Width - 3, Height - 3);
            int bosluk = Math.Max(3, Width / 6);
            var ic = Rectangle.Inflate(dis, -bosluk, -bosluk);

            if (Secili)
            {
                using var halka = new Pen(Tema.Vurgu, 2f);
                g.DrawEllipse(halka, dis);
            }

            using (var firca = new SolidBrush(renk))
                g.FillEllipse(firca, ic);

            if (Tema.AcikRenkMi(renk))
            {
                using var kenar = new Pen(Tema.Kenar, 1f);
                g.DrawEllipse(kenar, ic);
            }
        }
    }
}
