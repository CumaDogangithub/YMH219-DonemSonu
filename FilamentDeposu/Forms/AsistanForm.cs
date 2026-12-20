using DevExpress.XtraEditors;
using FilamentDeposu.Services;

namespace FilamentDeposu.Forms
{
    /// <summary>
    /// Asistan: kullanıcı makaraları ve baskılarıyla ilgili soru sorar, yanıtı yapay zeka verir. Her soruda
    /// güncel veri özeti (bkz. <see cref="VeriOzeti"/>) soruyla birlikte gönderilir; asistan veriyi değiştirmez.
    /// </summary>
    public partial class AsistanForm : XtraForm
    {
        private const string Karsilama =
            "Asistan: Merhaba! Makaraların, baskı geçmişin ve filament harcaman hakkında soru sorabilirsin.";

        private readonly SpoolService _makaralar;
        private readonly BaskiService _baskilar;
        private readonly RaporService _raporlar;
        private readonly Func<IYapayZekaSaglayici> _saglayici;
        private readonly List<YapayZekaMesaji> _gecmis = new();
        private readonly CancellationTokenSource _iptal = new();
        private bool _bekliyor;

        /// <param name="saglayici">Sağlayıcıyı kayıtlı ayarlardan kurar; anahtar yoksa hata fırlatır.</param>
        public AsistanForm(SpoolService makaralar, BaskiService baskilar, RaporService raporlar, Func<IYapayZekaSaglayici> saglayici)
        {
            InitializeComponent();
            _makaralar = makaralar;
            _baskilar = baskilar;
            _raporlar = raporlar;
            _saglayici = saglayici;

            IconOptions.Image = Tema.Logo(32);
            btnSor.ImageOptions.Image = Tema.Simge(Tema.SimgeGonder, Color.White, S(16));
            foreach (SimpleButton ornek in new[] { btnOrnek1, btnOrnek2, btnOrnek3 })
                ornek.Click += async (gonderen, _) => await SorAsync(((SimpleButton)gonderen!).Text);

            memoKonusma.Text = Karsilama;
            ActiveControl = txtSoru;
            FormClosed += (_, _) => _iptal.Cancel();   // pencere kapanırsa bekleyen istek bırakılır
        }

        private int S(int piksel) => (int)Math.Round(piksel * DeviceDpi / 96f);

        private async void btnSor_Click(object? sender, EventArgs e) => await SorAsync(txtSoru.Text);

        private async Task SorAsync(string soru)
        {
            if (_bekliyor)
                return;
            string? hata = AsistanGorevi.SoruHatasi(soru);
            if (hata != null)
            {
                lblDurum.Text = hata;
                txtSoru.Focus();
                return;
            }

            soru = soru.Trim();
            KonusmayaEkle("Sen", soru);
            txtSoru.Text = string.Empty;
            Bekle(true, "Yanıt bekleniyor…");
            try
            {
                IYapayZekaSaglayici saglayici = _saglayici();
                string veriler = VeriOzeti.Hepsi(_makaralar.AktifMakaralariGetir(), _baskilar.TumBaskilariGetir(),
                    _raporlar.RaporOlustur(RaporDonemi.Son12Ay), DateTime.Now);
                string yanit = await new AsistanGorevi(soru, veriler, _gecmis).CalistirAsync(saglayici, _iptal.Token);
                if (IsDisposed)
                    return;

                _gecmis.Add(new YapayZekaMesaji(true, soru));
                _gecmis.Add(new YapayZekaMesaji(false, yanit));
                KonusmayaEkle("Asistan", yanit);
                Bekle(false, saglayici.Ad + " · yapay zeka yanılabilir");
            }
            catch (OperationCanceledException)
            {
                // pencere kapatıldı
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                if (IsDisposed)
                    return;
                string mesaj = ex is YapayZekaHatasi ? ex.Message : ex.InnerException?.Message ?? ex.Message;
                KonusmayaEkle("Asistan", "Yanıt veremedim. " + mesaj);
                Bekle(false, "Yanıt alınamadı");
            }
        }

        private void KonusmayaEkle(string kim, string metin)
        {
            memoKonusma.Text += $"{Environment.NewLine}{Environment.NewLine}{kim}: {metin.Replace("\n", Environment.NewLine)}";
            memoKonusma.SelectionStart = memoKonusma.Text.Length;
            memoKonusma.ScrollToCaret();
        }

        private void Bekle(bool bekliyor, string durum)
        {
            _bekliyor = bekliyor;
            foreach (Control kontrol in new Control[] { txtSoru, btnSor, btnOrnek1, btnOrnek2, btnOrnek3, btnYeniSohbet })
                kontrol.Enabled = !bekliyor;
            lblDurum.Text = durum;
            if (!bekliyor)
                txtSoru.Focus();
        }

        private void btnYeniSohbet_Click(object? sender, EventArgs e)
        {
            _gecmis.Clear();
            memoKonusma.Text = Karsilama;
            lblDurum.Text = string.Empty;
            txtSoru.Focus();
        }
    }
}
