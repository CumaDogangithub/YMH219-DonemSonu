using DevExpress.Utils.Drawing;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using FilamentDeposu.Services;

namespace FilamentDeposu.Forms
{
    /// <summary>
    /// Kaydedilen baskıların listesi (PrintJobs). Seçili baskı silinebilir; silinince
    /// o baskıda düşülen gramlar makaralara geri eklenir.
    /// </summary>
    public partial class BaskiGecmisiForm : XtraForm
    {
        private readonly BaskiService _servis;

        /// <summary>Bu pencerede baskı silindiyse true (ana pencere makaraları yeniden okusun).</summary>
        public bool DegisiklikVar { get; private set; }

        private static readonly Font BosFont = new("Segoe UI", 10F);
        private static readonly StringFormat Ortali = new()
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        public BaskiGecmisiForm(BaskiService servis)
        {
            InitializeComponent();
            _servis = servis;
            btnSil.ImageOptions.Image = Tema.Simge(Tema.SimgeSil, Tema.GriYazi, (int)Math.Round(16 * DeviceDpi / 96f));
        }

        private void BaskiGecmisiForm_Load(object sender, EventArgs e) => Yukle();

        private void Yukle()
        {
            try
            {
                gridBaskilar.DataSource = _servis.TumBaskilariGetir();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Baskı geçmişi okunamadı.\n\n" + (ex.InnerException?.Message ?? ex.Message),
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            btnSil.Enabled = gridViewBaskilar.GetFocusedRow() is BaskiSatiri;
        }

        private void gridViewBaskilar_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            btnSil.Enabled = gridViewBaskilar.GetFocusedRow() is BaskiSatiri;
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (gridViewBaskilar.GetFocusedRow() is not BaskiSatiri baski)
                return;

            string soru = $"\"{baski.Model}\" baskısı ({baski.Tarih:dd.MM.yyyy HH:mm}) silinsin mi?\n\n" +
                          $"Bu baskıda düşülen {baski.KullanilanGram:0.##} g makaralara geri eklenecek.";
            if (XtraMessageBox.Show(this, soru, "Baskıyı sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _servis.BaskiSil(baski.Id);
                DegisiklikVar = true;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Baskı silinemedi.\n\n" + (ex.InnerException?.Message ?? ex.Message),
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Yukle();
        }

        private void gridViewBaskilar_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e)
        {
            if (e.Column != colRenk || gridViewBaskilar.GetRow(e.RowHandle) is not BaskiSatiri baski)
                return;

            // Tek makaralı baskıda renk karesi + kod; çok renkli baskıda her makaranın karesi yan yana.
            List<string> kodlar = baski.RenkKodlari.Count > 0 ? baski.RenkKodlari : new List<string> { baski.RenkKodu };
            e.Appearance.FillRectangle(e.Cache, e.Bounds);
            int x = e.Bounds.X + 4;
            foreach (string kod in kodlar)
            {
                if (x + 14 > e.Bounds.Right)
                    break;
                Color renk = Tema.RenkCevir(kod);
                var kutu = new Rectangle(x, e.Bounds.Y + (e.Bounds.Height - 14) / 2, 14, 14);
                e.Cache.FillRoundedRectangle(renk, kutu, new CornerRadius(3));
                if (Tema.AcikRenkMi(renk))
                    e.Cache.DrawRoundedRectangle(Tema.Kenar, 1, kutu, new CornerRadius(3));
                x = kutu.Right + 4;
            }

            if (kodlar.Count == 1)
            {
                var yazi = new Rectangle(x + 2, e.Bounds.Y, Math.Max(0, e.Bounds.Right - x - 2), e.Bounds.Height);
                e.Cache.DrawString(kodlar[0], e.Appearance.Font, Tema.GriYazi, yazi, e.Appearance.GetStringFormat());
            }
            e.Handled = true;
        }

        private void gridViewBaskilar_CustomDrawEmptyForeground(object sender, CustomDrawEventArgs e)
        {
            if (gridViewBaskilar.RowCount > 0)
                return;

            e.Cache.DrawString(
                "Henüz kayıtlı baskı yok.\nAna penceredeki \"Yetecek mi?\" ile baskı kaydedebilirsin; yazıcı bağlantısı kurulunca baskılar kendiliğinden eklenecek.",
                BosFont, Tema.GriYazi, e.Bounds, Ortali);
        }
    }
}
