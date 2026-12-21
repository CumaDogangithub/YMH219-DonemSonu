namespace FilamentDeposu.Forms
{
    partial class RaporlarForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlUst = new DevExpress.XtraEditors.PanelControl();
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            lblAciklama = new DevExpress.XtraEditors.LabelControl();
            lblDonem = new DevExpress.XtraEditors.LabelControl();
            cmbDonem = new DevExpress.XtraEditors.ComboBoxEdit();
            btnPdf = new DevExpress.XtraEditors.SimpleButton();
            btnExcel = new DevExpress.XtraEditors.SimpleButton();
            tlpKartlar = new System.Windows.Forms.TableLayoutPanel();
            tlpGrafikler = new System.Windows.Forms.TableLayoutPanel();
            pnlAylik = new DevExpress.XtraEditors.PanelControl();
            lblAylik = new DevExpress.XtraEditors.LabelControl();
            pnlSonuclar = new DevExpress.XtraEditors.PanelControl();
            lblSonuclar = new DevExpress.XtraEditors.LabelControl();
            pnlMalzemeler = new DevExpress.XtraEditors.PanelControl();
            lblMalzemeler = new DevExpress.XtraEditors.LabelControl();
            pnlRenkler = new DevExpress.XtraEditors.PanelControl();
            lblRenkler = new DevExpress.XtraEditors.LabelControl();
            pnlAlt = new DevExpress.XtraEditors.PanelControl();
            lblNot = new DevExpress.XtraEditors.LabelControl();
            btnYorumla = new DevExpress.XtraEditors.SimpleButton();
            btnKapat = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cmbDonem.Properties).BeginInit();
            tlpGrafikler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlAylik).BeginInit();
            pnlAylik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlSonuclar).BeginInit();
            pnlSonuclar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlMalzemeler).BeginInit();
            pnlMalzemeler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlRenkler).BeginInit();
            pnlRenkler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
            pnlAlt.SuspendLayout();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(lblAciklama);
            pnlUst.Controls.Add(lblDonem);
            pnlUst.Controls.Add(cmbDonem);
            pnlUst.Controls.Add(btnPdf);
            pnlUst.Controls.Add(btnExcel);
            pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            pnlUst.Location = new System.Drawing.Point(16, 16);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new System.Drawing.Size(1068, 64);
            pnlUst.TabIndex = 0;
            //
            // lblBaslik
            //
            lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            lblBaslik.Appearance.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            lblBaslik.Appearance.Options.UseFont = true;
            lblBaslik.Appearance.Options.UseForeColor = true;
            lblBaslik.Location = new System.Drawing.Point(0, 4);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Raporlar";
            //
            // lblAciklama
            //
            lblAciklama.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblAciklama.Appearance.Options.UseForeColor = true;
            lblAciklama.Location = new System.Drawing.Point(0, 38);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.TabIndex = 1;
            lblAciklama.Text = "Baskı geçmişinden filament kullanımı ve baskı sonuçları.";
            //
            // lblDonem
            //
            lblDonem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblDonem.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblDonem.Appearance.Options.UseForeColor = true;
            lblDonem.Location = new System.Drawing.Point(570, 24);
            lblDonem.Name = "lblDonem";
            lblDonem.TabIndex = 2;
            lblDonem.Text = "Dönem";
            //
            // cmbDonem
            //
            cmbDonem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            cmbDonem.Location = new System.Drawing.Point(618, 18);
            cmbDonem.Name = "cmbDonem";
            cmbDonem.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbDonem.Size = new System.Drawing.Size(160, 28);
            cmbDonem.TabIndex = 3;
            cmbDonem.SelectedIndexChanged += cmbDonem_SelectedIndexChanged;
            //
            // btnPdf
            //
            btnPdf.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnPdf.Enabled = false;
            btnPdf.Location = new System.Drawing.Point(794, 14);
            btnPdf.Name = "btnPdf";
            btnPdf.Size = new System.Drawing.Size(128, 36);
            btnPdf.TabIndex = 4;
            btnPdf.Text = "PDF'e Aktar";
            btnPdf.ToolTip = "Özet kartlarını ve grafikleri PDF dosyası olarak kaydet";
            btnPdf.Click += btnPdf_Click;
            //
            // btnExcel
            //
            btnExcel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnExcel.Enabled = false;
            btnExcel.Location = new System.Drawing.Point(930, 14);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new System.Drawing.Size(138, 36);
            btnExcel.TabIndex = 5;
            btnExcel.Text = "Excel'e Aktar";
            btnExcel.ToolTip = "Rapordaki sayıları Excel dosyası olarak kaydet (özet, aylık, malzeme, renk, sonuç sayfaları)";
            btnExcel.Click += btnExcel_Click;
            //
            // tlpKartlar
            //
            tlpKartlar.BackColor = System.Drawing.Color.Transparent;
            tlpKartlar.ColumnCount = 4;
            tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tlpKartlar.Dock = System.Windows.Forms.DockStyle.Top;
            tlpKartlar.Location = new System.Drawing.Point(16, 80);
            tlpKartlar.Name = "tlpKartlar";
            tlpKartlar.Padding = new System.Windows.Forms.Padding(0, 6, 0, 12);
            tlpKartlar.RowCount = 1;
            tlpKartlar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpKartlar.Size = new System.Drawing.Size(1068, 114);
            tlpKartlar.TabIndex = 1;
            //
            // tlpGrafikler
            //
            tlpGrafikler.BackColor = System.Drawing.Color.Transparent;
            tlpGrafikler.ColumnCount = 2;
            tlpGrafikler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            tlpGrafikler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            tlpGrafikler.Controls.Add(pnlAylik, 0, 0);
            tlpGrafikler.Controls.Add(pnlSonuclar, 1, 0);
            tlpGrafikler.Controls.Add(pnlMalzemeler, 0, 1);
            tlpGrafikler.Controls.Add(pnlRenkler, 1, 1);
            tlpGrafikler.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpGrafikler.Location = new System.Drawing.Point(16, 194);
            tlpGrafikler.Name = "tlpGrafikler";
            tlpGrafikler.RowCount = 2;
            tlpGrafikler.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpGrafikler.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpGrafikler.Size = new System.Drawing.Size(1068, 510);
            tlpGrafikler.TabIndex = 2;
            //
            // pnlAylik
            //
            pnlAylik.Appearance.BackColor = System.Drawing.Color.White;
            pnlAylik.Appearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            pnlAylik.Appearance.Options.UseBackColor = true;
            pnlAylik.Appearance.Options.UseBorderColor = true;
            pnlAylik.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            pnlAylik.Controls.Add(lblAylik);
            pnlAylik.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlAylik.Location = new System.Drawing.Point(0, 0);
            pnlAylik.Margin = new System.Windows.Forms.Padding(0, 0, 6, 6);
            pnlAylik.Name = "pnlAylik";
            pnlAylik.Padding = new System.Windows.Forms.Padding(12, 10, 12, 8);
            pnlAylik.Size = new System.Drawing.Size(581, 249);
            pnlAylik.TabIndex = 0;
            //
            // lblAylik
            //
            lblAylik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            lblAylik.Appearance.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            lblAylik.Appearance.Options.UseFont = true;
            lblAylik.Appearance.Options.UseForeColor = true;
            lblAylik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblAylik.Dock = System.Windows.Forms.DockStyle.Top;
            lblAylik.Location = new System.Drawing.Point(14, 12);
            lblAylik.Name = "lblAylik";
            lblAylik.Size = new System.Drawing.Size(553, 20);
            lblAylik.TabIndex = 0;
            lblAylik.Text = "AYLIK HARCANAN FİLAMENT";
            //
            // pnlSonuclar
            //
            pnlSonuclar.Appearance.BackColor = System.Drawing.Color.White;
            pnlSonuclar.Appearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            pnlSonuclar.Appearance.Options.UseBackColor = true;
            pnlSonuclar.Appearance.Options.UseBorderColor = true;
            pnlSonuclar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            pnlSonuclar.Controls.Add(lblSonuclar);
            pnlSonuclar.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlSonuclar.Location = new System.Drawing.Point(593, 0);
            pnlSonuclar.Margin = new System.Windows.Forms.Padding(6, 0, 0, 6);
            pnlSonuclar.Name = "pnlSonuclar";
            pnlSonuclar.Padding = new System.Windows.Forms.Padding(12, 10, 12, 8);
            pnlSonuclar.Size = new System.Drawing.Size(475, 249);
            pnlSonuclar.TabIndex = 1;
            //
            // lblSonuclar
            //
            lblSonuclar.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            lblSonuclar.Appearance.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            lblSonuclar.Appearance.Options.UseFont = true;
            lblSonuclar.Appearance.Options.UseForeColor = true;
            lblSonuclar.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblSonuclar.Dock = System.Windows.Forms.DockStyle.Top;
            lblSonuclar.Location = new System.Drawing.Point(14, 12);
            lblSonuclar.Name = "lblSonuclar";
            lblSonuclar.Size = new System.Drawing.Size(447, 20);
            lblSonuclar.TabIndex = 0;
            lblSonuclar.Text = "BASKI SONUÇLARI";
            //
            // pnlMalzemeler
            //
            pnlMalzemeler.Appearance.BackColor = System.Drawing.Color.White;
            pnlMalzemeler.Appearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            pnlMalzemeler.Appearance.Options.UseBackColor = true;
            pnlMalzemeler.Appearance.Options.UseBorderColor = true;
            pnlMalzemeler.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            pnlMalzemeler.Controls.Add(lblMalzemeler);
            pnlMalzemeler.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlMalzemeler.Location = new System.Drawing.Point(0, 261);
            pnlMalzemeler.Margin = new System.Windows.Forms.Padding(0, 6, 6, 0);
            pnlMalzemeler.Name = "pnlMalzemeler";
            pnlMalzemeler.Padding = new System.Windows.Forms.Padding(12, 10, 12, 8);
            pnlMalzemeler.Size = new System.Drawing.Size(581, 249);
            pnlMalzemeler.TabIndex = 2;
            //
            // lblMalzemeler
            //
            lblMalzemeler.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            lblMalzemeler.Appearance.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            lblMalzemeler.Appearance.Options.UseFont = true;
            lblMalzemeler.Appearance.Options.UseForeColor = true;
            lblMalzemeler.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblMalzemeler.Dock = System.Windows.Forms.DockStyle.Top;
            lblMalzemeler.Location = new System.Drawing.Point(14, 12);
            lblMalzemeler.Name = "lblMalzemeler";
            lblMalzemeler.Size = new System.Drawing.Size(553, 20);
            lblMalzemeler.TabIndex = 0;
            lblMalzemeler.Text = "MALZEME DAĞILIMI";
            //
            // pnlRenkler
            //
            pnlRenkler.Appearance.BackColor = System.Drawing.Color.White;
            pnlRenkler.Appearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            pnlRenkler.Appearance.Options.UseBackColor = true;
            pnlRenkler.Appearance.Options.UseBorderColor = true;
            pnlRenkler.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            pnlRenkler.Controls.Add(lblRenkler);
            pnlRenkler.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlRenkler.Location = new System.Drawing.Point(593, 261);
            pnlRenkler.Margin = new System.Windows.Forms.Padding(6, 6, 0, 0);
            pnlRenkler.Name = "pnlRenkler";
            pnlRenkler.Padding = new System.Windows.Forms.Padding(12, 10, 12, 8);
            pnlRenkler.Size = new System.Drawing.Size(475, 249);
            pnlRenkler.TabIndex = 3;
            //
            // lblRenkler
            //
            lblRenkler.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            lblRenkler.Appearance.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            lblRenkler.Appearance.Options.UseFont = true;
            lblRenkler.Appearance.Options.UseForeColor = true;
            lblRenkler.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblRenkler.Dock = System.Windows.Forms.DockStyle.Top;
            lblRenkler.Location = new System.Drawing.Point(14, 12);
            lblRenkler.Name = "lblRenkler";
            lblRenkler.Size = new System.Drawing.Size(447, 20);
            lblRenkler.TabIndex = 0;
            lblRenkler.Text = "RENK DAĞILIMI";
            //
            // pnlAlt
            //
            pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlAlt.Controls.Add(lblNot);
            pnlAlt.Controls.Add(btnYorumla);
            pnlAlt.Controls.Add(btnKapat);
            pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlAlt.Location = new System.Drawing.Point(16, 704);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new System.Drawing.Size(1068, 50);
            pnlAlt.TabIndex = 3;
            //
            // lblNot
            //
            lblNot.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblNot.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblNot.Appearance.Options.UseForeColor = true;
            lblNot.Location = new System.Drawing.Point(0, 24);
            lblNot.Name = "lblNot";
            lblNot.TabIndex = 0;
            lblNot.Text = "Harcanan gram, baskıda kullanılan filamenttir; yarıda kalan baskıda yalnızca kullanılan kadarı sayılır.";
            //
            // btnYorumla
            //
            btnYorumla.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnYorumla.Location = new System.Drawing.Point(778, 14);
            btnYorumla.Name = "btnYorumla";
            btnYorumla.Size = new System.Drawing.Size(178, 36);
            btnYorumla.TabIndex = 2;
            btnYorumla.Text = "Yapay zeka yorumu";
            btnYorumla.ToolTip = "Bu dönemin raporunu yapay zeka birkaç cümleyle yorumlar ve öneri verir";
            btnYorumla.Click += btnYorumla_Click;
            //
            // btnKapat
            //
            btnKapat.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnKapat.Location = new System.Drawing.Point(964, 14);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new System.Drawing.Size(104, 36);
            btnKapat.TabIndex = 1;
            btnKapat.Text = "Kapat";
            //
            // RaporlarForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            CancelButton = btnKapat;
            ClientSize = new System.Drawing.Size(1100, 770);
            Controls.Add(tlpGrafikler);
            Controls.Add(tlpKartlar);
            Controls.Add(pnlUst);
            Controls.Add(pnlAlt);
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(900, 640);
            Name = "RaporlarForm";
            Padding = new System.Windows.Forms.Padding(16);
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Raporlar";
            Load += RaporlarForm_Load;
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cmbDonem.Properties).EndInit();
            tlpGrafikler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlAylik).EndInit();
            pnlAylik.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlSonuclar).EndInit();
            pnlSonuclar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlMalzemeler).EndInit();
            pnlMalzemeler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlRenkler).EndInit();
            pnlRenkler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.LabelControl lblDonem;
        private DevExpress.XtraEditors.ComboBoxEdit cmbDonem;
        private DevExpress.XtraEditors.SimpleButton btnPdf;
        private DevExpress.XtraEditors.SimpleButton btnExcel;
        private System.Windows.Forms.TableLayoutPanel tlpKartlar;
        private System.Windows.Forms.TableLayoutPanel tlpGrafikler;
        private DevExpress.XtraEditors.PanelControl pnlAylik;
        private DevExpress.XtraEditors.LabelControl lblAylik;
        private DevExpress.XtraEditors.PanelControl pnlSonuclar;
        private DevExpress.XtraEditors.LabelControl lblSonuclar;
        private DevExpress.XtraEditors.PanelControl pnlMalzemeler;
        private DevExpress.XtraEditors.LabelControl lblMalzemeler;
        private DevExpress.XtraEditors.PanelControl pnlRenkler;
        private DevExpress.XtraEditors.LabelControl lblRenkler;
        private DevExpress.XtraEditors.PanelControl pnlAlt;
        private DevExpress.XtraEditors.LabelControl lblNot;
        private DevExpress.XtraEditors.SimpleButton btnYorumla;
        private DevExpress.XtraEditors.SimpleButton btnKapat;
    }
}
