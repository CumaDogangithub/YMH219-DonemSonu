namespace FilamentDeposu.Forms
{
    partial class AmsOkuForm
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
            pnlSutunlar = new System.Windows.Forms.Panel();
            pnlSatirlar = new System.Windows.Forms.Panel();
            lblOzet = new DevExpress.XtraEditors.LabelControl();
            btnTumunuUygula = new DevExpress.XtraEditors.SimpleButton();
            btnKapat = new DevExpress.XtraEditors.SimpleButton();
            chkOtomatikEkle = new DevExpress.XtraEditors.CheckEdit();
            ((System.ComponentModel.ISupportInitialize)chkOtomatikEkle.Properties).BeginInit();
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
            lblBaslik.Text = "AMS'den oku";
            //
            // lblAciklama
            //
            lblAciklama.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblAciklama.Appearance.Options.UseForeColor = true;
            lblAciklama.Location = new System.Drawing.Point(24, 50);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.TabIndex = 1;
            lblAciklama.Text = "Yazıcının AMS yuvalarında bildirdiği tür ve rengi, uygulamadaki makaraların konumlarıyla karşılaştırır.";
            //
            // pnlSutunlar
            //
            pnlSutunlar.BackColor = System.Drawing.Color.Transparent;
            pnlSutunlar.Location = new System.Drawing.Point(20, 78);
            pnlSutunlar.Name = "pnlSutunlar";
            pnlSutunlar.Size = new System.Drawing.Size(820, 26);
            pnlSutunlar.TabIndex = 2;
            //
            // pnlSatirlar
            //
            pnlSatirlar.AutoScroll = true;
            pnlSatirlar.BackColor = System.Drawing.Color.Transparent;
            pnlSatirlar.Location = new System.Drawing.Point(20, 106);
            pnlSatirlar.Name = "pnlSatirlar";
            pnlSatirlar.Size = new System.Drawing.Size(820, 352);
            pnlSatirlar.TabIndex = 3;
            //
            // lblOzet
            //
            lblOzet.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblOzet.Appearance.Options.UseForeColor = true;
            lblOzet.Appearance.Options.UseTextOptions = true;
            lblOzet.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblOzet.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblOzet.Location = new System.Drawing.Point(24, 470);
            lblOzet.Name = "lblOzet";
            lblOzet.Size = new System.Drawing.Size(520, 40);
            lblOzet.TabIndex = 4;
            //
            // btnTumunuUygula
            //
            btnTumunuUygula.Appearance.BackColor = System.Drawing.Color.FromArgb(249, 115, 22);
            btnTumunuUygula.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            btnTumunuUygula.Appearance.ForeColor = System.Drawing.Color.White;
            btnTumunuUygula.Appearance.Options.UseBackColor = true;
            btnTumunuUygula.Appearance.Options.UseFont = true;
            btnTumunuUygula.Appearance.Options.UseForeColor = true;
            btnTumunuUygula.Location = new System.Drawing.Point(560, 472);
            btnTumunuUygula.Name = "btnTumunuUygula";
            btnTumunuUygula.Size = new System.Drawing.Size(170, 36);
            btnTumunuUygula.TabIndex = 5;
            btnTumunuUygula.Text = "Önerileri uygula";
            btnTumunuUygula.Click += btnTumunuUygula_Click;
            //
            // chkOtomatikEkle
            //
            chkOtomatikEkle.Location = new System.Drawing.Point(22, 522);
            chkOtomatikEkle.Name = "chkOtomatikEkle";
            chkOtomatikEkle.Properties.Caption = "Yazıcıya takılan, uygulamada karşılığı olmayan filamenti makaralara kendiliğinden ekle";
            chkOtomatikEkle.Size = new System.Drawing.Size(560, 20);
            chkOtomatikEkle.TabIndex = 7;
            chkOtomatikEkle.ToolTip = "AMS yuvasında filament varken uygulamada o yuvada makara ve uygun bir aday yoksa, tür ve renk yazıcıdan alınıp 1000 g'lık makara eklenir";
            //
            // btnKapat
            //
            btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnKapat.Location = new System.Drawing.Point(740, 472);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new System.Drawing.Size(100, 36);
            btnKapat.TabIndex = 6;
            btnKapat.Text = "Kapat";
            //
            // AmsOkuForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            CancelButton = btnKapat;
            ClientSize = new System.Drawing.Size(860, 558);
            Controls.Add(lblBaslik);
            Controls.Add(lblAciklama);
            Controls.Add(pnlSutunlar);
            Controls.Add(pnlSatirlar);
            Controls.Add(lblOzet);
            Controls.Add(btnTumunuUygula);
            Controls.Add(btnKapat);
            Controls.Add(chkOtomatikEkle);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AmsOkuForm";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "AMS'den oku";
            ((System.ComponentModel.ISupportInitialize)chkOtomatikEkle.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private System.Windows.Forms.Panel pnlSutunlar;
        private System.Windows.Forms.Panel pnlSatirlar;
        private DevExpress.XtraEditors.LabelControl lblOzet;
        private DevExpress.XtraEditors.SimpleButton btnTumunuUygula;
        private DevExpress.XtraEditors.SimpleButton btnKapat;
        private DevExpress.XtraEditors.CheckEdit chkOtomatikEkle;
    }
}
