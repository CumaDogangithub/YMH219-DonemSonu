using System.ComponentModel;
using System.Drawing.Drawing2D;
using FilamentDeposu.Models;
using FilamentDeposu.Services;

namespace FilamentDeposu.Forms
{
    /// <summary>
    /// "AMS'den oku" penceresinde bir AMS yuvasının satırı: yazıcıdaki filament, uygulamadaki makara,
    /// uyum durumu, açıklama ve (varsa) öneriyi uygulayan düğme. Düğmeye basılınca IslemIstendi tetiklenir.
    /// </summary>
    internal sealed class AmsYuvaSatiri : Control
    {
        // Sütun konumları (96 DPI piksel); pencerenin sütun başlıkları da bunları kullanır.
        internal const int KonumX = 14;
        internal const int KonumGenisligi = 46;
        internal const int YaziciX = 76;
        internal const int YaziciGenisligi = 176;
        internal const int UygulamaX = 262;
        internal const int UygulamaGenisligi = 246;
        internal const int DurumX = 516;
        internal const int DurumGenisligi = 112;
        internal const int DugmeGenisligi = 124;
        /// <summary>Satır yüksekliği: kart 62 + alt boşluk 8.</summary>
        internal const int SatirYuksekligi = 70;

        private YuvaKarsilastirmasi? _karsilastirma;
        private Rectangle _dugme;
        private bool _dugmeUstunde;

        public AmsYuvaSatiri()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        /// <summary>Öneri düğmesine basıldı.</summary>
        public event EventHandler? IslemIstendi;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public YuvaKarsilastirmasi? Karsilastirma
        {
            get => _karsilastirma;
            set
            {
                _karsilastirma = value;
                Invalidate();
            }
        }

        private int S(int piksel) => (int)Math.Round(piksel * DeviceDpi / 96f);

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool ustunde = _dugme.Contains(e.Location);
            if (ustunde == _dugmeUstunde)
                return;
            _dugmeUstunde = ustunde;
            Cursor = ustunde ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _dugmeUstunde = false;
            Cursor = Cursors.Default;
            Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button == MouseButtons.Left && _dugme.Contains(e.Location))
                IslemIstendi?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            YuvaKarsilastirmasi? k = _karsilastirma;
            if (k == null)
                return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var kart = new Rectangle(1, 1, Width - 3, Height - S(8) - 2);
            Tema.YuvarlakDoldur(g, Color.White, kart, S(10));
            Tema.YuvarlakCiz(g, Tema.Kenar, 1f, kart, S(10));
            int orta = kart.Top + S(22);

            // Yuva rozeti
            var rozet = new Rectangle(S(KonumX), orta - S(13), S(KonumGenisligi), S(26));
            Tema.YuvarlakDoldur(g, Tema.AcikZemin, rozet, S(8));
            using (var koyu = new SolidBrush(Tema.KoyuYazi))
                g.DrawString(k.Konum, Tema.KalinNormal, koyu, rozet, Tema.Ortali);

            // Yazıcıda
            var yaziciAlani = new Rectangle(S(YaziciX), orta - S(11), S(YaziciGenisligi), S(22));
            if (k.Yazici == null)
                MetinCiz(g, "Böyle bir yuva yok", yaziciAlani, Tema.GriYazi);
            else if (k.Yazici.Bos)
                RenkliMetinCiz(g, null, "Boş", yaziciAlani, Tema.GriYazi);
            else
                RenkliMetinCiz(g, k.Yazici.RenkKodu, AmsKarsilastirma.FilamentAdi(k.Yazici), yaziciAlani, Tema.KoyuYazi);

            // Uygulamada
            var uygulamaAlani = new Rectangle(S(UygulamaX), orta - S(11), S(UygulamaGenisligi), S(22));
            if (k.Makara == null)
                MetinCiz(g, "Makara yok", uygulamaAlani, Tema.GriYazi);
            else
                RenkliMetinCiz(g, k.Makara.ColorHex, $"{AmsKarsilastirma.MakaraAdi(k.Makara)} · {k.Makara.RemainingWeight:0} g",
                    uygulamaAlani, Tema.KoyuYazi);

            // Durum etiketi
            (string durum, Color yazi, Color zemin) = k.Uyum switch
            {
                YuvaUyumu.Uyusuyor => (k.Makara == null ? "Boş" : "Uyuşuyor", Tema.BasariKoyu, Tema.BasariAcik),
                YuvaUyumu.Farkli => ("Farklı", Tema.Uyari, Tema.UyariAcik),
                YuvaUyumu.UygulamadaYok => ("Uygulamada yok", Tema.Sinirda, Tema.SinirdaAcik),
                YuvaUyumu.YazicidaBos => ("Yazıcıda boş", Tema.Sinirda, Tema.SinirdaAcik),
                _ => ("Yazıcıda yok", Tema.Sinirda, Tema.SinirdaAcik)
            };
            using (var olcu = new Font(Tema.Kucuk, FontStyle.Bold))
            {
                int w = Math.Min(S(DurumGenisligi), (int)Math.Ceiling(g.MeasureString(durum, olcu).Width) + S(16));
                var etiket = new Rectangle(S(DurumX), orta - S(11), w, S(22));
                Tema.YuvarlakDoldur(g, zemin, etiket, S(11));
                using var firca = new SolidBrush(yazi);
                g.DrawString(durum, olcu, firca, etiket, Tema.Ortali);
            }

            // Öneri düğmesi
            _dugme = Rectangle.Empty;
            string? dugmeMetni = k.Oneri switch
            {
                OneriTuru.Tasi => "Yuvaya koy",
                OneriTuru.RafaAl => "Rafa al",
                OneriTuru.MakaraEkle => "Makara ekle",
                _ => null
            };
            if (dugmeMetni != null)
            {
                _dugme = new Rectangle(kart.Right - S(14) - S(DugmeGenisligi), orta - S(15), S(DugmeGenisligi), S(30));
                bool dolu = k.OtomatikUygulanabilir;
                Color zeminRengi = dolu ? (_dugmeUstunde ? Tema.VurguKoyu : Tema.Vurgu) : (_dugmeUstunde ? Tema.VurguAcik : Color.White);
                Tema.YuvarlakDoldur(g, zeminRengi, _dugme, S(8));
                if (!dolu)
                    Tema.YuvarlakCiz(g, Tema.Vurgu, 1f, _dugme, S(8));
                using var firca = new SolidBrush(dolu ? Color.White : Tema.VurguKoyu);
                g.DrawString(dugmeMetni, Tema.KalinNormal, firca, _dugme, Tema.Ortali);
            }

            // Açıklama satırı
            string aciklama = k.Sorunlu ? k.Aciklama : string.Empty;
            if (k.OneriMetni.Length > 0)
                aciklama += (aciklama.Length > 0 ? " — " : string.Empty) + k.OneriMetni;
            if (aciklama.Length > 0)
            {
                int sag = _dugme.IsEmpty ? kart.Right - S(14) : _dugme.Left - S(12);
                var alan = new Rectangle(S(YaziciX), kart.Top + S(38), Math.Max(0, sag - S(YaziciX)), S(20));
                MetinCiz(g, aciklama, alan, Tema.GriYazi, Tema.Kucuk);
            }
        }

        private static void MetinCiz(Graphics g, string metin, Rectangle alan, Color renk, Font? yazi = null)
        {
            using var firca = new SolidBrush(renk);
            using var bicim = new StringFormat(Tema.SolOrta) { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
            g.DrawString(metin, yazi ?? Tema.Normal, firca, alan, bicim);
        }

        /// <summary>Solda renk noktası (renk null ise kesikli boş daire), yanında metin.</summary>
        private void RenkliMetinCiz(Graphics g, string? renkKodu, string metin, Rectangle alan, Color yaziRengi)
        {
            int cap = S(16);
            var nokta = new Rectangle(alan.X, alan.Y + (alan.Height - cap) / 2, cap, cap);
            if (renkKodu == null)
            {
                using var kesikli = new Pen(Tema.CubukZemini, Math.Max(1f, S(1))) { DashStyle = DashStyle.Dash };
                g.DrawEllipse(kesikli, nokta);
            }
            else
            {
                Color renk = renkKodu.Length > 0 ? Tema.RenkCevir(renkKodu) : Tema.AcikZemin;
                using (var firca = new SolidBrush(renk))
                    g.FillEllipse(firca, nokta);
                using var kenar = new Pen(Tema.AcikRenkMi(renk) ? Tema.Kenar : Color.FromArgb(40, 0, 0, 0));
                g.DrawEllipse(kenar, nokta);
            }
            var yazi = Rectangle.FromLTRB(nokta.Right + S(8), alan.Top, alan.Right, alan.Bottom);
            MetinCiz(g, metin, yazi, yaziRengi);
        }

        /// <summary>Sütun başlıklarını (pencerenin üstündeki şerit) satırlarla aynı hizada çizer.</summary>
        internal static void SutunBasliklariniCiz(Graphics g, Rectangle alan, int dpi)
        {
            int S(int piksel) => (int)Math.Round(piksel * dpi / 96f);
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            using var gri = new SolidBrush(Tema.GriYazi);
            using var yazi = new Font(Tema.Kucuk, FontStyle.Bold);
            void Baslik(string metin, int x, int genislik) =>
                g.DrawString(metin, yazi, gri, new Rectangle(alan.X + S(x), alan.Y, S(genislik), alan.Height), Tema.SolOrta);

            Baslik("YUVA", KonumX, KonumGenisligi + 10);
            Baslik("YAZICIDA", YaziciX, YaziciGenisligi);
            Baslik("UYGULAMADA", UygulamaX, UygulamaGenisligi);
            Baslik("DURUM", DurumX, DurumGenisligi);
        }
    }
}
