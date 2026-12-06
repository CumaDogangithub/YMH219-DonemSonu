using DevExpress.XtraEditors;
using FilamentDeposu.Services;

namespace FilamentDeposu.Forms
{
    /// <summary>Uygulama ayarları. Şimdilik "Yetecek mi?" güvenlik payı; yazıcı bağlantısı Aşama 5'te eklenecek.</summary>
    public partial class AyarlarForm : XtraForm
    {
        private readonly AyarService _ayarlar;

        public AyarlarForm(AyarService ayarlar)
        {
            InitializeComponent();
            _ayarlar = ayarlar;
            spnPay.Properties.MaxValue = (decimal)AyarService.EnFazlaGuvenlikPayi;

            try
            {
                spnPay.Value = (decimal)Math.Round(_ayarlar.GuvenlikPayi());
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Ayarlar okunamadı.\n\n" + (ex.InnerException?.Message ?? ex.Message),
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            try
            {
                _ayarlar.GuvenlikPayiniKaydet((double)spnPay.Value);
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
