using DevExpress.Utils.Drawing;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using FilamentDeposu.Services;

namespace FilamentDeposu.Forms
{
    /// <summary>
    /// Kaydedilen baskıların listesi (PrintJobs).
    /// Yazıcı bağlantısı eklenince gönderilen baskılar burada otomatik birikecek.
    /// </summary>
    public partial class BaskiGecmisiForm : XtraForm
    {
        private static readonly Font BosFont = new("Segoe UI", 10F);
        private static readonly StringFormat Ortali = new()
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        public BaskiGecmisiForm()
        {
            InitializeComponent();
        }

        private void BaskiGecmisiForm_Load(object sender, EventArgs e)
        {
            try
            {
                gridBaskilar.DataSource = new BaskiService().TumBaskilariGetir();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Baskı geçmişi okunamadı.\n\n" + (ex.InnerException?.Message ?? ex.Message),
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridViewBaskilar_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e)
        {
            if (e.Column != colRenk)
                return;

            string kod = e.CellValue as string ?? string.Empty;
            Color renk = Tema.RenkCevir(kod);

            e.Appearance.FillRectangle(e.Cache, e.Bounds);
            var kutu = new Rectangle(e.Bounds.X + 4, e.Bounds.Y + (e.Bounds.Height - 14) / 2, 14, 14);
            e.Cache.FillRoundedRectangle(renk, kutu, new CornerRadius(3));
            if (Tema.AcikRenkMi(renk))
                e.Cache.DrawRoundedRectangle(Tema.Kenar, 1, kutu, new CornerRadius(3));

            var yazi = new Rectangle(kutu.Right + 6, e.Bounds.Y, Math.Max(0, e.Bounds.Right - kutu.Right - 6), e.Bounds.Height);
            e.Cache.DrawString(kod, e.Appearance.Font, Tema.GriYazi, yazi, e.Appearance.GetStringFormat());
            e.Handled = true;
        }

        private void gridViewBaskilar_CustomDrawEmptyForeground(object sender, CustomDrawEventArgs e)
        {
            if (gridViewBaskilar.RowCount > 0)
                return;

            e.Cache.DrawString(
                "Henüz kayıtlı baskı yok.\nYazıcı bağlantısı kurulunca gönderdiğin baskılar burada listelenecek.",
                BosFont, Tema.GriYazi, e.Bounds, Ortali);
        }
    }
}
