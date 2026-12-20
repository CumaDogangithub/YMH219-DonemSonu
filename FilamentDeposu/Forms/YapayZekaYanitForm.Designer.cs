namespace FilamentDeposu.Forms
{
    partial class YapayZekaYanitForm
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
            memoYanit = new DevExpress.XtraEditors.MemoEdit();
            lblNot = new DevExpress.XtraEditors.LabelControl();
            btnKopyala = new DevExpress.XtraEditors.SimpleButton();
            btnKapat = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)memoYanit.Properties).BeginInit();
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
            lblBaslik.Text = "Yapay zeka";
            //
            // lblAciklama
            //
            lblAciklama.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblAciklama.Appearance.Options.UseForeColor = true;
            lblAciklama.Location = new System.Drawing.Point(24, 50);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.TabIndex = 1;
            lblAciklama.Text = "Yanıt bekleniyor…";
            //
            // memoYanit
            //
            memoYanit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            memoYanit.Location = new System.Drawing.Point(20, 80);
            memoYanit.Name = "memoYanit";
            memoYanit.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            memoYanit.Properties.Appearance.Options.UseFont = true;
            memoYanit.Properties.ReadOnly = true;
            memoYanit.Size = new System.Drawing.Size(600, 300);
            memoYanit.TabIndex = 2;
            //
            // lblNot
            //
            lblNot.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblNot.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblNot.Appearance.Options.UseForeColor = true;
            lblNot.Location = new System.Drawing.Point(24, 402);
            lblNot.Name = "lblNot";
            lblNot.TabIndex = 3;
            lblNot.Text = "Yapay zeka yanılabilir; sayıları uygulamadakiyle karşılaştır.";
            //
            // btnKopyala
            //
            btnKopyala.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnKopyala.Location = new System.Drawing.Point(400, 392);
            btnKopyala.Name = "btnKopyala";
            btnKopyala.Size = new System.Drawing.Size(112, 36);
            btnKopyala.TabIndex = 4;
            btnKopyala.Text = "Kopyala";
            btnKopyala.Click += btnKopyala_Click;
            //
            // btnKapat
            //
            btnKapat.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnKapat.Location = new System.Drawing.Point(520, 392);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new System.Drawing.Size(100, 36);
            btnKapat.TabIndex = 5;
            btnKapat.Text = "Kapat";
            //
            // YapayZekaYanitForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            CancelButton = btnKapat;
            ClientSize = new System.Drawing.Size(640, 444);
            Controls.Add(lblBaslik);
            Controls.Add(lblAciklama);
            Controls.Add(memoYanit);
            Controls.Add(lblNot);
            Controls.Add(btnKopyala);
            Controls.Add(btnKapat);
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(520, 360);
            Name = "YapayZekaYanitForm";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Yapay zeka";
            ((System.ComponentModel.ISupportInitialize)memoYanit.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.MemoEdit memoYanit;
        private DevExpress.XtraEditors.LabelControl lblNot;
        private DevExpress.XtraEditors.SimpleButton btnKopyala;
        private DevExpress.XtraEditors.SimpleButton btnKapat;
    }
}
