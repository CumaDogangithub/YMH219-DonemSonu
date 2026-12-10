using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Globalization;
using FilamentDeposu.Models;

namespace FilamentDeposu.Forms
{
    /// <summary>
    /// Ana ekranda özet kartlarının altındaki yazıcı şeridi: bağlantı durumu, sürmekte olan baskı
    /// (ad, yüzde, kalan süre, katman), nozul/tabla sıcaklıkları ve AMS yuvalarının renkleri.
    /// Tıklanınca ayarlar açılır (Form1). Fareyle yuvanın üstüne gelince ayrıntısı görünür.
    /// </summary>
    internal sealed class YaziciSeridi : Control
    {
        private const int KimlikGenisligi = 260;
        private const int SicaklikGenisligi = 176;
        private const int YuvaGenisligi = 38;
        private const int EnFazlaYuva = 10;
        private const int AmsDugmesiGenisligi = 96;

        private YaziciDurumu _durum = YaziciDurumu.Ayarlanmadi();
        private readonly ToolTip _ipucu = new() { InitialDelay = 250, ReshowDelay = 100 };
        private readonly List<(Rectangle Alan, string Metin)> _ipucuAlanlari = new();
        private string? _gosterilenIpucu;
        private bool _fareUstunde;
        private IReadOnlyDictionary<string, string> _yuvaNotlari = new Dictionary<string, string>();
        private string _kayitNotu = string.Empty;
        private string _kayitAyrintisi = string.Empty;
        private Rectangle _amsAlani;
        private bool _amsUstunde;
        private Point _sonBasilan;

        public YaziciSeridi()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public YaziciDurumu Durum
        {
            get => _durum;
            set
            {
                _durum = value ?? YaziciDurumu.Ayarlanmadi();
                Invalidate();
            }
        }

        /// <summary>"AMS'den oku" bölümüne (yuvalar ya da düğme) tıklandı. Şeridin geri kalanı Click tetikler.</summary>
        public event EventHandler? AmsTiklandi;

        /// <summary>Uygulamayla uyuşmayan AMS yuvaları: konum → açıklama (Form1 her raporda günceller).</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IReadOnlyDictionary<string, string> YuvaNotlari
        {
            get => _yuvaNotlari;
            set
            {
                _yuvaNotlari = value ?? new Dictionary<string, string>();
                Invalidate();
            }
        }

        /// <summary>Baskının otomatik kaydının kısa durumu ("48,18 g düşüldü", "28,91 g geri eklendi"); yoksa boş.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string KayitNotu
        {
            get => _kayitNotu;
            set
            {
                _kayitNotu = value ?? string.Empty;
                Invalidate();
            }
        }

        /// <summary>Kayıt notunun ayrıntısı; fareyle baskı bölümünün üstüne gelince görünür.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string KayitAyrintisi
        {
            get => _kayitAyrintisi;
            set
            {
                _kayitAyrintisi = value ?? string.Empty;
                Invalidate();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _ipucu.Dispose();
            base.Dispose(disposing);
        }

        private int S(int piksel) => (int)Math.Round(piksel * DeviceDpi / 96f);

        // ===============================================================
        // Fare: kenarlık vurgusu ve ipuçları
        // ===============================================================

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
            _amsUstunde = false;
            IpucunuGizle();
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            _sonBasilan = e.Location;
        }

        protected override void OnClick(EventArgs e)
        {
            if (!_amsAlani.IsEmpty && _amsAlani.Contains(_sonBasilan))
                AmsTiklandi?.Invoke(this, EventArgs.Empty);
            else
                base.OnClick(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool amsUstunde = _amsAlani.Contains(e.Location);
            if (amsUstunde != _amsUstunde)
            {
                _amsUstunde = amsUstunde;
                Invalidate();
            }

            string? metin = _ipucuAlanlari.FirstOrDefault(a => a.Alan.Contains(e.Location)).Metin;
            if (metin == _gosterilenIpucu)
                return;
            IpucunuGizle();
            if (metin != null)
            {
                _gosterilenIpucu = metin;
                _ipucu.Show(metin, this, e.X + S(12), e.Y + S(20), 8000);
            }
        }

        private void IpucunuGizle()
        {
            if (_gosterilenIpucu == null)
                return;
            _gosterilenIpucu = null;
            _ipucu.Hide(this);
        }

        // ===============================================================
        // Çizim
        // ===============================================================

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            _ipucuAlanlari.Clear();
            _amsAlani = Rectangle.Empty;

            var kart = new Rectangle(1, 1, Width - 3, Height - 3);
            Tema.YuvarlakDoldur(g, Color.White, kart, S(10));
            Tema.YuvarlakCiz(g, _fareUstunde ? Tema.VurguAcik : Tema.Kenar, 1f, kart, S(10));

            int sol = S(16);
            int sag = Width - S(16);
            var kimlik = new Rectangle(sol, 0, Math.Min(S(KimlikGenisligi), Math.Max(0, sag - sol)), Height);
            KimlikCiz(g, kimlik);
            sol = kimlik.Right + S(12);

            if (!Durum.VeriVar)
            {
                IpucuMetniCiz(g, new Rectangle(sol, 0, Math.Max(0, sag - sol), Height));
                return;
            }

            // Sağdan sola: "AMS'den oku" düğmesi, yuvalar, sıcaklıklar; kalan genişlik baskıya
            int yuvaSayisi = Math.Min(Durum.Yuvalar.Count, EnFazlaYuva);
            bool amsVar = Durum.Yuvalar.Any(y => !y.Harici) || YuvaNotlari.Count > 0;
            if (amsVar)
            {
                var dugme = new Rectangle(sag - S(AmsDugmesiGenisligi), (Height - S(46)) / 2, S(AmsDugmesiGenisligi), S(46));
                AmsDugmesiCiz(g, dugme);
                _amsAlani = dugme;
                sag = dugme.Left - S(12);
            }
            if (yuvaSayisi > 0)
            {
                int genislik = YuvalarGenisligi(yuvaSayisi);
                var alan = new Rectangle(sag - genislik, 0, genislik, Height);
                AyiriciCiz(g, alan.Left - S(14));
                YuvalariCiz(g, alan, yuvaSayisi);
                if (amsVar)
                    _amsAlani = Rectangle.Union(_amsAlani, alan);
                sag = alan.Left - S(28);
            }

            var sicaklik = new Rectangle(sag - S(SicaklikGenisligi), 0, S(SicaklikGenisligi), Height);
            if (sicaklik.Left - sol > S(160))
            {
                AyiriciCiz(g, sicaklik.Left - S(14));
                SicakliklariCiz(g, sicaklik);
                sag = sicaklik.Left - S(28);
            }

            AyiriciCiz(g, sol - S(6));
            BaskiCiz(g, new Rectangle(sol + S(8), 0, Math.Max(0, sag - sol - S(8)), Height));

            // Bağlantı yokken son bilinen veriler soluk gösterilir.
            if (Durum.Baglanti != BaglantiDurumu.Bagli)
            {
                using var soluk = new SolidBrush(Color.FromArgb(150, Color.White));
                g.FillRectangle(soluk, Rectangle.FromLTRB(sol, S(6), Width - S(8), Height - S(6)));
            }
        }

        private void AyiriciCiz(Graphics g, int x)
        {
            using var kalem = new Pen(Tema.Kenar);
            g.DrawLine(kalem, x, S(16), x, Height - S(16));
        }

        /// <summary>Sol bölüm: yazıcı simgesi, bağlantı noktası, "Yazıcı" başlığı ve durum metni.</summary>
        private void KimlikCiz(Graphics g, Rectangle alan)
        {
            int cap = S(42);
            var daire = new Rectangle(alan.X, alan.Y + (alan.Height - cap) / 2, cap, cap);
            bool bagli = Durum.Baglanti == BaglantiDurumu.Bagli;
            using (var zemin = new SolidBrush(bagli ? Tema.VurguAcik : Tema.AcikZemin))
                g.FillEllipse(zemin, daire);
            using (var simgeFontu = new Font("Segoe MDL2 Assets", 13F))
            using (var simgeFircasi = new SolidBrush(bagli ? Tema.VurguKoyu : Tema.GriYazi))
                g.DrawString(Tema.SimgeYazici, simgeFontu, simgeFircasi, daire, Tema.Ortali);

            int nokta = S(13);
            var noktaAlani = new Rectangle(daire.Right - nokta + S(1), daire.Bottom - nokta + S(1), nokta, nokta);
            using (var cerceve = new SolidBrush(Color.White))
                g.FillEllipse(cerceve, Rectangle.Inflate(noktaAlani, S(2), S(2)));
            using (var noktaFircasi = new SolidBrush(BaglantiRengi()))
                g.FillEllipse(noktaFircasi, noktaAlani);

            int x = daire.Right + S(12);
            int genislik = Math.Max(0, alan.Right - x);
            using var koyu = new SolidBrush(Tema.KoyuYazi);
            g.DrawString("Yazıcı", Tema.KalinNormal, koyu, new Rectangle(x, alan.Y + S(14), genislik, S(22)), Tema.SolOrta);

            string metin = BaglantiMetni();
            Color renk = Durum.Baglanti switch
            {
                BaglantiDurumu.Hata => Tema.Uyari,
                BaglantiDurumu.Koptu => Tema.Sinirda,
                BaglantiDurumu.Bagli => Tema.BasariKoyu,
                _ => Tema.GriYazi
            };
            using var yazi = new SolidBrush(renk);
            using var ikiSatir = new StringFormat { Trimming = StringTrimming.EllipsisWord };
            var metinAlani = new Rectangle(x, alan.Y + S(36), genislik, S(34));
            g.DrawString(metin, Tema.Kucuk, yazi, metinAlani, ikiSatir);

            if (Durum.Mesaj.Length > 0 && Durum.Baglanti is BaglantiDurumu.Koptu or BaglantiDurumu.Hata)
                _ipucuAlanlari.Add((alan, Durum.Mesaj));
        }

        private Color BaglantiRengi() => Durum.Baglanti switch
        {
            BaglantiDurumu.Bagli => Tema.Basari,
            BaglantiDurumu.Baglaniyor => Tema.Vurgu,
            BaglantiDurumu.Koptu => Tema.Sinirda,
            BaglantiDurumu.Hata => Tema.Uyari,
            _ => Tema.CubukZemini
        };

        private string BaglantiMetni() => Durum.Baglanti switch
        {
            BaglantiDurumu.Ayarlanmadi => "Bağlı değil · ayarlamak için tıkla",
            BaglantiDurumu.Baglaniyor => Durum.Mesaj.Length > 0 ? Durum.Mesaj : "Bağlanıyor…",
            BaglantiDurumu.Bagli => "Bağlı · " + Durum.BaskiDurumuMetni,
            _ => Durum.Mesaj
        };

        /// <summary>Henüz yazıcıdan veri yokken kalan alana açıklama yazar.</summary>
        private void IpucuMetniCiz(Graphics g, Rectangle alan)
        {
            string metin = Durum.Baglanti switch
            {
                BaglantiDurumu.Ayarlanmadi =>
                    "Yazıcının IP adresini, seri numarasını ve erişim kodunu Ayarlar'a girince baskı durumu, " +
                    "sıcaklıklar ve AMS yuvaları burada canlı görünür.",
                BaglantiDurumu.Baglaniyor => "Yazıcıdan durum bilgisi bekleniyor…",
                _ => "Bağlantı ayarlarını kontrol etmek için tıkla."
            };
            using var gri = new SolidBrush(Tema.GriYazi);
            using var bicim = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisWord };
            g.DrawString(metin, Tema.Normal, gri, Rectangle.Inflate(alan, 0, -S(10)), bicim);
        }

        /// <summary>Orta bölüm: sürmekte olan baskı ya da son baskının sonucu.</summary>
        private void BaskiCiz(Graphics g, Rectangle alan)
        {
            if (alan.Width < S(60))
                return;

            using var koyu = new SolidBrush(Tema.KoyuYazi);
            using var gri = new SolidBrush(Tema.GriYazi);

            string ipucu = KayitAyrintisi.Length > 0 ? KayitAyrintisi : KayitNotu;
            if (ipucu.Length > 0)
                _ipucuAlanlari.Add((alan, ipucu));

            if (!Durum.BaskiSuruyor)
            {
                bool sonuc = Durum.BaskiDurumu is "FINISH" or "FAILED" && Durum.BaskiAdi.Length > 0;
                string baslik = sonuc ? "Son baskı: " + Durum.BaskiAdi : "Şu an baskı yok";
                g.DrawString(baslik, Tema.KalinNormal, koyu, new Rectangle(alan.X, alan.Y + S(14), alan.Width, S(22)), Tema.SolOrta);

                (Color yaziRengi, Color zemin) = Durum.BaskiDurumu switch
                {
                    "FINISH" => (Tema.BasariKoyu, Tema.BasariAcik),
                    "FAILED" => (Tema.Uyari, Tema.UyariAcik),
                    _ => (Tema.GriYazi, Tema.AcikZemin)
                };
                int x = EtiketCiz(g, Durum.BaskiDurumuMetni, yaziRengi, zemin, alan.X, alan.Y + S(42));
                if (Durum.HataKodu != 0)
                    x = HataKoduCiz(g, new Rectangle(x + S(8), alan.Y + S(42), Math.Max(0, alan.Right - x - S(8)), S(22)));
                if (sonuc && KayitNotu.Length > 0)
                    g.DrawString(KayitNotu, Tema.Kucuk, gri,
                        new Rectangle(x + S(8), alan.Y + S(42), Math.Max(0, alan.Right - x - S(8)), S(22)), Tema.SolOrta);
                return;
            }

            // Başlık satırı: baskı adı ve yüzde
            string yuzde = Durum.Yuzde is int y ? $"%{y}" : string.Empty;
            int yuzdeGenisligi = yuzde.Length > 0 ? (int)Math.Ceiling(g.MeasureString(yuzde, Tema.KalinNormal).Width) + S(4) : 0;
            string ad = Durum.BaskiAdi.Length > 0 ? Durum.BaskiAdi : Durum.BaskiDurumuMetni;
            g.DrawString(ad, Tema.KalinNormal, koyu, new Rectangle(alan.X, alan.Y + S(10), alan.Width - yuzdeGenisligi, S(22)), Tema.SolOrta);
            if (yuzde.Length > 0)
                g.DrawString(yuzde, Tema.KalinNormal, koyu, new Rectangle(alan.Right - yuzdeGenisligi, alan.Y + S(10), yuzdeGenisligi, S(22)), Tema.SolOrta);

            // İlerleme çubuğu
            var cubuk = new Rectangle(alan.X, alan.Y + S(36), alan.Width, S(8));
            Tema.YuvarlakDoldur(g, Tema.CubukZemini, cubuk, S(4));
            int dolu = (int)Math.Round(cubuk.Width * Math.Clamp(Durum.Yuzde ?? 0, 0, 100) / 100.0);
            if (dolu > 0)
            {
                Color renk = Durum.BaskiDurumu == "PAUSE" ? Tema.Sinirda : Tema.Vurgu;
                Tema.YuvarlakDoldur(g, renk, new Rectangle(cubuk.X, cubuk.Y, Math.Max(dolu, S(8)), cubuk.Height), S(4));
            }

            // Ayrıntı satırı
            var parcalar = new List<string>();
            if (Durum.BaskiDurumu != "RUNNING")
                parcalar.Add(Durum.BaskiDurumuMetni);
            if (Durum.KalanDakika is int kalan && kalan > 0)
            {
                parcalar.Add("Kalan " + SureMetni(kalan));
                parcalar.Add("Bitiş ~" + DateTime.Now.AddMinutes(kalan).ToString("HH:mm", CultureInfo.CurrentCulture));
            }
            if (Durum.Katman is int katman && Durum.ToplamKatman is int toplam && toplam > 0)
                parcalar.Add($"Katman {katman}/{toplam}");
            if (KayitNotu.Length > 0)
                parcalar.Add(KayitNotu);
            g.DrawString(string.Join(" · ", parcalar), Tema.Kucuk, gri, new Rectangle(alan.X, alan.Y + S(48), alan.Width, S(22)), Tema.SolOrta);
        }

        /// <summary>Hata kodunu yazar; yazının sağ kenarını döner.</summary>
        private int HataKoduCiz(Graphics g, Rectangle alan)
        {
            using var kirmizi = new SolidBrush(Tema.Uyari);
            string metin = $"Hata kodu {Durum.HataKodu:X8}";
            g.DrawString(metin, Tema.Kucuk, kirmizi, alan, Tema.SolOrta);
            return Math.Min(alan.Right, alan.X + (int)Math.Ceiling(g.MeasureString(metin, Tema.Kucuk).Width));
        }

        /// <summary>"1 sa 12 dk", "45 dk".</summary>
        public static string SureMetni(int dakika)
        {
            if (dakika < 60)
                return $"{dakika} dk";
            return dakika % 60 == 0 ? $"{dakika / 60} sa" : $"{dakika / 60} sa {dakika % 60} dk";
        }

        private int EtiketCiz(Graphics g, string metin, Color yazi, Color zemin, int x, int y)
        {
            int w = (int)Math.Ceiling(g.MeasureString(metin, Tema.Kucuk).Width) + S(14);
            var r = new Rectangle(x, y, w, S(22));
            Tema.YuvarlakDoldur(g, zemin, r, S(11));
            using var firca = new SolidBrush(yazi);
            g.DrawString(metin, Tema.Kucuk, firca, r, Tema.Ortali);
            return r.Right;
        }

        /// <summary>Sağ-orta bölüm: nozul(lar) ve tabla sıcaklığı.</summary>
        private void SicakliklariCiz(Graphics g, Rectangle alan)
        {
            var satirlar = new List<(string Ad, double Anlik, double Hedef)>();
            bool ciftNozul = Durum.Nozullar.Count > 1;
            foreach (NozulSicakligi n in Durum.Nozullar.Take(2))
                satirlar.Add((ciftNozul ? (n.No == 0 ? "Sağ nozul" : "Sol nozul") : "Nozul", n.Anlik, n.Hedef));
            if (Durum.Tabla is double tabla)
                satirlar.Add(("Tabla", tabla, Durum.TablaHedef ?? 0));
            if (satirlar.Count < 3 && Durum.Hazne is double hazne)
                satirlar.Add(("Hazne", hazne, 0));

            int satirYuksekligi = S(19);
            int y = alan.Y + (alan.Height - satirYuksekligi * satirlar.Count) / 2;
            using var gri = new SolidBrush(Tema.GriYazi);
            using var koyu = new SolidBrush(Tema.KoyuYazi);
            using var sagaYasli = new StringFormat(Tema.SolOrta) { Alignment = StringAlignment.Far };
            foreach ((string ad, double anlik, double hedef) in satirlar)
            {
                var satir = new Rectangle(alan.X, y, alan.Width, satirYuksekligi);
                g.DrawString(ad, Tema.Kucuk, gri, satir, Tema.SolOrta);
                string deger = hedef > 0 ? $"{anlik:0} / {hedef:0} °C" : $"{anlik:0} °C";
                g.DrawString(deger, Tema.Normal, koyu, satir, sagaYasli);
                y += satirYuksekligi;
            }
        }

        private int YuvalarGenisligi(int yuvaSayisi)
        {
            bool araVar = Durum.Yuvalar.Take(yuvaSayisi).Any(y => y.Harici) && Durum.Yuvalar.Take(yuvaSayisi).Any(y => !y.Harici);
            return yuvaSayisi * S(YuvaGenisligi) + (araVar ? S(10) : 0);
        }

        /// <summary>"AMS'den oku" düğmesi: fark varsa sayısı (turuncu), yoksa "Uyuşuyor" (yeşil).</summary>
        private void AmsDugmesiCiz(Graphics g, Rectangle r)
        {
            int fark = YuvaNotlari.Count;
            Tema.YuvarlakDoldur(g, fark > 0 ? Tema.SinirdaAcik : Tema.AcikZemin, r, S(8));
            if (_amsUstunde)
                Tema.YuvarlakCiz(g, Tema.Vurgu, 1f, r, S(8));

            using var koyu = new SolidBrush(Tema.KoyuYazi);
            using var kalin = new Font(Tema.Kucuk, FontStyle.Bold);
            g.DrawString("AMS'den oku", kalin, koyu, new Rectangle(r.X, r.Y + S(5), r.Width, S(18)), Tema.Ortali);
            using var durumRengi = new SolidBrush(fark > 0 ? Tema.Sinirda : Tema.BasariKoyu);
            g.DrawString(fark > 0 ? $"{fark} fark" : "Uyuşuyor", Tema.Kucuk, durumRengi,
                new Rectangle(r.X, r.Y + S(23), r.Width, S(18)), Tema.Ortali);

            _ipucuAlanlari.Add((r, fark > 0
                ? "AMS yuvaları uygulamadaki makaralarla uyuşmuyor. Ayrıntı ve düzeltme için tıkla."
                : "AMS yuvaları uygulamadaki makaralarla uyuşuyor. Ayrıntı için tıkla."));
        }

        /// <summary>Sağ bölüm: her yuva için renk karesi ve altında adı. Kullanılan yuvanın çevresi turuncu.</summary>
        private void YuvalariCiz(Graphics g, Rectangle alan, int yuvaSayisi)
        {
            int x = alan.X;
            int kare = S(24);
            bool oncekiHarici = false;
            using var gri = new SolidBrush(Tema.GriYazi);
            foreach (YaziciYuvasi yuva in Durum.Yuvalar.Take(yuvaSayisi))
            {
                if (yuva.Harici && !oncekiHarici && x > alan.X)
                    x += S(10);
                oncekiHarici = yuva.Harici;

                var hucre = new Rectangle(x, alan.Y, S(YuvaGenisligi), alan.Height);
                var r = new Rectangle(hucre.X + (hucre.Width - kare) / 2, alan.Y + S(14), kare, kare);
                if (yuva.Bos)
                {
                    using var kesikli = new Pen(Tema.CubukZemini, Math.Max(1f, S(1))) { DashStyle = DashStyle.Dash };
                    using var yol = Tema.YuvarlakKose(r, S(6));
                    g.DrawPath(kesikli, yol);
                }
                else
                {
                    Color renk = Tema.RenkCevir(yuva.RenkKodu);
                    Tema.YuvarlakDoldur(g, renk, r, S(6));
                    Tema.YuvarlakCiz(g, Tema.AcikRenkMi(renk) ? Tema.Kenar : Color.FromArgb(40, 0, 0, 0), 1f, r, S(6));
                }
                if (yuva.Kullaniliyor)
                    Tema.YuvarlakCiz(g, Tema.Vurgu, Math.Max(2f, S(2)), Rectangle.Inflate(r, S(3), S(3)), S(8));

                // Uygulamayla uyuşmayan yuvanın köşesinde turuncu nokta
                _yuvaNotlari.TryGetValue(yuva.Konum, out string? not);
                if (not != null)
                {
                    int cap = S(10);
                    var nokta = new Rectangle(r.Right - cap / 2 - S(1), r.Top - cap / 2 + S(1), cap, cap);
                    using (var beyaz = new SolidBrush(Color.White))
                        g.FillEllipse(beyaz, Rectangle.Inflate(nokta, S(2), S(2)));
                    using var turuncu = new SolidBrush(Tema.Sinirda);
                    g.FillEllipse(turuncu, nokta);
                }

                string ad = yuva.Harici ? (yuva.Konum == "EXT2" ? "H2" : "H") : yuva.Ad;
                g.DrawString(ad, Tema.Kucuk, gri, new Rectangle(hucre.X, r.Bottom + S(4), hucre.Width, S(16)), Tema.Ortali);

                _ipucuAlanlari.Add((hucre, YuvaIpucu(yuva) + (not != null ? "\n" + not : string.Empty)));
                x += hucre.Width;
            }
        }

        private static string YuvaIpucu(YaziciYuvasi yuva)
        {
            string ad = yuva.Harici ? yuva.Ad + " makara" : "AMS " + yuva.Ad;
            if (yuva.Bos)
                return ad + " · boş";
            var parcalar = new List<string> { ad, yuva.AltTur.Length > 0 ? yuva.AltTur : yuva.Tur };
            if (yuva.RenkKodu.Length > 0)
                parcalar.Add(yuva.RenkKodu);
            if (yuva.KalanYuzde is int kalan)
                parcalar.Add($"kalan %{kalan}");
            if (yuva.Kullaniliyor)
                parcalar.Add("şu an kullanılıyor");
            return string.Join(" · ", parcalar);
        }
    }
}
