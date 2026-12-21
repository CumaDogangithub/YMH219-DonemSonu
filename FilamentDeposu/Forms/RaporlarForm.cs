using System.Diagnostics;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using FilamentDeposu.Services;

namespace FilamentDeposu.Forms
{
    /// <summary>
    /// Raporlar: baskı geçmişinden aylık harcanan filament, baskı sonuçları, malzeme ve renk dağılımı,
    /// başarısız baskı oranı. Grafikler DevExpress ChartControl ile kodda oluşturulup tasarımcıdaki panellere konur.
    /// Rapor PDF (<see cref="RaporPdf"/>) ya da Excel (<see cref="RaporExcel"/>) dosyası olarak kaydedilebilir.
    /// </summary>
    public partial class RaporlarForm : XtraForm
    {
        /// <summary>Başarısız baskı oranı bu yüzdeye ulaşınca kartta kırmızı yazılır.</summary>
        private const double UyariOrani = 10;

        // Malzeme grafiğinin renkleri (sırayla); renk grafiğinde makaranın kendi rengi kullanılır.
        private static readonly Color[] Palet =
        {
            Color.FromArgb(249, 115, 22),   // turuncu
            Color.FromArgb(59, 130, 246),   // mavi
            Color.FromArgb(16, 185, 129),   // yeşil
            Color.FromArgb(139, 92, 246),   // mor
            Color.FromArgb(236, 72, 153),   // pembe
            Color.FromArgb(234, 179, 8),    // sarı
            Color.FromArgb(20, 184, 166),   // turkuaz
            Color.FromArgb(156, 163, 175)   // gri ("Diğer")
        };

        private readonly RaporService _servis;
        private readonly OzetKarti _kartHarcanan = new() { Baslik = "Harcanan filament", Simge = "kg", Secilebilir = false, Cursor = Cursors.Default };
        private readonly OzetKarti _kartBaskilar = new() { Baslik = "Baskılar", Simge = Tema.SimgeYazici, Secilebilir = false, Cursor = Cursors.Default };
        private readonly OzetKarti _kartBasarisiz = new() { Baslik = "Başarısız baskı oranı", Simge = Tema.SimgeUyari, Secilebilir = false, Cursor = Cursors.Default };
        private readonly OzetKarti _kartBosa = new() { Baslik = "Boşa giden filament", Simge = Tema.SimgeSil, Secilebilir = false, Cursor = Cursors.Default };
        private readonly ChartControl _grafikAylik = YeniGrafik();
        private readonly ChartControl _grafikSonuclar = YeniGrafik();
        private readonly ChartControl _grafikMalzemeler = YeniGrafik();
        private readonly ChartControl _grafikRenkler = YeniGrafik();
        private bool _yuklendi;
        private BaskiRaporu? _rapor;   // ekrandaki rapor; dışa aktarılan budur

        public RaporlarForm(RaporService servis)
        {
            InitializeComponent();
            IconOptions.Image = Tema.Logo(32);
            _servis = servis;

            OzetKarti[] kartlar = { _kartHarcanan, _kartBaskilar, _kartBasarisiz, _kartBosa };
            for (int i = 0; i < kartlar.Length; i++)
            {
                kartlar[i].Dock = DockStyle.Fill;
                kartlar[i].Margin = new Padding(0, 0, i < kartlar.Length - 1 ? S(12) : 0, 0);
                tlpKartlar.Controls.Add(kartlar[i], i, 0);
            }

            GrafigiYerlestir(pnlAylik, _grafikAylik);
            GrafigiYerlestir(pnlSonuclar, _grafikSonuclar);
            GrafigiYerlestir(pnlMalzemeler, _grafikMalzemeler);
            GrafigiYerlestir(pnlRenkler, _grafikRenkler);

            _grafikAylik.CustomDrawSeriesPoint += SifirEtiketiniGizle;

            btnPdf.ImageOptions.Image = Tema.Simge(Tema.SimgeIndir, Tema.GriYazi, S(16));
            btnExcel.ImageOptions.Image = Tema.Simge(Tema.SimgeIndir, Tema.GriYazi, S(16));
            btnYorumla.ImageOptions.Image = Tema.Simge(Tema.SimgeAsistan, Tema.VurguKoyu, S(16));

            cmbDonem.Properties.Items.AddRange(new object[] { "Son 12 ay", "Tüm zamanlar" });
            cmbDonem.SelectedIndex = 0;
        }

        private int S(int piksel) => (int)Math.Round(piksel * DeviceDpi / 96f);

        private static ChartControl YeniGrafik()
        {
            var grafik = new ChartControl { Dock = DockStyle.Fill, BackColor = Color.White };
            grafik.BorderOptions.Visibility = DefaultBoolean.False;
            grafik.Legend.Visibility = DefaultBoolean.False;
            grafik.EmptyChartText.Text = "Bu dönemde baskı yok";
            grafik.EmptyChartText.TextColor = Tema.GriYazi;
            grafik.EmptyChartText.Font = Tema.Normal;
            return grafik;
        }

        private static void GrafigiYerlestir(PanelControl panel, ChartControl grafik)
        {
            panel.Controls.Add(grafik);
            grafik.BringToFront();   // başlık üstte kalsın, grafik kalan alanı doldursun
        }

        /// <summary>Aylık grafikte değeri 0 olan ayların sütun üstüne "0 g" yazılmasın.</summary>
        private static void SifirEtiketiniGizle(object? sender, CustomDrawSeriesPointEventArgs e)
        {
            if (e.SeriesPoint.Values.Length > 0 && e.SeriesPoint.Values[0] <= 0)
                e.LabelText = string.Empty;
        }

        private void RaporlarForm_Load(object sender, EventArgs e)
        {
            _yuklendi = true;
            Yukle();
        }

        private void cmbDonem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_yuklendi)
                Yukle();
        }

        private RaporDonemi SeciliDonem => cmbDonem.SelectedIndex == 1 ? RaporDonemi.TumZamanlar : RaporDonemi.Son12Ay;

        private void Yukle()
        {
            BaskiRaporu rapor;
            try
            {
                rapor = _servis.RaporOlustur(SeciliDonem);
            }
            catch (Exception ex)
            {
                _rapor = null;
                btnPdf.Enabled = btnExcel.Enabled = false;
                Hata("Raporlar hazırlanamadı", ex);
                return;
            }

            _rapor = rapor;
            btnPdf.Enabled = btnExcel.Enabled = true;
            KartlariDoldur(rapor);
            GrafikleriDoldur(rapor, _grafikAylik, _grafikSonuclar, _grafikMalzemeler, _grafikRenkler);
        }

        private static void GrafikleriDoldur(BaskiRaporu rapor, ChartControl aylik, ChartControl sonuclar,
                                             ChartControl malzemeler, ChartControl renkler)
        {
            AylikGrafigiDoldur(aylik, rapor);
            HalkaGrafigiDoldur(sonuclar,
                rapor.Sonuclar.Select(s => (s.Ad, (double)s.Adet, SonucRengi(s.Durum))).ToList(),
                $"{rapor.Sonuclar.Sum(s => s.Adet)} baskı",
                "{A}: {V} baskı ({VP:P0})");
            HalkaGrafigiDoldur(malzemeler,
                rapor.Malzemeler.Select((d, i) => (d.Ad, d.Gram, d.Ad == RaporService.Diger ? Palet[^1] : Palet[i % (Palet.Length - 1)])).ToList(),
                GramYazisi(rapor.Malzemeler.Sum(d => d.Gram)),
                "{A}: {V:0.#} g ({VP:P0})");
            HalkaGrafigiDoldur(renkler,
                rapor.Renkler.Select(d => (d.Ad, d.Gram, Tema.RenkCevir(d.RenkKodu))).ToList(),
                GramYazisi(rapor.Renkler.Sum(d => d.Gram)),
                "{A}: {V:0.#} g ({VP:P0})");
        }

        private void KartlariDoldur(BaskiRaporu rapor)
        {
            _kartHarcanan.Deger = GramYazisi(rapor.ToplamGram);
            _kartHarcanan.Aciklama = $"{rapor.BaskiSayisi} baskıda";

            _kartBaskilar.Deger = rapor.BaskiSayisi.ToString();
            _kartBaskilar.Aciklama = rapor.SurenSayisi > 0
                ? $"{rapor.TamamlananSayisi} tamamlandı · {rapor.SurenSayisi} sürüyor"
                : $"{rapor.TamamlananSayisi} tamamlandı";

            _kartBasarisiz.Deger = rapor.BasarisizOrani is double oran ? $"%{oran:0.#}" : "—";
            _kartBasarisiz.Aciklama = $"{rapor.BasarisizSayisi} başarısız · {rapor.IptalSayisi} iptal";
            _kartBasarisiz.Uyari = rapor.BasarisizOrani >= UyariOrani;

            _kartBosa.Deger = GramYazisi(rapor.BosaGidenGram);
            _kartBosa.Aciklama = "başarısız ve iptal baskılarda";
        }

        /// <summary>Aylık harcanan gram: her ay bir sütun. Hiç harcama yoksa grafik boş yazısını gösterir.</summary>
        private static void AylikGrafigiDoldur(ChartControl grafik, BaskiRaporu rapor)
        {
            grafik.Series.Clear();
            if (rapor.Aylik.All(a => a.Gram <= 0))
                return;

            // Ay adları tarih olarak okunmasın (DevExpress "Ara 2026"yı tarihe çevirip sütunları inceltiyor); her ay bir sütun.
            var seri = new Series("Harcanan", ViewType.Bar) { ArgumentScaleType = ScaleType.Qualitative };
            foreach (AylikHarcama ay in rapor.Aylik)
                seri.Points.Add(new SeriesPoint(ay.Etiket.Replace(' ', '\n'), ay.Gram));   // "Ara" alt satırda "2026"

            var gorunum = (SideBySideBarSeriesView)seri.View;
            gorunum.Color = Tema.Vurgu;
            gorunum.FillStyle.FillMode = FillMode.Solid;
            gorunum.BarWidth = 0.6;

            seri.LabelsVisibility = DefaultBoolean.True;
            seri.Label.TextPattern = "{V:0.#} g";
            seri.Label.TextColor = Tema.KoyuYazi;
            seri.Label.Font = Tema.Kucuk;
            seri.Label.BackColor = Color.Transparent;
            seri.Label.Border.Visibility = DefaultBoolean.False;
            seri.Label.LineVisibility = DefaultBoolean.False;
            ((BarSeriesLabel)seri.Label).ShowForZeroValues = false;
            ((BarSeriesLabel)seri.Label).Position = BarSeriesLabelPosition.Top;
            grafik.Series.Add(seri);

            if (grafik.Diagram is XYDiagram diyagram)
            {
                diyagram.DefaultPane.BorderVisible = false;
                // Eksenler açıkça görünür: yoksa DevExpress grafik küçülünce (PDF'teki kutu gibi) ay adlarını gizliyor
                diyagram.AxisX.Visibility = DefaultBoolean.True;
                diyagram.AxisX.Color = Tema.Kenar;
                diyagram.AxisX.Tickmarks.Visible = false;
                diyagram.AxisX.Tickmarks.MinorVisible = false;
                diyagram.AxisX.Label.TextColor = Tema.GriYazi;
                diyagram.AxisX.Label.Font = Tema.Kucuk;
                // En fazla 12 ayda her ayın adı yazılsın; daha uzun dönemde DevExpress aralığı kendisi seçer.
                bool herAy = rapor.Aylik.Count <= 12;
                diyagram.AxisX.QualitativeScaleOptions.AutoGrid = !herAy;
                if (herAy)
                    diyagram.AxisX.QualitativeScaleOptions.GridSpacing = 1;
                diyagram.AxisX.Label.ResolveOverlappingOptions.AllowHide = !herAy;
                diyagram.AxisY.Visibility = DefaultBoolean.True;
                diyagram.AxisY.Color = Color.Transparent;
                diyagram.AxisY.Tickmarks.Visible = false;
                diyagram.AxisY.Tickmarks.MinorVisible = false;
                diyagram.AxisY.GridLines.Color = Tema.Kenar;
                diyagram.AxisY.Label.TextPattern = "{V:0} g";
                diyagram.AxisY.Label.TextColor = Tema.GriYazi;
                diyagram.AxisY.Label.Font = Tema.Kucuk;
            }
        }

        /// <summary>
        /// Halka grafiği: dilimler kendi renkleriyle, ortada toplam, sağda açıklama (ad, değer, yüzde).
        /// Dilim yoksa grafik boş yazısını gösterir.
        /// </summary>
        private static void HalkaGrafigiDoldur(ChartControl grafik, List<(string Ad, double Deger, Color Renk)> dilimler,
                                               string toplam, string aciklamaKalibi)
        {
            grafik.Series.Clear();
            dilimler = dilimler.Where(d => d.Deger > 0).ToList();
            grafik.Legend.Visibility = dilimler.Count > 0 ? DefaultBoolean.True : DefaultBoolean.False;
            if (dilimler.Count == 0)
                return;

            var seri = new Series("Dağılım", ViewType.Doughnut);
            foreach (var (ad, deger, renk) in dilimler)
                seri.Points.Add(new SeriesPoint(ad, deger) { Color = renk });

            var gorunum = (DoughnutSeriesView)seri.View;
            gorunum.HoleRadiusPercent = 58;
            gorunum.FillStyle.FillMode = FillMode.Solid;
            gorunum.Border.Visibility = DefaultBoolean.True;
            gorunum.Border.Color = Tema.Kenar;   // beyaz dilim de görünsün
            gorunum.TotalLabel.Visible = true;
            gorunum.TotalLabel.TextPattern = toplam;
            gorunum.TotalLabel.TextColor = Tema.KoyuYazi;
            gorunum.TotalLabel.Font = Tema.KalinNormal;

            seri.LabelsVisibility = DefaultBoolean.False;
            seri.LegendTextPattern = aciklamaKalibi;
            grafik.Series.Add(seri);

            grafik.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.RightOutside;
            grafik.Legend.AlignmentVertical = LegendAlignmentVertical.Center;
            grafik.Legend.Border.Visibility = DefaultBoolean.False;
            grafik.Legend.BackColor = Color.Transparent;
            grafik.Legend.Font = Tema.Normal;
            grafik.Legend.TextColor = Tema.KoyuYazi;
        }

        /// <summary>Ekrandaki dönemin raporunu yapay zekaya yorumlatır (sayılar <see cref="VeriOzeti.Rapor"/> ile gönderilir).</summary>
        private void btnYorumla_Click(object? sender, EventArgs e)
        {
            if (_rapor == null)
                return;
            using var pencere = new YapayZekaYanitForm(new RaporYorumuGorevi(_rapor),
                () => new YapayZekaAyarService().SaglayiciOlustur());
            pencere.ShowDialog(this);
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            if (_rapor is not BaskiRaporu rapor || DosyaSec("PDF dosyası (*.pdf)|*.pdf", "pdf") is not string dosya)
                return;

            var grafikler = new List<(string Baslik, ChartControl Grafik)>();
            try
            {
                Cursor = Cursors.WaitCursor;
                grafikler = BaskiIcinGrafikler(rapor);
                RaporPdf.Kaydet(dosya, rapor.DonemMetni, new[] { _kartHarcanan, _kartBaskilar, _kartBasarisiz, _kartBosa },
                                lblNot.Text, grafikler, DeviceDpi / 96f);
            }
            catch (Exception ex)
            {
                Hata("PDF dosyası oluşturulamadı", ex);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
                foreach (var (_, grafik) in grafikler)
                    grafik.Dispose();
            }
            AcilsinMi(dosya, "PDF'e aktarıldı");
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            if (_rapor is not BaskiRaporu rapor || DosyaSec("Excel dosyası (*.xlsx)|*.xlsx", "xlsx") is not string dosya)
                return;

            try
            {
                RaporExcel.Kaydet(rapor, dosya);
            }
            catch (Exception ex)
            {
                Hata("Excel dosyası oluşturulamadı", ex);
                return;
            }
            AcilsinMi(dosya, "Excel'e aktarıldı");
        }

        /// <summary>
        /// PDF'e basılacak grafikler: penceredekiler pencerenin boyutuna göre değiştiği için aynı verilerle
        /// yenileri oluşturulur; boyutlarını <see cref="RaporPdf"/> sayfadaki kutularına göre verir.
        /// Kağıttaki kutular penceredekilerden küçük olduğu için yazılar sığacak şekilde ayarlanır.
        /// Kullanan Dispose etmeli.
        /// </summary>
        private List<(string Baslik, ChartControl Grafik)> BaskiIcinGrafikler(BaskiRaporu rapor)
        {
            ChartControl aylik = YeniGrafik(), sonuclar = YeniGrafik(), malzemeler = YeniGrafik(), renkler = YeniGrafik();
            aylik.CustomDrawSeriesPoint += SifirEtiketiniGizle;
            GrafikleriDoldur(rapor, aylik, sonuclar, malzemeler, renkler);

            // Sütunların üstündeki sayılar yan yana sığsın: "144,5 g" yerine "144,5" (birim dikey eksende yazıyor)
            if (aylik.Series.Count > 0)
                aylik.Series[0].Label.TextPattern = "{V:0.#}";

            // Ay adları tek sırada kalsın: sığdıkları halde DevExpress kutu dar diye iki sıraya bölüyor ya da eğiyor
            if (aylik.Diagram is XYDiagram diyagram)
            {
                diyagram.AxisX.Label.ResolveOverlappingOptions.AllowStagger = false;
                diyagram.AxisX.Label.ResolveOverlappingOptions.AllowRotate = false;
            }

            foreach (ChartControl halka in new[] { sonuclar, malzemeler, renkler })
                halka.Legend.Font = Tema.Kucuk;

            // "Baskı sonuçları" kutusu dar: açıklama grafiğin sağına değil altına
            sonuclar.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            sonuclar.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;

            return new()
            {
                (lblAylik.Text, aylik),
                (lblSonuclar.Text, sonuclar),
                (lblMalzemeler.Text, malzemeler),
                (lblRenkler.Text, renkler)
            };
        }

        /// <summary>Kaydetme penceresi; vazgeçilirse null.</summary>
        private string? DosyaSec(string filtre, string uzanti)
        {
            using var kaydet = new SaveFileDialog
            {
                Filter = filtre,
                FileName = $"filament_raporu_{DateTime.Now:yyyy-MM-dd}.{uzanti}"
            };
            return kaydet.ShowDialog(this) == DialogResult.OK ? kaydet.FileName : null;
        }

        private void AcilsinMi(string dosya, string baslik)
        {
            if (XtraMessageBox.Show(this, $"Rapor kaydedildi:\n{dosya}\n\nDosya açılsın mı?", baslik,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
                return;
            try
            {
                Process.Start(new ProcessStartInfo(dosya) { UseShellExecute = true });
            }
            catch (Exception ex)   // bilgisayarda bu dosyayı açan program yoksa
            {
                Hata("Dosya açılamadı", ex);
            }
        }

        private void Hata(string baslik, Exception ex)
        {
            XtraMessageBox.Show(this, $"{baslik}.\n\n{ex.InnerException?.Message ?? ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static Color SonucRengi(string durum) => durum switch
        {
            Models.PrintJob.Tamamlandi => Tema.Basari,
            Models.PrintJob.Basarisiz => Tema.Uyari,
            Models.PrintJob.IptalEdildi => Color.FromArgb(245, 158, 11),
            _ => Color.FromArgb(209, 213, 219)
        };

        /// <summary>"7,48 kg" ya da "640 g".</summary>
        private static string GramYazisi(double gram) => gram >= 1000 ? $"{gram / 1000:0.0#} kg" : $"{gram:0.#} g";
    }
}
