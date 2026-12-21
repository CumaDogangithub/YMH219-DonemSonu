using DevExpress.XtraEditors;
using FilamentDeposu.Services;

namespace FilamentDeposu.Forms
{
    /// <summary>
    /// Tek seferlik bir yapay zeka işinin (rapor yorumu, makara önerisi) yanıtını gösterir. Hangi iş olduğunu
    /// bilmez: <see cref="YapayZekaGorevi"/> türünden ne verilirse onu çalıştırır.
    /// </summary>
    public partial class YapayZekaYanitForm : XtraForm
    {
        private readonly YapayZekaGorevi _gorev;
        private readonly Func<IYapayZekaSaglayici> _saglayici;
        private readonly CancellationTokenSource _iptal = new();

        /// <param name="saglayici">Sağlayıcıyı kayıtlı ayarlardan kurar; anahtar yoksa hata fırlatır.</param>
        public YapayZekaYanitForm(YapayZekaGorevi gorev, Func<IYapayZekaSaglayici> saglayici)
        {
            InitializeComponent();
            _gorev = gorev;
            _saglayici = saglayici;

            Text = gorev.Ad;
            lblBaslik.Text = gorev.Ad;
            IconOptions.Image = Tema.Logo(32);
            btnKopyala.ImageOptions.Image = Tema.Simge(Tema.SimgeKopyala, Tema.GriYazi, S(16));
            ActiveControl = btnKapat;

            Shown += async (_, _) => await CalistirAsync();
            FormClosed += (_, _) => _iptal.Cancel();   // pencere kapanırsa bekleyen istek bırakılır
        }

        private int S(int piksel) => (int)Math.Round(piksel * DeviceDpi / 96f);

        private async Task CalistirAsync()
        {
            btnKopyala.Enabled = false;
            memoYanit.Text = string.Empty;
            try
            {
                IYapayZekaSaglayici saglayici = _saglayici();
                lblAciklama.Text = $"{saglayici.Ad} yanıtlıyor…";
                string yanit = await _gorev.CalistirAsync(saglayici, _iptal.Token);
                if (IsDisposed)
                    return;
                lblAciklama.Text = $"{saglayici.Ad} yanıtı";
                memoYanit.Text = yanit.Replace("\n", Environment.NewLine);
                btnKopyala.Enabled = true;
            }
            catch (OperationCanceledException)
            {
                // pencere kapatıldı
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                if (IsDisposed)
                    return;
                lblAciklama.Text = "Yanıt alınamadı";
                string mesaj = ex is YapayZekaHatasi ? ex.Message : ex.InnerException?.Message ?? ex.Message;
                memoYanit.Text = mesaj.Replace("\n", Environment.NewLine);
            }
        }

        private void btnKopyala_Click(object? sender, EventArgs e)
        {
            if (memoYanit.Text.Length > 0)
                Clipboard.SetText(memoYanit.Text);
        }
    }
}
