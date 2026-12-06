using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Globalization;
using DevExpress.XtraEditors;

namespace FilamentDeposu.Forms
{
    /// <summary>
    /// Modern renk seçici: üstte doygunluk/parlaklık alanı, altında ton çubuğu,
    /// #RRGGBB kutusu ve hazır renkler. Ekleme penceresinde renk kutusuna tıklayınca açılır.
    /// </summary>
    internal sealed class HexRenkSecici : Control
    {
        private enum Surukleme { Yok, Alan, Ton }

        private float _ton;          // 0–360
        private float _doygunluk = 1; // 0–1
        private float _parlaklik = 1; // 0–1
        private bool _renkVar;
        private bool _yaziGuncelleniyor;
        private Surukleme _surukleme = Surukleme.Yok;

        private readonly TextEdit _txtHex = new();
        private readonly FlowLayoutPanel _hazirRenkler = new()
        {
            BackColor = Color.White,
            WrapContents = true,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };

        /// <summary>Kullanıcı rengi değiştirince (alan, ton, hex kutusu ya da hazır renk) tetiklenir.</summary>
        public event EventHandler? RenkDegisti;

        public HexRenkSecici()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;

            _txtHex.Properties.MaxLength = 7;
            _txtHex.Properties.CharacterCasing = CharacterCasing.Upper;
            _txtHex.Properties.NullValuePrompt = "#RRGGBB";
            _txtHex.Properties.Appearance.Font = Tema.Kod;
            _txtHex.Properties.Appearance.Options.UseFont = true;
            _txtHex.EditValueChanged += TxtHex_EditValueChanged;
            _txtHex.Leave += (_, _) => HexYazisiniGuncelle();
            _txtHex.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter) { HexYazisiniGuncelle(); e.Handled = true; }
            };

            Controls.Add(_txtHex);
            Controls.Add(_hazirRenkler);
        }

        /// <summary>Seçili renk (#RRGGBB); renk seçilmemişse null.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? RenkKodu
        {
            get => _renkVar ? Tema.RenkKodu(HsvRenk(_ton, _doygunluk, _parlaklik)) : null;
            set
            {
                if (value != null && Services.SpoolService.RenkKoduGecerliMi(value))
                {
                    RgbdenHsv(Tema.RenkCevir(value));
                    _renkVar = true;
                }
                else
                {
                    _renkVar = false;
                }
                HexYazisiniGuncelle();
                Invalidate();
            }
        }

        /// <summary>Alttaki hazır renk noktalarını (kullandıkların + hazır renkler) yeniden dizer.</summary>
        public void HazirRenkleriAyarla(IEnumerable<(string Kod, string Ad)> renkler)
        {
            _hazirRenkler.SuspendLayout();
            try
            {
                foreach (RenkKutusu eski in _hazirRenkler.Controls.OfType<RenkKutusu>().ToList())
                {
                    _hazirRenkler.Controls.Remove(eski);
                    eski.Dispose();
                }

                int boyut = S(24);
                foreach (var (kod, ad) in renkler)
                {
                    var nokta = new RenkKutusu(kod, ad, boyut) { Secili = kod == RenkKodu, Margin = new Padding(0, 0, S(4), S(4)) };
                    nokta.Click += (s, _) =>
                    {
                        if (s is RenkKutusu tiklanan)
                            KullaniciRengiSecti(Tema.RenkCevir(tiklanan.Kod));
                    };
                    DevExpress.Utils.ToolTipController.DefaultController.SetToolTip(nokta, string.IsNullOrEmpty(ad) ? kod : $"{ad}  {kod}");
                    _hazirRenkler.Controls.Add(nokta);
                }
            }
            finally
            {
                _hazirRenkler.ResumeLayout();
            }
        }

        private int S(int piksel) => (int)Math.Round(piksel * DeviceDpi / 96f);

        // ---------------------------------------------------------------
        // Yerleşim
        // ---------------------------------------------------------------

        private int Kenar => S(12);
        private Rectangle Alan => new(Kenar, Kenar, Math.Max(10, Width - 2 * Kenar), S(150));
        private Rectangle TonCubugu => new(Kenar, Alan.Bottom + S(12), Alan.Width, S(14));
        private Rectangle Onizleme => new(Kenar, TonCubugu.Bottom + S(14), S(40), S(40));
        private int HazirBaslikY => Onizleme.Bottom + S(12);

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            int x = Onizleme.Right + S(10);
            _txtHex.Location = new Point(x, Onizleme.Top + S(16));
            _txtHex.Width = S(110);
            _hazirRenkler.Location = new Point(Kenar, HazirBaslikY + S(20));
            _hazirRenkler.Size = new Size(Alan.Width, Math.Max(S(28), Height - _hazirRenkler.Top - Kenar));
        }

        // ---------------------------------------------------------------
        // Çizim
        // ---------------------------------------------------------------

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            AlaniCiz(g);
            TonCubugunuCiz(g);

            // Önizleme karesi ve yazılar
            Rectangle on = Onizleme;
            if (_renkVar)
                Tema.YuvarlakDoldur(g, HsvRenk(_ton, _doygunluk, _parlaklik), on, S(8));
            else
                Tema.YuvarlakDoldur(g, Tema.CubukZemini, on, S(8));
            Tema.YuvarlakCiz(g, Tema.Kenar, 1f, on, S(8));

            using var gri = new SolidBrush(Tema.GriYazi);
            g.DrawString("HEX", Tema.BolumBasligi, gri, on.Right + S(10), on.Top);
            if (_renkVar)
            {
                Color c = HsvRenk(_ton, _doygunluk, _parlaklik);
                g.DrawString($"R {c.R}  G {c.G}  B {c.B}", Tema.Kucuk, gri,
                    new Rectangle(_txtHex.Right + S(10), _txtHex.Top, Math.Max(0, Width - _txtHex.Right - S(10) - Kenar), _txtHex.Height),
                    Tema.SolOrta);
            }
            g.DrawString("Kullandıkların ve hazır renkler", Tema.BolumBasligi, gri, Kenar, HazirBaslikY);
        }

        private void AlaniCiz(Graphics g)
        {
            Rectangle alan = Alan;
            using var yol = Tema.YuvarlakKose(alan, S(8));
            GraphicsState durum = g.Save();
            g.SetClip(yol);

            using (var tonFircasi = new SolidBrush(HsvRenk(_ton, 1, 1)))
                g.FillRectangle(tonFircasi, alan);
            var genis = Rectangle.Inflate(alan, 1, 1);
            using (var beyaz = new LinearGradientBrush(genis, Color.White, Color.FromArgb(0, Color.White), LinearGradientMode.Horizontal))
                g.FillRectangle(beyaz, alan);
            using (var siyah = new LinearGradientBrush(genis, Color.FromArgb(0, Color.Black), Color.Black, LinearGradientMode.Vertical))
                g.FillRectangle(siyah, alan);

            g.Restore(durum);
            Tema.YuvarlakCiz(g, Tema.Kenar, 1f, alan, S(8));

            if (_renkVar)
            {
                int x = alan.X + (int)Math.Round(_doygunluk * alan.Width);
                int y = alan.Y + (int)Math.Round((1 - _parlaklik) * alan.Height);
                int r = S(7);
                var isaret = new Rectangle(x - r, y - r, 2 * r, 2 * r);
                using var dis = new Pen(Color.FromArgb(120, 0, 0, 0), 1f);
                using var ic = new Pen(Color.White, 2f);
                g.DrawEllipse(ic, isaret);
                g.DrawEllipse(dis, Rectangle.Inflate(isaret, 1, 1));
            }
        }

        private void TonCubugunuCiz(Graphics g)
        {
            Rectangle cubuk = TonCubugu;
            using (var yol = Tema.YuvarlakKose(cubuk, cubuk.Height / 2))
            using (var firca = new LinearGradientBrush(Rectangle.Inflate(cubuk, 1, 0), Color.Red, Color.Red, LinearGradientMode.Horizontal))
            {
                firca.InterpolationColors = new ColorBlend
                {
                    Colors = new[] { Color.Red, Color.Yellow, Color.Lime, Color.Cyan, Color.Blue, Color.Magenta, Color.Red },
                    Positions = new[] { 0f, 1 / 6f, 2 / 6f, 3 / 6f, 4 / 6f, 5 / 6f, 1f }
                };
                g.FillPath(firca, yol);
            }

            int x = cubuk.X + (int)Math.Round(_ton / 360f * cubuk.Width);
            int r = S(8);
            var isaret = new Rectangle(x - r, cubuk.Y + cubuk.Height / 2 - r, 2 * r, 2 * r);
            using (var dolgu = new SolidBrush(HsvRenk(_ton, 1, 1)))
                g.FillEllipse(dolgu, isaret);
            using var beyaz = new Pen(Color.White, 2.5f);
            using var golge = new Pen(Color.FromArgb(90, 0, 0, 0), 1f);
            g.DrawEllipse(beyaz, isaret);
            g.DrawEllipse(golge, Rectangle.Inflate(isaret, 1, 1));
        }

        // ---------------------------------------------------------------
        // Fare
        // ---------------------------------------------------------------

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left)
                return;

            if (Alan.Contains(e.Location))
                _surukleme = Surukleme.Alan;
            else if (Rectangle.Inflate(TonCubugu, 0, S(6)).Contains(e.Location))
                _surukleme = Surukleme.Ton;
            else
                return;

            Capture = true;
            FareyiUygula(e.Location);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_surukleme != Surukleme.Yok)
                FareyiUygula(e.Location);
            else
                Cursor = Alan.Contains(e.Location) || Rectangle.Inflate(TonCubugu, 0, S(6)).Contains(e.Location) ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _surukleme = Surukleme.Yok;
            Capture = false;
        }

        private void FareyiUygula(Point p)
        {
            if (_surukleme == Surukleme.Alan)
            {
                Rectangle alan = Alan;
                _doygunluk = Math.Clamp((p.X - alan.X) / (float)alan.Width, 0f, 1f);
                _parlaklik = 1f - Math.Clamp((p.Y - alan.Y) / (float)alan.Height, 0f, 1f);
            }
            else if (_surukleme == Surukleme.Ton)
            {
                Rectangle cubuk = TonCubugu;
                _ton = Math.Clamp((p.X - cubuk.X) / (float)cubuk.Width, 0f, 1f) * 360f;
                if (!_renkVar) { _doygunluk = 1; _parlaklik = 1; }
            }
            _renkVar = true;
            Degisti();
        }

        // ---------------------------------------------------------------
        // Hex kutusu
        // ---------------------------------------------------------------

        private void TxtHex_EditValueChanged(object? sender, EventArgs e)
        {
            if (_yaziGuncelleniyor)
                return;

            string yazi = (_txtHex.Text ?? string.Empty).Trim().TrimStart('#');
            if (yazi.Length == 6 && int.TryParse(yazi, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out _))
            {
                RgbdenHsv(Tema.RenkCevir("#" + yazi));
                _renkVar = true;
                Invalidate();
                NoktalariIsaretle();
                RenkDegisti?.Invoke(this, EventArgs.Empty);
            }
        }

        private void HexYazisiniGuncelle()
        {
            _yaziGuncelleniyor = true;
            try
            {
                _txtHex.EditValue = RenkKodu;
            }
            finally
            {
                _yaziGuncelleniyor = false;
            }
        }

        private void KullaniciRengiSecti(Color renk)
        {
            RgbdenHsv(renk);
            _renkVar = true;
            Degisti();
        }

        private void Degisti()
        {
            HexYazisiniGuncelle();
            NoktalariIsaretle();
            Invalidate();
            RenkDegisti?.Invoke(this, EventArgs.Empty);
        }

        private void NoktalariIsaretle()
        {
            string? kod = RenkKodu;
            foreach (RenkKutusu nokta in _hazirRenkler.Controls.OfType<RenkKutusu>())
                nokta.Secili = nokta.Kod == kod;
        }

        // ---------------------------------------------------------------
        // Renk dönüşümleri (RenkDonusumu.cs)
        // ---------------------------------------------------------------

        private void RgbdenHsv(Color c)
        {
            var (ton, doygunluk, parlaklik) = RenkDonusumu.RenkHsv(c);
            if (ton.HasValue) _ton = ton.Value; // gri tonlarda önceki ton korunur
            _doygunluk = doygunluk;
            _parlaklik = parlaklik;
        }

        private static Color HsvRenk(float ton, float doygunluk, float parlaklik) =>
            RenkDonusumu.HsvRenk(ton, doygunluk, parlaklik);
    }
}
