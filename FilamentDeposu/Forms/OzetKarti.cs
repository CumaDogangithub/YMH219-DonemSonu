using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace FilamentDeposu.Forms
{
    /// <summary>
    /// Ana ekranın üstündeki özet kartı ("12 makara", "8,4 kg" ...).
    /// Seçilebilir kartlara tıklayınca liste o karta göre süzülür.
    /// </summary>
    internal sealed class OzetKarti : Control
    {
        private string _baslik = string.Empty;
        private string _deger = "0";
        private string _aciklama = string.Empty;
        private bool _uyari;
        private bool _secili;
        private bool _fareUstunde;

        public OzetKarti()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
        }

        [DefaultValue("")]
        public string Baslik
        {
            get => _baslik;
            set { _baslik = value ?? string.Empty; Invalidate(); }
        }

        private string _simge = string.Empty;

        /// <summary>Kartın sağ üstündeki yuvarlak simge (Segoe MDL2 karakteri ya da kısa yazı, ör. "kg").</summary>
        [DefaultValue("")]
        public string Simge
        {
            get => _simge;
            set { _simge = value ?? string.Empty; Invalidate(); }
        }

        /// <summary>false ise kart yalnızca bilgi gösterir, tıklanınca seçilmez.</summary>
        [DefaultValue(true)]
        public bool Secilebilir { get; set; } = true;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Deger
        {
            get => _deger;
            set { _deger = value ?? string.Empty; Invalidate(); }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Aciklama
        {
            get => _aciklama;
            set { _aciklama = value ?? string.Empty; Invalidate(); }
        }

        /// <summary>true ise değer kırmızı yazılır (ör. az kalan makara varsa).</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Uyari
        {
            get => _uyari;
            set { _uyari = value; Invalidate(); }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Secili
        {
            get => _secili;
            set { _secili = value; Invalidate(); }
        }

        private int S(int piksel) => (int)Math.Round(piksel * DeviceDpi / 96f);

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _fareUstunde = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _fareUstunde = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var kart = new Rectangle(1, 1, Width - 3, Height - 3);
            bool vurgulu = Secili || (Secilebilir && _fareUstunde);
            Tema.YuvarlakDoldur(g, Secili ? Color.FromArgb(255, 247, 237) : Color.White, kart, S(10));
            Tema.YuvarlakCiz(g, Secili ? Tema.Vurgu : vurgulu ? Tema.VurguAcik : Tema.Kenar, Secili ? 2f : 1f, kart, S(10));

            int x = S(18);
            using var gri = new SolidBrush(Tema.GriYazi);
            using var degerFircasi = new SolidBrush(Uyari ? Tema.Uyari : Secili ? Tema.VurguKoyu : Tema.KoyuYazi);

            // Sağ üstte yuvarlak simge
            int simgeCapi = S(34);
            int yaziSagSiniri = Width - S(12);
            if (Simge.Length > 0)
            {
                var daire = new Rectangle(Width - S(16) - simgeCapi, S(14), simgeCapi, simgeCapi);
                using (var zemin = new SolidBrush(Uyari ? Tema.UyariAcik : Tema.VurguAcik))
                    g.FillEllipse(zemin, daire);

                bool simgeKarakteri = Simge[0] >= '\uE000' && Simge[0] <= '\uF8FF';
                using var simgeFontu = simgeKarakteri
                    ? new Font("Segoe MDL2 Assets", 11F)
                    : new Font("Segoe UI Semibold", 8.5F);
                using var simgeFircasi = new SolidBrush(Uyari ? Tema.Uyari : Tema.VurguKoyu);
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                g.DrawString(Simge, simgeFontu, simgeFircasi, daire, Tema.Ortali);
                yaziSagSiniri = daire.Left - S(6);
            }

            int genislik = Math.Max(0, yaziSagSiniri - x);
            g.DrawString(Baslik, Tema.Normal, gri, new Rectangle(x, S(12), genislik, S(20)), Tema.SolOrta);
            g.DrawString(Deger, Tema.BuyukSayi, degerFircasi, new Rectangle(x, S(32), Width - x - S(10), S(36)), Tema.SolOrta);
            g.DrawString(Aciklama, Tema.Kucuk, gri, new Rectangle(x, S(68), Width - x - S(10), S(18)), Tema.SolOrta);
        }
    }
}
