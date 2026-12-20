namespace FilamentDeposu.Forms
{
    partial class YapayZekaAyarForm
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
            pnlGemini = new DevExpress.XtraEditors.PanelControl();
            lblBolumGemini = new DevExpress.XtraEditors.LabelControl();
            lblAnahtar = new DevExpress.XtraEditors.LabelControl();
            txtAnahtar = new DevExpress.XtraEditors.TextEdit();
            lblAnahtarDurumu = new DevExpress.XtraEditors.LabelControl();
            btnAnahtariSil = new DevExpress.XtraEditors.SimpleButton();
            lblModel = new DevExpress.XtraEditors.LabelControl();
            cmbModel = new DevExpress.XtraEditors.ComboBoxEdit();
            btnTest = new DevExpress.XtraEditors.SimpleButton();
            lblTest = new DevExpress.XtraEditors.LabelControl();
            lblNot = new DevExpress.XtraEditors.LabelControl();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)pnlGemini).BeginInit();
            pnlGemini.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtAnahtar.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbModel.Properties).BeginInit();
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
            lblBaslik.Text = "Yapay Zeka";
            //
            // lblAciklama
            //
            lblAciklama.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblAciklama.Appearance.Options.UseForeColor = true;
            lblAciklama.Location = new System.Drawing.Point(24, 50);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.TabIndex = 1;
            lblAciklama.Text = "Asistan, rapor yorumu ve makara önerisi Google Gemini ile çalışır.";
            //
            // pnlGemini
            //
            pnlGemini.Appearance.BackColor = System.Drawing.Color.White;
            pnlGemini.Appearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            pnlGemini.Appearance.Options.UseBackColor = true;
            pnlGemini.Appearance.Options.UseBorderColor = true;
            pnlGemini.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            pnlGemini.Controls.Add(lblBolumGemini);
            pnlGemini.Controls.Add(lblAnahtar);
            pnlGemini.Controls.Add(txtAnahtar);
            pnlGemini.Controls.Add(lblAnahtarDurumu);
            pnlGemini.Controls.Add(btnAnahtariSil);
            pnlGemini.Controls.Add(lblModel);
            pnlGemini.Controls.Add(cmbModel);
            pnlGemini.Controls.Add(btnTest);
            pnlGemini.Controls.Add(lblTest);
            pnlGemini.Controls.Add(lblNot);
            pnlGemini.Location = new System.Drawing.Point(20, 80);
            pnlGemini.Name = "pnlGemini";
            pnlGemini.Size = new System.Drawing.Size(460, 290);
            pnlGemini.TabIndex = 2;
            //
            // lblBolumGemini
            //
            lblBolumGemini.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            lblBolumGemini.Appearance.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            lblBolumGemini.Appearance.Options.UseFont = true;
            lblBolumGemini.Appearance.Options.UseForeColor = true;
            lblBolumGemini.Location = new System.Drawing.Point(16, 12);
            lblBolumGemini.Name = "lblBolumGemini";
            lblBolumGemini.TabIndex = 0;
            lblBolumGemini.Text = "GEMINI";
            //
            // lblAnahtar
            //
            lblAnahtar.Location = new System.Drawing.Point(16, 38);
            lblAnahtar.Name = "lblAnahtar";
            lblAnahtar.TabIndex = 1;
            lblAnahtar.Text = "API anahtarı";
            //
            // txtAnahtar
            //
            txtAnahtar.Location = new System.Drawing.Point(16, 56);
            txtAnahtar.Name = "txtAnahtar";
            txtAnahtar.Properties.MaxLength = 200;
            txtAnahtar.Properties.UseSystemPasswordChar = true;
            txtAnahtar.Size = new System.Drawing.Size(428, 28);
            txtAnahtar.TabIndex = 2;
            //
            // lblAnahtarDurumu
            //
            lblAnahtarDurumu.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblAnahtarDurumu.Appearance.Options.UseForeColor = true;
            lblAnahtarDurumu.Location = new System.Drawing.Point(16, 92);
            lblAnahtarDurumu.Name = "lblAnahtarDurumu";
            lblAnahtarDurumu.TabIndex = 3;
            lblAnahtarDurumu.Text = "Henüz anahtar girilmedi.";
            //
            // btnAnahtariSil
            //
            btnAnahtariSil.Location = new System.Drawing.Point(338, 88);
            btnAnahtariSil.Name = "btnAnahtariSil";
            btnAnahtariSil.Size = new System.Drawing.Size(106, 26);
            btnAnahtariSil.TabIndex = 4;
            btnAnahtariSil.Text = "Anahtarı sil";
            btnAnahtariSil.Click += btnAnahtariSil_Click;
            //
            // lblModel
            //
            lblModel.Location = new System.Drawing.Point(16, 126);
            lblModel.Name = "lblModel";
            lblModel.TabIndex = 5;
            lblModel.Text = "Model";
            //
            // cmbModel
            //
            cmbModel.Location = new System.Drawing.Point(16, 144);
            cmbModel.Name = "cmbModel";
            cmbModel.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbModel.Properties.MaxLength = 60;
            cmbModel.Size = new System.Drawing.Size(264, 28);
            cmbModel.TabIndex = 6;
            //
            // btnTest
            //
            btnTest.Location = new System.Drawing.Point(290, 143);
            btnTest.Name = "btnTest";
            btnTest.Size = new System.Drawing.Size(154, 30);
            btnTest.TabIndex = 7;
            btnTest.Text = "Bağlantıyı test et";
            btnTest.Click += btnTest_Click;
            //
            // lblTest
            //
            lblTest.Appearance.Options.UseForeColor = true;
            lblTest.Appearance.Options.UseTextOptions = true;
            lblTest.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblTest.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblTest.Location = new System.Drawing.Point(16, 182);
            lblTest.Name = "lblTest";
            lblTest.Size = new System.Drawing.Size(428, 36);
            lblTest.TabIndex = 8;
            //
            // lblNot
            //
            lblNot.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblNot.Appearance.Options.UseForeColor = true;
            lblNot.Appearance.Options.UseTextOptions = true;
            lblNot.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblNot.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblNot.Location = new System.Drawing.Point(16, 224);
            lblNot.Name = "lblNot";
            lblNot.Size = new System.Drawing.Size(428, 56);
            lblNot.TabIndex = 9;
            lblNot.Text = "Anahtar bu bilgisayarda şifreli saklanır; kaynak koduna ve GitHub'a girmez. Soru sorduğunda makara ve baskı bilgilerin Gemini'ye gönderilir; yazıcının IP adresi, seri numarası ve erişim kodu gönderilmez.";
            //
            // btnVazgec
            //
            btnVazgec.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnVazgec.Location = new System.Drawing.Point(268, 384);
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
            btnKaydet.Location = new System.Drawing.Point(376, 384);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(104, 36);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // YapayZekaAyarForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            CancelButton = btnVazgec;
            ClientSize = new System.Drawing.Size(500, 436);
            Controls.Add(lblBaslik);
            Controls.Add(lblAciklama);
            Controls.Add(pnlGemini);
            Controls.Add(btnVazgec);
            Controls.Add(btnKaydet);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "YapayZekaAyarForm";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Yapay Zeka";
            ((System.ComponentModel.ISupportInitialize)pnlGemini).EndInit();
            pnlGemini.ResumeLayout(false);
            pnlGemini.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtAnahtar.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbModel.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.PanelControl pnlGemini;
        private DevExpress.XtraEditors.LabelControl lblBolumGemini;
        private DevExpress.XtraEditors.LabelControl lblAnahtar;
        private DevExpress.XtraEditors.TextEdit txtAnahtar;
        private DevExpress.XtraEditors.LabelControl lblAnahtarDurumu;
        private DevExpress.XtraEditors.SimpleButton btnAnahtariSil;
        private DevExpress.XtraEditors.LabelControl lblModel;
        private DevExpress.XtraEditors.ComboBoxEdit cmbModel;
        private DevExpress.XtraEditors.SimpleButton btnTest;
        private DevExpress.XtraEditors.LabelControl lblTest;
        private DevExpress.XtraEditors.LabelControl lblNot;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
    }
}
