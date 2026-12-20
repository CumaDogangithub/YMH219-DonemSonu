using DevExpress.XtraEditors;
using FilamentDeposu.Models;
using FilamentDeposu.Services;

namespace FilamentDeposu.Forms
{
    /// <summary>
    /// Uygulama ayarları: "Yetecek mi?" güvenlik payı, Windows açılınca başlatma ve yazıcı bağlantısı
    /// (IP, seri numarası, erişim kodu); yedekleme penceresi de buradan açılır. Yazıcı servisi verilmezse
    /// ("Yetecek mi?" penceresinden açılınca) yazıcı bölümü ve yedekleme düğmesi gizlenir.
    /// </summary>
    public partial class AyarlarForm : XtraForm
    {
        private readonly AyarService _ayarlar;
        private readonly YaziciAyarService? _yaziciAyarlari;
        private readonly WindowsBaslangici _baslangic = new();
        private bool _baslangicAcikti;   // pencere açılırken; yalnızca değiştirilirse kayıt defterine yazılır
        private CancellationTokenSource? _testIptal;

        /// <summary>Yedekleme penceresinde bir yedek geri yüklendi: ana pencere verileri yeniden okumalı.</summary>
        public bool GeriYuklendi { get; private set; }

        public AyarlarForm(AyarService ayarlar, YaziciAyarService? yaziciAyarlari = null)
        {
            InitializeComponent();
            _ayarlar = ayarlar;
            _yaziciAyarlari = yaziciAyarlari;
            spnPay.Properties.MaxValue = (decimal)AyarService.EnFazlaGuvenlikPayi;

            if (_yaziciAyarlari == null)
                YaziciBolumunuGizle();

            try
            {
                spnPay.Value = (decimal)Math.Round(_ayarlar.GuvenlikPayi());
                _baslangicAcikti = _baslangic.AcikMi();
                chkWindowsBaslat.Checked = _baslangicAcikti;
                if (_yaziciAyarlari != null)
                    YaziciAyarlariniGoster(_yaziciAyarlari.Getir());
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Ayarlar okunamadı.\n\n" + (ex.InnerException?.Message ?? ex.Message),
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void YaziciBolumunuGizle()
        {
            int fark = pnlYazici.Bottom - pnlUygulama.Bottom;
            pnlYazici.Visible = false;
            btnYedekleme.Visible = false;
            btnYapayZeka.Visible = false;
            btnVazgec.Top -= fark;
            btnKaydet.Top -= fark;
            ClientSize = new Size(ClientSize.Width, ClientSize.Height - fark);
        }

        private void YaziciAyarlariniGoster(YaziciAyarlari ayarlar)
        {
            txtIp.Text = ayarlar.IpAdresi;
            txtSeri.Text = ayarlar.SeriNo;
            txtKod.Text = ayarlar.ErisimKodu;
            if (ayarlar.ErisimKoduOkunamadi)
                SonucGoster("Kayıtlı erişim kodu bu Windows kullanıcısında çözülemedi; kodu yeniden gir.", Tema.Uyari);
        }

        private YaziciAyarlari FormdakiYaziciAyarlari() => new()
        {
            IpAdresi = txtIp.Text,
            SeriNo = txtSeri.Text,
            ErisimKodu = txtKod.Text
        };

        private void SonucGoster(string metin, Color renk)
        {
            if (IsDisposed)
                return;
            lblYaziciSonuc.Appearance.ForeColor = renk;
            lblYaziciSonuc.Appearance.Options.UseForeColor = true;
            lblYaziciSonuc.Text = metin;
        }

        // ---------------------------------------------------------------
        // Bağlantıyı test et: kaydetmeden bağlanır, ilk durum raporunu bekler
        // ---------------------------------------------------------------

        private async void btnTestEt_Click(object? sender, EventArgs e)
        {
            YaziciAyarlari ayarlar = YaziciAyarService.Duzenle(FormdakiYaziciAyarlari());
            string? hata = YaziciAyarService.DogrulamaHatasi(ayarlar);
            if (hata != null || !ayarlar.Tamam)
            {
                SonucGoster(hata ?? "Test için IP adresi, seri numarası ve erişim kodunu gir.", Tema.Uyari);
                return;
            }

            _testIptal?.Cancel();
            var iptal = new CancellationTokenSource();
            _testIptal = iptal;
            btnTestEt.Enabled = false;
            SonucGoster($"{ayarlar.IpAdresi} adresindeki yazıcıya bağlanılıyor…", Tema.GriYazi);
            try
            {
                YaziciDurumu durum = await YaziciBaglantisi.TestEtAsync(ayarlar, TimeSpan.FromSeconds(10), iptal.Token);
                SonucGoster(BasariMetni(durum), Tema.BasariKoyu);
            }
            catch (OperationCanceledException)
            {
                // Pencere kapatıldı.
            }
            catch (YaziciBaglantiHatasi ex)
            {
                SonucGoster(ex.Message, Tema.Uyari);
            }
            catch (Exception ex)
            {
                SonucGoster("Bağlantı denenemedi: " + ex.Message, Tema.Uyari);
            }
            finally
            {
                if (!IsDisposed)
                    btnTestEt.Enabled = true;
            }
        }

        private static string BasariMetni(YaziciDurumu durum)
        {
            string baski = durum.BaskiSuruyor && durum.BaskiAdi.Length > 0
                ? $"{durum.BaskiDurumuMetni} ({durum.BaskiAdi}, %{durum.Yuzde ?? 0})"
                : durum.BaskiDurumuMetni;
            int amsDolu = durum.Yuvalar.Count(y => !y.Harici && !y.Bos);
            int amsToplam = durum.Yuvalar.Count(y => !y.Harici);
            string ams = amsToplam > 0 ? $" · AMS'de {amsDolu}/{amsToplam} yuva dolu" : string.Empty;
            return $"Bağlantı başarılı. Yazıcı: {baski}{ams}. Kaydet'e basınca uygulama bu yazıcıyı izlemeye başlar.";
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _testIptal?.Cancel();
            base.OnFormClosed(e);
        }

        // ---------------------------------------------------------------
        // Yedekleme
        // ---------------------------------------------------------------

        private void btnYedekleme_Click(object? sender, EventArgs e)
        {
            using var pencere = new YedeklemeForm();
            pencere.ShowDialog(this);
            if (!pencere.GeriYuklendi)
                return;

            // Bu penceredeki değerler geri yüklemeden önceki ayarlar; kaydedilmeden kapanır.
            GeriYuklendi = true;
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // ---------------------------------------------------------------
        // Yapay zeka
        // ---------------------------------------------------------------

        /// <summary>Gemini API anahtarı ve model; kendi penceresinde kaydedilir (bu penceredeki "Kaydet"i beklemez).</summary>
        private void btnYapayZeka_Click(object? sender, EventArgs e)
        {
            using var pencere = new YapayZekaAyarForm(new YapayZekaAyarService());
            pencere.ShowDialog(this);
        }

        // ---------------------------------------------------------------
        // Kaydet
        // ---------------------------------------------------------------

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            // Önce doğrula: yazıcı ayarı hatalıysa hiçbir şey kaydedilmesin.
            YaziciAyarlari? yazici = _yaziciAyarlari != null ? FormdakiYaziciAyarlari() : null;
            if (yazici != null && YaziciAyarService.DogrulamaHatasi(yazici) is string hata)
            {
                SonucGoster(hata, Tema.Uyari);
                XtraMessageBox.Show(this, hata, "Yazıcı ayarı kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _ayarlar.GuvenlikPayiniKaydet((double)spnPay.Value);
                if (chkWindowsBaslat.Checked != _baslangicAcikti)
                {
                    _baslangic.Ayarla(chkWindowsBaslat.Checked);
                    _baslangicAcikti = chkWindowsBaslat.Checked;
                }
                if (yazici != null)
                    _yaziciAyarlari!.Kaydet(yazici);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Ayar kaydedilemedi.\n\n" + (ex.InnerException?.Message ?? ex.Message),
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
