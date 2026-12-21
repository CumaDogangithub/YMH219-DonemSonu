using System.Diagnostics;
using DevExpress.XtraEditors;
using FilamentDeposu.Services;

namespace FilamentDeposu.Forms
{
    /// <summary>
    /// Yedekleme penceresi (Ayarlar'dan açılır): verilerin durduğu klasörü gösterir, veritabanının yedeğini alır
    /// ve yedekten geri yükler. Geri yüklendiyse <see cref="GeriYuklendi"/> true olur; ana pencere verileri yeniden okur.
    /// </summary>
    public partial class YedeklemeForm : XtraForm
    {
        private const string DosyaSuzgeci = "Filament Deposu yedeği (*.db)|*.db";

        public YedeklemeForm()
        {
            InitializeComponent();
            txtKlasor.Text = VeriKlasoru.Yol;
            btnKlasoruAc.ImageOptions.Image = Tema.Simge(Tema.SimgeDisAc, Tema.GriYazi, S(16));
            btnYedekAl.ImageOptions.Image = Tema.Simge(Tema.SimgeIndir, Tema.GriYazi, S(16));
            btnGeriYukle.ImageOptions.Image = Tema.Simge(Tema.SimgeGecmis, Tema.GriYazi, S(16));
            ActiveControl = btnKapat;   // pencere, klasör yolu seçili (mavi) hâlde açılmasın
        }

        /// <summary>Bu pencerede bir yedek geri yüklendi (veritabanının içeriği değişti).</summary>
        public bool GeriYuklendi { get; private set; }

        private int S(int piksel) => (int)Math.Round(piksel * DeviceDpi / 96f);

        private void btnKlasoruAc_Click(object? sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo(VeriKlasoru.Yol) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                Hata("Klasör açılamadı", ex.Message);
            }
        }

        private void btnYedekAl_Click(object? sender, EventArgs e)
        {
            using var kaydet = new SaveFileDialog
            {
                Title = "Yedeği kaydet",
                Filter = DosyaSuzgeci,
                FileName = Yedekleme.OnerilenAd(),
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };
            if (kaydet.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                YedekOzeti ozet = Yedekleme.YedekAl(kaydet.FileName);
                XtraMessageBox.Show(this, $"Yedek alındı ({Icerik(ozet)}):\n{kaydet.FileName}", "Yedek alındı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (YedeklemeHatasi ex)
            {
                Hata("Yedek alınamadı", ex.Message);
            }
        }

        private void btnGeriYukle_Click(object? sender, EventArgs e)
        {
            using var ac = new OpenFileDialog
            {
                Title = "Geri yüklenecek yedeği seç",
                Filter = DosyaSuzgeci + "|Tüm dosyalar (*.*)|*.*",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };
            if (ac.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                YedekOzeti yedek = Yedekleme.Incele(ac.FileName);
                DialogResult cevap = XtraMessageBox.Show(this,
                    $"Seçilen yedekte {Icerik(yedek)} var.\n\n" +
                    "Şimdiki makaralar, baskı geçmişi ve ayarlar silinip yerine bu yedektekiler gelecek. " +
                    $"Şimdiki veriler önce veri klasöründeki \"{Yedekleme.OncekiVerilerAdi}\" dosyasına kopyalanır.\n\n" +
                    "Geri yüklensin mi?",
                    "Yedekten geri yükle", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (cevap != DialogResult.Yes)
                    return;

                Cursor = Cursors.WaitCursor;
                Yedekleme.GeriYukle(ac.FileName);
            }
            catch (YedeklemeHatasi ex)
            {
                Hata("Yedek geri yüklenemedi", ex.Message);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            GeriYuklendi = true;
            XtraMessageBox.Show(this, "Yedek geri yüklendi.", "Yedekten geri yükle", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private static string Icerik(YedekOzeti ozet) => $"{ozet.MakaraSayisi} makara, {ozet.BaskiSayisi} baskı";

        private void Hata(string baslik, string mesaj)
        {
            XtraMessageBox.Show(this, mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
