namespace FilamentDeposu.Forms
{
    partial class AsistanForm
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
            memoKonusma = new DevExpress.XtraEditors.MemoEdit();
            btnOrnek1 = new DevExpress.XtraEditors.SimpleButton();
            btnOrnek2 = new DevExpress.XtraEditors.SimpleButton();
            btnOrnek3 = new DevExpress.XtraEditors.SimpleButton();
            txtSoru = new DevExpress.XtraEditors.TextEdit();
            btnSor = new DevExpress.XtraEditors.SimpleButton();
            lblDurum = new DevExpress.XtraEditors.LabelControl();
            btnYeniSohbet = new DevExpress.XtraEditors.SimpleButton();
            btnKapat = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)memoKonusma.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSoru.Properties).BeginInit();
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
            lblBaslik.Text = "Asistan";
            //
            // lblAciklama
            //
            lblAciklama.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblAciklama.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblAciklama.Appearance.Options.UseForeColor = true;
            lblAciklama.Appearance.Options.UseTextOptions = true;
            lblAciklama.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblAciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblAciklama.Location = new System.Drawing.Point(24, 50);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new System.Drawing.Size(632, 34);
            lblAciklama.TabIndex = 1;
            lblAciklama.Text = "Makaraların ve baskıların hakkında soru sor. Yanıtı yapay zeka (Gemini) verir; sorunla birlikte makara ve baskı bilgilerin de gönderilir.";
            //
            // memoKonusma
            //
            memoKonusma.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            memoKonusma.Location = new System.Drawing.Point(20, 92);
            memoKonusma.Name = "memoKonusma";
            memoKonusma.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            memoKonusma.Properties.Appearance.Options.UseFont = true;
            memoKonusma.Properties.ReadOnly = true;
            memoKonusma.Size = new System.Drawing.Size(640, 372);
            memoKonusma.TabIndex = 6;
            memoKonusma.TabStop = false;
            //
            // btnOrnek1
            //
            btnOrnek1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnOrnek1.Location = new System.Drawing.Point(20, 474);
            btnOrnek1.Name = "btnOrnek1";
            btnOrnek1.Size = new System.Drawing.Size(196, 30);
            btnOrnek1.TabIndex = 3;
            btnOrnek1.Text = "Hangi makaram bitmek üzere?";
            //
            // btnOrnek2
            //
            btnOrnek2.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnOrnek2.Location = new System.Drawing.Point(224, 474);
            btnOrnek2.Name = "btnOrnek2";
            btnOrnek2.Size = new System.Drawing.Size(214, 30);
            btnOrnek2.TabIndex = 4;
            btnOrnek2.Text = "Bu ay ne kadar filament harcadım?";
            //
            // btnOrnek3
            //
            btnOrnek3.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnOrnek3.Location = new System.Drawing.Point(446, 474);
            btnOrnek3.Name = "btnOrnek3";
            btnOrnek3.Size = new System.Drawing.Size(214, 30);
            btnOrnek3.TabIndex = 5;
            btnOrnek3.Text = "En çok hangi malzeme gidiyor?";
            //
            // txtSoru
            //
            txtSoru.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtSoru.Location = new System.Drawing.Point(20, 516);
            txtSoru.Name = "txtSoru";
            txtSoru.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtSoru.Properties.Appearance.Options.UseFont = true;
            txtSoru.Properties.MaxLength = 500;
            txtSoru.Properties.NullValuePrompt = "Sorunu yaz…";
            txtSoru.Size = new System.Drawing.Size(524, 34);
            txtSoru.TabIndex = 0;
            //
            // btnSor
            //
            btnSor.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnSor.Appearance.BackColor = System.Drawing.Color.FromArgb(249, 115, 22);
            btnSor.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            btnSor.Appearance.ForeColor = System.Drawing.Color.White;
            btnSor.Appearance.Options.UseBackColor = true;
            btnSor.Appearance.Options.UseFont = true;
            btnSor.Appearance.Options.UseForeColor = true;
            btnSor.Location = new System.Drawing.Point(552, 515);
            btnSor.Name = "btnSor";
            btnSor.Size = new System.Drawing.Size(108, 36);
            btnSor.TabIndex = 1;
            btnSor.Text = "Sor";
            btnSor.Click += btnSor_Click;
            //
            // lblDurum
            //
            lblDurum.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblDurum.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblDurum.Appearance.Options.UseForeColor = true;
            lblDurum.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblDurum.Location = new System.Drawing.Point(24, 574);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new System.Drawing.Size(390, 20);
            lblDurum.TabIndex = 7;
            //
            // btnYeniSohbet
            //
            btnYeniSohbet.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnYeniSohbet.Location = new System.Drawing.Point(428, 566);
            btnYeniSohbet.Name = "btnYeniSohbet";
            btnYeniSohbet.Size = new System.Drawing.Size(124, 36);
            btnYeniSohbet.TabIndex = 8;
            btnYeniSohbet.Text = "Yeni sohbet";
            btnYeniSohbet.ToolTip = "Konuşmayı temizler; asistan önceki soruları unutur";
            btnYeniSohbet.Click += btnYeniSohbet_Click;
            //
            // btnKapat
            //
            btnKapat.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnKapat.Location = new System.Drawing.Point(560, 566);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new System.Drawing.Size(100, 36);
            btnKapat.TabIndex = 9;
            btnKapat.Text = "Kapat";
            //
            // AsistanForm
            //
            AcceptButton = btnSor;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            CancelButton = btnKapat;
            ClientSize = new System.Drawing.Size(680, 618);
            Controls.Add(lblBaslik);
            Controls.Add(lblAciklama);
            Controls.Add(memoKonusma);
            Controls.Add(btnOrnek1);
            Controls.Add(btnOrnek2);
            Controls.Add(btnOrnek3);
            Controls.Add(txtSoru);
            Controls.Add(btnSor);
            Controls.Add(lblDurum);
            Controls.Add(btnYeniSohbet);
            Controls.Add(btnKapat);
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(696, 520);
            Name = "AsistanForm";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Asistan";
            ((System.ComponentModel.ISupportInitialize)memoKonusma.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSoru.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.MemoEdit memoKonusma;
        private DevExpress.XtraEditors.SimpleButton btnOrnek1;
        private DevExpress.XtraEditors.SimpleButton btnOrnek2;
        private DevExpress.XtraEditors.SimpleButton btnOrnek3;
        private DevExpress.XtraEditors.TextEdit txtSoru;
        private DevExpress.XtraEditors.SimpleButton btnSor;
        private DevExpress.XtraEditors.LabelControl lblDurum;
        private DevExpress.XtraEditors.SimpleButton btnYeniSohbet;
        private DevExpress.XtraEditors.SimpleButton btnKapat;
    }
}
