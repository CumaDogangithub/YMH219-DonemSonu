namespace FilamentDeposu.Forms
{
    partial class AyarlarForm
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
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            lblAciklama = new DevExpress.XtraEditors.LabelControl();
            pnlKart = new DevExpress.XtraEditors.PanelControl();
            lblBolumYetecekMi = new DevExpress.XtraEditors.LabelControl();
            lblPay = new DevExpress.XtraEditors.LabelControl();
            spnPay = new DevExpress.XtraEditors.SpinEdit();
            lblPayAciklama = new DevExpress.XtraEditors.LabelControl();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)pnlKart).BeginInit();
            pnlKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)spnPay.Properties).BeginInit();
            SuspendLayout();
            //
            // lblBaslik
            //
            lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            lblBaslik.Appearance.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            lblBaslik.Appearance.Options.UseFont = true;
            lblBaslik.Appearance.Options.UseForeColor = true;
            lblBaslik.Location = new System.Drawing.Point(24, 16);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Ayarlar";
            //
            // lblAciklama
            //
            lblAciklama.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblAciklama.Appearance.Options.UseForeColor = true;
            lblAciklama.Location = new System.Drawing.Point(24, 50);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.TabIndex = 1;
            lblAciklama.Text = "Uygulamanın genel ayarları. Yazıcı bağlantısı da ileride buraya eklenecek.";
            //
            // pnlKart
            //
            pnlKart.Appearance.BackColor = System.Drawing.Color.White;
            pnlKart.Appearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            pnlKart.Appearance.Options.UseBackColor = true;
            pnlKart.Appearance.Options.UseBorderColor = true;
            pnlKart.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            pnlKart.Controls.Add(lblBolumYetecekMi);
            pnlKart.Controls.Add(lblPay);
            pnlKart.Controls.Add(spnPay);
            pnlKart.Controls.Add(lblPayAciklama);
            pnlKart.Location = new System.Drawing.Point(20, 80);
            pnlKart.Name = "pnlKart";
            pnlKart.Size = new System.Drawing.Size(460, 112);
            pnlKart.TabIndex = 2;
            //
            // lblBolumYetecekMi
            //
            lblBolumYetecekMi.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            lblBolumYetecekMi.Appearance.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            lblBolumYetecekMi.Appearance.Options.UseFont = true;
            lblBolumYetecekMi.Appearance.Options.UseForeColor = true;
            lblBolumYetecekMi.Location = new System.Drawing.Point(16, 12);
            lblBolumYetecekMi.Name = "lblBolumYetecekMi";
            lblBolumYetecekMi.TabIndex = 0;
            lblBolumYetecekMi.Text = "YETECEK Mİ?";
            //
            // lblPay
            //
            lblPay.Location = new System.Drawing.Point(16, 38);
            lblPay.Name = "lblPay";
            lblPay.TabIndex = 1;
            lblPay.Text = "Güvenlik payı (%)";
            //
            // spnPay
            //
            spnPay.EditValue = new decimal(new int[] { 10, 0, 0, 0 });
            spnPay.Location = new System.Drawing.Point(16, 56);
            spnPay.Name = "spnPay";
            spnPay.Properties.IsFloatValue = false;
            spnPay.Properties.MaxValue = new decimal(new int[] { 50, 0, 0, 0 });
            spnPay.Size = new System.Drawing.Size(110, 28);
            spnPay.TabIndex = 2;
            //
            // lblPayAciklama
            //
            lblPayAciklama.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblPayAciklama.Appearance.Options.UseForeColor = true;
            lblPayAciklama.Appearance.Options.UseTextOptions = true;
            lblPayAciklama.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblPayAciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblPayAciklama.Location = new System.Drawing.Point(142, 40);
            lblPayAciklama.Name = "lblPayAciklama";
            lblPayAciklama.Size = new System.Drawing.Size(302, 60);
            lblPayAciklama.TabIndex = 3;
            lblPayAciklama.Text = "Makarada gerekenden bu kadar fazla filament yoksa sonuç \"Sınırda\" olur. Örnek: %10 iken 100 g'lık baskı için 110 g istenir.";
            //
            // btnVazgec
            //
            btnVazgec.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnVazgec.Location = new System.Drawing.Point(268, 208);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new System.Drawing.Size(100, 36);
            btnVazgec.TabIndex = 3;
            btnVazgec.Text = "Vazgeç";
            //
            // btnKaydet
            //
            btnKaydet.Appearance.BackColor = System.Drawing.Color.FromArgb(249, 115, 22);
            btnKaydet.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            btnKaydet.Appearance.ForeColor = System.Drawing.Color.White;
            btnKaydet.Appearance.Options.UseBackColor = true;
            btnKaydet.Appearance.Options.UseFont = true;
            btnKaydet.Appearance.Options.UseForeColor = true;
            btnKaydet.Location = new System.Drawing.Point(376, 208);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(104, 36);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // AyarlarForm
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            CancelButton = btnVazgec;
            ClientSize = new System.Drawing.Size(500, 262);
            Controls.Add(lblBaslik);
            Controls.Add(lblAciklama);
            Controls.Add(pnlKart);
            Controls.Add(btnVazgec);
            Controls.Add(btnKaydet);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AyarlarForm";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Ayarlar";
            ((System.ComponentModel.ISupportInitialize)pnlKart).EndInit();
            pnlKart.ResumeLayout(false);
            pnlKart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)spnPay.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.PanelControl pnlKart;
        private DevExpress.XtraEditors.LabelControl lblBolumYetecekMi;
        private DevExpress.XtraEditors.LabelControl lblPay;
        private DevExpress.XtraEditors.SpinEdit spnPay;
        private DevExpress.XtraEditors.LabelControl lblPayAciklama;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
    }
}
