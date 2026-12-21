namespace FilamentDeposu.Forms
{
    partial class YedeklemeForm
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
            pnlKonum = new DevExpress.XtraEditors.PanelControl();
            lblBolumKonum = new DevExpress.XtraEditors.LabelControl();
            txtKlasor = new DevExpress.XtraEditors.TextEdit();
            btnKlasoruAc = new DevExpress.XtraEditors.SimpleButton();
            lblKonumAciklama = new DevExpress.XtraEditors.LabelControl();
            pnlYedek = new DevExpress.XtraEditors.PanelControl();
            lblBolumYedek = new DevExpress.XtraEditors.LabelControl();
            btnYedekAl = new DevExpress.XtraEditors.SimpleButton();
            btnGeriYukle = new DevExpress.XtraEditors.SimpleButton();
            lblYedekAciklama = new DevExpress.XtraEditors.LabelControl();
            btnKapat = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)pnlKonum).BeginInit();
            pnlKonum.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtKlasor.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlYedek).BeginInit();
            pnlYedek.SuspendLayout();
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
            lblBaslik.Text = "Yedekleme";
            //
            // lblAciklama
            //
            lblAciklama.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblAciklama.Appearance.Options.UseForeColor = true;
            lblAciklama.Location = new System.Drawing.Point(24, 50);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.TabIndex = 1;
            lblAciklama.Text = "Makaralar, baskı geçmişi ve ayarlar tek bir veritabanı dosyasında durur.";
            //
            // pnlKonum
            //
            pnlKonum.Appearance.BackColor = System.Drawing.Color.White;
            pnlKonum.Appearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            pnlKonum.Appearance.Options.UseBackColor = true;
            pnlKonum.Appearance.Options.UseBorderColor = true;
            pnlKonum.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            pnlKonum.Controls.Add(lblBolumKonum);
            pnlKonum.Controls.Add(txtKlasor);
            pnlKonum.Controls.Add(btnKlasoruAc);
            pnlKonum.Controls.Add(lblKonumAciklama);
            pnlKonum.Location = new System.Drawing.Point(20, 80);
            pnlKonum.Name = "pnlKonum";
            pnlKonum.Size = new System.Drawing.Size(460, 104);
            pnlKonum.TabIndex = 2;
            //
            // lblBolumKonum
            //
            lblBolumKonum.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            lblBolumKonum.Appearance.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            lblBolumKonum.Appearance.Options.UseFont = true;
            lblBolumKonum.Appearance.Options.UseForeColor = true;
            lblBolumKonum.Location = new System.Drawing.Point(16, 12);
            lblBolumKonum.Name = "lblBolumKonum";
            lblBolumKonum.TabIndex = 0;
            lblBolumKonum.Text = "VERİLERİN YERİ";
            //
            // txtKlasor
            //
            txtKlasor.Location = new System.Drawing.Point(16, 36);
            txtKlasor.Name = "txtKlasor";
            txtKlasor.Properties.ReadOnly = true;
            txtKlasor.Size = new System.Drawing.Size(302, 28);
            txtKlasor.TabIndex = 1;
            //
            // btnKlasoruAc
            //
            btnKlasoruAc.Location = new System.Drawing.Point(326, 35);
            btnKlasoruAc.Name = "btnKlasoruAc";
            btnKlasoruAc.Size = new System.Drawing.Size(118, 30);
            btnKlasoruAc.TabIndex = 2;
            btnKlasoruAc.Text = "Klasörü aç";
            btnKlasoruAc.Click += btnKlasoruAc_Click;
            //
            // lblKonumAciklama
            //
            lblKonumAciklama.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblKonumAciklama.Appearance.Options.UseForeColor = true;
            lblKonumAciklama.Appearance.Options.UseTextOptions = true;
            lblKonumAciklama.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblKonumAciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblKonumAciklama.Location = new System.Drawing.Point(16, 72);
            lblKonumAciklama.Name = "lblKonumAciklama";
            lblKonumAciklama.Size = new System.Drawing.Size(428, 20);
            lblKonumAciklama.TabIndex = 3;
            lblKonumAciklama.Text = "Program silinse ya da yeniden kurulsa da bu klasördeki veriler kalır.";
            //
            // pnlYedek
            //
            pnlYedek.Appearance.BackColor = System.Drawing.Color.White;
            pnlYedek.Appearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            pnlYedek.Appearance.Options.UseBackColor = true;
            pnlYedek.Appearance.Options.UseBorderColor = true;
            pnlYedek.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            pnlYedek.Controls.Add(lblBolumYedek);
            pnlYedek.Controls.Add(btnYedekAl);
            pnlYedek.Controls.Add(btnGeriYukle);
            pnlYedek.Controls.Add(lblYedekAciklama);
            pnlYedek.Location = new System.Drawing.Point(20, 196);
            pnlYedek.Name = "pnlYedek";
            pnlYedek.Size = new System.Drawing.Size(460, 136);
            pnlYedek.TabIndex = 3;
            //
            // lblBolumYedek
            //
            lblBolumYedek.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            lblBolumYedek.Appearance.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            lblBolumYedek.Appearance.Options.UseFont = true;
            lblBolumYedek.Appearance.Options.UseForeColor = true;
            lblBolumYedek.Location = new System.Drawing.Point(16, 12);
            lblBolumYedek.Name = "lblBolumYedek";
            lblBolumYedek.TabIndex = 0;
            lblBolumYedek.Text = "YEDEK";
            //
            // btnYedekAl
            //
            btnYedekAl.Location = new System.Drawing.Point(16, 36);
            btnYedekAl.Name = "btnYedekAl";
            btnYedekAl.Size = new System.Drawing.Size(206, 34);
            btnYedekAl.TabIndex = 1;
            btnYedekAl.Text = "Yedek Al…";
            btnYedekAl.Click += btnYedekAl_Click;
            //
            // btnGeriYukle
            //
            btnGeriYukle.Location = new System.Drawing.Point(238, 36);
            btnGeriYukle.Name = "btnGeriYukle";
            btnGeriYukle.Size = new System.Drawing.Size(206, 34);
            btnGeriYukle.TabIndex = 2;
            btnGeriYukle.Text = "Yedekten Geri Yükle…";
            btnGeriYukle.Click += btnGeriYukle_Click;
            //
            // lblYedekAciklama
            //
            lblYedekAciklama.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblYedekAciklama.Appearance.Options.UseForeColor = true;
            lblYedekAciklama.Appearance.Options.UseTextOptions = true;
            lblYedekAciklama.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblYedekAciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblYedekAciklama.Location = new System.Drawing.Point(16, 78);
            lblYedekAciklama.Name = "lblYedekAciklama";
            lblYedekAciklama.Size = new System.Drawing.Size(428, 50);
            lblYedekAciklama.TabIndex = 3;
            lblYedekAciklama.Text = "Yedek tek bir dosyadır (.db). Yazıcıdan indirilen baskı dosyaları (.3mf) yedeğe girmez. Yedek başka bir bilgisayarda geri yüklenirse yazıcının erişim kodu Ayarlar'dan yeniden girilir.";
            //
            // btnKapat
            //
            btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnKapat.Location = new System.Drawing.Point(380, 346);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new System.Drawing.Size(100, 36);
            btnKapat.TabIndex = 4;
            btnKapat.Text = "Kapat";
            //
            // YedeklemeForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            CancelButton = btnKapat;
            ClientSize = new System.Drawing.Size(500, 398);
            Controls.Add(lblBaslik);
            Controls.Add(lblAciklama);
            Controls.Add(pnlKonum);
            Controls.Add(pnlYedek);
            Controls.Add(btnKapat);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "YedeklemeForm";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Yedekleme";
            ((System.ComponentModel.ISupportInitialize)pnlKonum).EndInit();
            pnlKonum.ResumeLayout(false);
            pnlKonum.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtKlasor.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlYedek).EndInit();
            pnlYedek.ResumeLayout(false);
            pnlYedek.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.PanelControl pnlKonum;
        private DevExpress.XtraEditors.LabelControl lblBolumKonum;
        private DevExpress.XtraEditors.TextEdit txtKlasor;
        private DevExpress.XtraEditors.SimpleButton btnKlasoruAc;
        private DevExpress.XtraEditors.LabelControl lblKonumAciklama;
        private DevExpress.XtraEditors.PanelControl pnlYedek;
        private DevExpress.XtraEditors.LabelControl lblBolumYedek;
        private DevExpress.XtraEditors.SimpleButton btnYedekAl;
        private DevExpress.XtraEditors.SimpleButton btnGeriYukle;
        private DevExpress.XtraEditors.LabelControl lblYedekAciklama;
        private DevExpress.XtraEditors.SimpleButton btnKapat;
    }
}
