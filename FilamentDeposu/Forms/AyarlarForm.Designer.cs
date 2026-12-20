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
            pnlUygulama = new DevExpress.XtraEditors.PanelControl();
            lblBolumUygulama = new DevExpress.XtraEditors.LabelControl();
            chkWindowsBaslat = new DevExpress.XtraEditors.CheckEdit();
            lblWindowsBaslatAciklama = new DevExpress.XtraEditors.LabelControl();
            pnlYazici = new DevExpress.XtraEditors.PanelControl();
            lblBolumYazici = new DevExpress.XtraEditors.LabelControl();
            lblIp = new DevExpress.XtraEditors.LabelControl();
            txtIp = new DevExpress.XtraEditors.TextEdit();
            lblSeri = new DevExpress.XtraEditors.LabelControl();
            txtSeri = new DevExpress.XtraEditors.TextEdit();
            lblKod = new DevExpress.XtraEditors.LabelControl();
            txtKod = new DevExpress.XtraEditors.TextEdit();
            btnTestEt = new DevExpress.XtraEditors.SimpleButton();
            lblYaziciSonuc = new DevExpress.XtraEditors.LabelControl();
            lblYaziciAciklama = new DevExpress.XtraEditors.LabelControl();
            btnYedekleme = new DevExpress.XtraEditors.SimpleButton();
            btnYapayZeka = new DevExpress.XtraEditors.SimpleButton();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)pnlKart).BeginInit();
            pnlKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)spnPay.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlUygulama).BeginInit();
            pnlUygulama.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chkWindowsBaslat.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlYazici).BeginInit();
            pnlYazici.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtIp.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSeri.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtKod.Properties).BeginInit();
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
            lblAciklama.Text = "Uygulamanın genel ayarları ve yazıcı bağlantısı.";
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
            // pnlUygulama
            //
            pnlUygulama.Appearance.BackColor = System.Drawing.Color.White;
            pnlUygulama.Appearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            pnlUygulama.Appearance.Options.UseBackColor = true;
            pnlUygulama.Appearance.Options.UseBorderColor = true;
            pnlUygulama.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            pnlUygulama.Controls.Add(lblBolumUygulama);
            pnlUygulama.Controls.Add(chkWindowsBaslat);
            pnlUygulama.Controls.Add(lblWindowsBaslatAciklama);
            pnlUygulama.Location = new System.Drawing.Point(20, 204);
            pnlUygulama.Name = "pnlUygulama";
            pnlUygulama.Size = new System.Drawing.Size(460, 112);
            pnlUygulama.TabIndex = 3;
            //
            // lblBolumUygulama
            //
            lblBolumUygulama.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            lblBolumUygulama.Appearance.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            lblBolumUygulama.Appearance.Options.UseFont = true;
            lblBolumUygulama.Appearance.Options.UseForeColor = true;
            lblBolumUygulama.Location = new System.Drawing.Point(16, 12);
            lblBolumUygulama.Name = "lblBolumUygulama";
            lblBolumUygulama.TabIndex = 0;
            lblBolumUygulama.Text = "UYGULAMA";
            //
            // chkWindowsBaslat
            //
            chkWindowsBaslat.Location = new System.Drawing.Point(14, 36);
            chkWindowsBaslat.Name = "chkWindowsBaslat";
            chkWindowsBaslat.Properties.Caption = "Windows açılınca başlat";
            chkWindowsBaslat.Size = new System.Drawing.Size(300, 24);
            chkWindowsBaslat.TabIndex = 1;
            //
            // lblWindowsBaslatAciklama
            //
            lblWindowsBaslatAciklama.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblWindowsBaslatAciklama.Appearance.Options.UseForeColor = true;
            lblWindowsBaslatAciklama.Appearance.Options.UseTextOptions = true;
            lblWindowsBaslatAciklama.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblWindowsBaslatAciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblWindowsBaslatAciklama.Location = new System.Drawing.Point(16, 64);
            lblWindowsBaslatAciklama.Name = "lblWindowsBaslatAciklama";
            lblWindowsBaslatAciklama.Size = new System.Drawing.Size(428, 36);
            lblWindowsBaslatAciklama.TabIndex = 2;
            lblWindowsBaslatAciklama.Text = "Bilgisayar açılınca uygulama pencere açılmadan sistem tepsisinde başlar ve yazıcıyı izler.";
            //
            // pnlYazici
            //
            pnlYazici.Appearance.BackColor = System.Drawing.Color.White;
            pnlYazici.Appearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            pnlYazici.Appearance.Options.UseBackColor = true;
            pnlYazici.Appearance.Options.UseBorderColor = true;
            pnlYazici.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            pnlYazici.Controls.Add(lblBolumYazici);
            pnlYazici.Controls.Add(lblIp);
            pnlYazici.Controls.Add(txtIp);
            pnlYazici.Controls.Add(lblSeri);
            pnlYazici.Controls.Add(txtSeri);
            pnlYazici.Controls.Add(lblKod);
            pnlYazici.Controls.Add(txtKod);
            pnlYazici.Controls.Add(btnTestEt);
            pnlYazici.Controls.Add(lblYaziciSonuc);
            pnlYazici.Controls.Add(lblYaziciAciklama);
            pnlYazici.Location = new System.Drawing.Point(20, 328);
            pnlYazici.Name = "pnlYazici";
            pnlYazici.Size = new System.Drawing.Size(460, 252);
            pnlYazici.TabIndex = 4;
            //
            // lblBolumYazici
            //
            lblBolumYazici.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            lblBolumYazici.Appearance.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            lblBolumYazici.Appearance.Options.UseFont = true;
            lblBolumYazici.Appearance.Options.UseForeColor = true;
            lblBolumYazici.Location = new System.Drawing.Point(16, 12);
            lblBolumYazici.Name = "lblBolumYazici";
            lblBolumYazici.TabIndex = 0;
            lblBolumYazici.Text = "YAZICI BAĞLANTISI";
            //
            // lblIp
            //
            lblIp.Location = new System.Drawing.Point(16, 38);
            lblIp.Name = "lblIp";
            lblIp.TabIndex = 1;
            lblIp.Text = "IP adresi";
            //
            // txtIp
            //
            txtIp.Location = new System.Drawing.Point(16, 56);
            txtIp.Name = "txtIp";
            txtIp.Properties.MaxLength = 15;
            txtIp.Properties.NullValuePrompt = "ör. 192.168.1.50";
            txtIp.Size = new System.Drawing.Size(200, 28);
            txtIp.TabIndex = 2;
            //
            // lblSeri
            //
            lblSeri.Location = new System.Drawing.Point(232, 38);
            lblSeri.Name = "lblSeri";
            lblSeri.TabIndex = 3;
            lblSeri.Text = "Seri numarası";
            //
            // txtSeri
            //
            txtSeri.Location = new System.Drawing.Point(232, 56);
            txtSeri.Name = "txtSeri";
            txtSeri.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            txtSeri.Properties.MaxLength = 32;
            txtSeri.Size = new System.Drawing.Size(212, 28);
            txtSeri.TabIndex = 4;
            //
            // lblKod
            //
            lblKod.Location = new System.Drawing.Point(16, 94);
            lblKod.Name = "lblKod";
            lblKod.TabIndex = 5;
            lblKod.Text = "Erişim kodu";
            //
            // txtKod
            //
            txtKod.Location = new System.Drawing.Point(16, 112);
            txtKod.Name = "txtKod";
            txtKod.Properties.MaxLength = 32;
            txtKod.Properties.UseSystemPasswordChar = true;
            txtKod.Size = new System.Drawing.Size(200, 28);
            txtKod.TabIndex = 6;
            //
            // btnTestEt
            //
            btnTestEt.Location = new System.Drawing.Point(232, 111);
            btnTestEt.Name = "btnTestEt";
            btnTestEt.Size = new System.Drawing.Size(212, 30);
            btnTestEt.TabIndex = 7;
            btnTestEt.Text = "Bağlantıyı test et";
            btnTestEt.Click += btnTestEt_Click;
            //
            // lblYaziciSonuc
            //
            lblYaziciSonuc.Appearance.Options.UseTextOptions = true;
            lblYaziciSonuc.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblYaziciSonuc.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblYaziciSonuc.Location = new System.Drawing.Point(16, 150);
            lblYaziciSonuc.Name = "lblYaziciSonuc";
            lblYaziciSonuc.Size = new System.Drawing.Size(428, 44);
            lblYaziciSonuc.TabIndex = 8;
            //
            // lblYaziciAciklama
            //
            lblYaziciAciklama.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblYaziciAciklama.Appearance.Options.UseForeColor = true;
            lblYaziciAciklama.Appearance.Options.UseTextOptions = true;
            lblYaziciAciklama.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblYaziciAciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblYaziciAciklama.Location = new System.Drawing.Point(16, 198);
            lblYaziciAciklama.Name = "lblYaziciAciklama";
            lblYaziciAciklama.Size = new System.Drawing.Size(428, 44);
            lblYaziciAciklama.TabIndex = 9;
            lblYaziciAciklama.Text = "Üçü de yazıcının ekranındaki ağ ayarlarında yazar. Erişim kodu bu bilgisayarda şifreli saklanır. Uygulama yazıcıyı yalnızca izler, ona komut göndermez.";
            //
            // btnYedekleme
            //
            btnYedekleme.Location = new System.Drawing.Point(20, 596);
            btnYedekleme.Name = "btnYedekleme";
            btnYedekleme.Size = new System.Drawing.Size(130, 36);
            btnYedekleme.TabIndex = 7;
            btnYedekleme.Text = "Yedekleme…";
            btnYedekleme.ToolTip = "Verilerin durduğu klasör, yedek alma ve yedekten geri yükleme";
            btnYedekleme.Click += btnYedekleme_Click;
            //
            // btnYapayZeka
            //
            btnYapayZeka.Location = new System.Drawing.Point(156, 596);
            btnYapayZeka.Name = "btnYapayZeka";
            btnYapayZeka.Size = new System.Drawing.Size(104, 36);
            btnYapayZeka.TabIndex = 8;
            btnYapayZeka.Text = "Yapay Zeka…";
            btnYapayZeka.ToolTip = "Gemini API anahtarı ve model (asistan, rapor yorumu, makara önerisi)";
            btnYapayZeka.Click += btnYapayZeka_Click;
            //
            // btnVazgec
            //
            btnVazgec.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnVazgec.Location = new System.Drawing.Point(268, 596);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new System.Drawing.Size(100, 36);
            btnVazgec.TabIndex = 5;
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
            btnKaydet.Location = new System.Drawing.Point(376, 596);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(104, 36);
            btnKaydet.TabIndex = 6;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // AyarlarForm
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            CancelButton = btnVazgec;
            ClientSize = new System.Drawing.Size(500, 650);
            Controls.Add(lblBaslik);
            Controls.Add(lblAciklama);
            Controls.Add(pnlKart);
            Controls.Add(pnlUygulama);
            Controls.Add(pnlYazici);
            Controls.Add(btnYedekleme);
            Controls.Add(btnYapayZeka);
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
            ((System.ComponentModel.ISupportInitialize)pnlUygulama).EndInit();
            pnlUygulama.ResumeLayout(false);
            pnlUygulama.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chkWindowsBaslat.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlYazici).EndInit();
            pnlYazici.ResumeLayout(false);
            pnlYazici.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtIp.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSeri.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtKod.Properties).EndInit();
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
        private DevExpress.XtraEditors.PanelControl pnlUygulama;
        private DevExpress.XtraEditors.LabelControl lblBolumUygulama;
        private DevExpress.XtraEditors.CheckEdit chkWindowsBaslat;
        private DevExpress.XtraEditors.LabelControl lblWindowsBaslatAciklama;
        private DevExpress.XtraEditors.PanelControl pnlYazici;
        private DevExpress.XtraEditors.LabelControl lblBolumYazici;
        private DevExpress.XtraEditors.LabelControl lblIp;
        private DevExpress.XtraEditors.TextEdit txtIp;
        private DevExpress.XtraEditors.LabelControl lblSeri;
        private DevExpress.XtraEditors.TextEdit txtSeri;
        private DevExpress.XtraEditors.LabelControl lblKod;
        private DevExpress.XtraEditors.TextEdit txtKod;
        private DevExpress.XtraEditors.SimpleButton btnTestEt;
        private DevExpress.XtraEditors.LabelControl lblYaziciSonuc;
        private DevExpress.XtraEditors.LabelControl lblYaziciAciklama;
        private DevExpress.XtraEditors.SimpleButton btnYedekleme;
        private DevExpress.XtraEditors.SimpleButton btnYapayZeka;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
    }
}
