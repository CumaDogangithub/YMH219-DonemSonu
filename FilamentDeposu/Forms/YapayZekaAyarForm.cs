using DevExpress.XtraEditors;
using FilamentDeposu.Services;

namespace FilamentDeposu.Forms
{
    /// <summary>
    /// Yapay zeka ayarları: Gemini API anahtarı ve model. Kayıtlı anahtar pencerede gösterilmez; kullanıcı
    /// yalnızca değiştirmek isterse yenisini yazar.
    /// </summary>
    public partial class YapayZekaAyarForm : XtraForm
    {
        private readonly YapayZekaAyarService _ayarlar;
        private readonly CancellationTokenSource _iptal = new();

        public YapayZekaAyarForm(YapayZekaAyarService ayarlar)
        {
            InitializeComponent();
            _ayarlar = ayarlar;

            IconOptions.Image = Tema.Logo(32);
            btnKaydet.ImageOptions.Image = Tema.Simge(Tema.SimgeOnay, Color.White, S(16));
            cmbModel.Properties.Items.AddRange(GeminiSaglayici.OnerilenModeller.ToArray());
            cmbModel.Text = _ayarlar.Model();
            AnahtarDurumunuYaz();
            FormClosed += (_, _) => _iptal.Cancel();
        }

        private int S(int piksel) => (int)Math.Round(piksel * DeviceDpi / 96f);

        private void AnahtarDurumunuYaz()
        {
            bool kayitli = _ayarlar.AnahtarVar;
            lblAnahtarDurumu.Text = kayitli
                ? "Kayıtlı bir anahtar var. Değiştirmek için yenisini yaz."
                : "Henüz anahtar girilmedi.";
            txtAnahtar.Properties.NullValuePrompt = kayitli ? "Kayıtlı (gösterilmez)" : "Google AI Studio'dan aldığın anahtar";
            btnAnahtariSil.Visible = kayitli;
        }

        /// <summary>Girilenlerde sorun varsa mesajı; yoksa null.</summary>
        private string? GirisHatasi()
        {
            string? hata = YapayZekaAyarService.ModelHatasi(cmbModel.Text);
            if (hata == null && txtAnahtar.Text.Trim().Length > 0)
                hata = YapayZekaAyarService.AnahtarHatasi(txtAnahtar.Text);
            return hata;
        }

        private void TestSonucu(string metin, Color renk)
        {
            lblTest.Appearance.ForeColor = renk;
            lblTest.Text = metin;
        }

        private async void btnTest_Click(object? sender, EventArgs e)
        {
            string? hata = GirisHatasi();
            if (hata != null)
            {
                TestSonucu(hata, Tema.Uyari);
                return;
            }

            btnTest.Enabled = false;
            TestSonucu("Deneniyor…", Tema.GriYazi);
            try
            {
                // Yeni anahtar yazıldıysa o, yazılmadıysa kayıtlı anahtar denenir.
                string yeni = txtAnahtar.Text.Trim();
                IYapayZekaSaglayici saglayici = yeni.Length > 0
                    ? new GeminiSaglayici(yeni, cmbModel.Text)
                    : _ayarlar.SaglayiciOlustur(cmbModel.Text);
                var istek = new YapayZekaIstegi("Yalnızca tek kelimeyle yanıt ver.",
                    new[] { new YapayZekaMesaji(true, "Hazırsan yalnızca \"tamam\" yaz.") });
                await saglayici.YanitlaAsync(istek, _iptal.Token);
                if (!IsDisposed)
                    TestSonucu($"Bağlantı çalışıyor: {saglayici.Ad}.", Tema.BasariKoyu);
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
                // Etikete ilk paragraf sığar; Gemini'nin ayrıntılı mesajı ipucunda.
                TestSonucu(mesaj.Split('\n')[0], Tema.Uyari);
                lblTest.ToolTip = mesaj;
            }
            finally
            {
                if (!IsDisposed)
                    btnTest.Enabled = true;
            }
        }

        private void btnAnahtariSil_Click(object? sender, EventArgs e)
        {
            if (XtraMessageBox.Show(this, "Kayıtlı API anahtarı silinsin mi? Yapay zeka özellikleri yeni bir anahtar girilene kadar çalışmaz.",
                    "Anahtarı sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;
            try
            {
                _ayarlar.AnahtariSil();
                txtAnahtar.Text = string.Empty;
                AnahtarDurumunuYaz();
                TestSonucu("Anahtar silindi.", Tema.GriYazi);
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                XtraMessageBox.Show(this, "Anahtar silinemedi.\n\n" + (ex.InnerException?.Message ?? ex.Message), "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            string? hata = GirisHatasi();
            if (hata != null)
            {
                XtraMessageBox.Show(this, hata, "Yapay zeka ayarları", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _ayarlar.Kaydet(txtAnahtar.Text, cmbModel.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                XtraMessageBox.Show(this, "Ayarlar kaydedilemedi.\n\n" + (ex.InnerException?.Message ?? ex.Message), "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
