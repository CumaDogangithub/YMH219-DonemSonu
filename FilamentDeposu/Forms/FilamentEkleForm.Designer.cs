namespace FilamentDeposu.Forms
{
    partial class FilamentEkleForm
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
            pnlFormKart = new DevExpress.XtraEditors.PanelControl();
            lblBolumFilament = new DevExpress.XtraEditors.LabelControl();
            lblBolumRenk = new DevExpress.XtraEditors.LabelControl();
            lblBolumAgirlik = new DevExpress.XtraEditors.LabelControl();
            lblBolumDiger = new DevExpress.XtraEditors.LabelControl();
            lblDurumMesaji = new DevExpress.XtraEditors.LabelControl();
            lblMarka = new DevExpress.XtraEditors.LabelControl();
            cmbMarka = new DevExpress.XtraEditors.ComboBoxEdit();
            lblMalzeme = new DevExpress.XtraEditors.LabelControl();
            cmbMalzeme = new DevExpress.XtraEditors.ComboBoxEdit();
            lblRenk = new DevExpress.XtraEditors.LabelControl();
            popRenk = new DevExpress.XtraEditors.PopupContainerEdit();
            popRenkPaneli = new DevExpress.XtraEditors.PopupContainerControl();
            lblRenkAdi = new DevExpress.XtraEditors.LabelControl();
            txtRenkAdi = new DevExpress.XtraEditors.TextEdit();
            lblToplam = new DevExpress.XtraEditors.LabelControl();
            spnToplam = new DevExpress.XtraEditors.SpinEdit();
            flpBoyutlar = new System.Windows.Forms.FlowLayoutPanel();
            btnBoyut250 = new DevExpress.XtraEditors.SimpleButton();
            btnBoyut500 = new DevExpress.XtraEditors.SimpleButton();
            btnBoyut1000 = new DevExpress.XtraEditors.SimpleButton();
            btnBoyut2000 = new DevExpress.XtraEditors.SimpleButton();
            lblKalan = new DevExpress.XtraEditors.LabelControl();
            spnKalan = new DevExpress.XtraEditors.SpinEdit();
            trkKalan = new DevExpress.XtraEditors.TrackBarControl();
            lblKonum = new DevExpress.XtraEditors.LabelControl();
            btnKonumRaf = new DevExpress.XtraEditors.CheckButton();
            btnKonumHarici = new DevExpress.XtraEditors.CheckButton();
            btnKonumAms = new DevExpress.XtraEditors.CheckButton();
            cmbAmsYuvasi = new DevExpress.XtraEditors.ImageComboBoxEdit();
            lblAdet = new DevExpress.XtraEditors.LabelControl();
            spnAdet = new DevExpress.XtraEditors.SpinEdit();
            lblNot = new DevExpress.XtraEditors.LabelControl();
            txtNot = new DevExpress.XtraEditors.TextEdit();
            lblOnizleme = new DevExpress.XtraEditors.LabelControl();
            pnlOnizlemeYeri = new System.Windows.Forms.Panel();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)pnlFormKart).BeginInit();
            pnlFormKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cmbMarka.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbMalzeme.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)popRenk.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)popRenkPaneli).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtRenkAdi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnToplam.Properties).BeginInit();
            flpBoyutlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)spnKalan.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkKalan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkKalan.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbAmsYuvasi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnAdet.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtNot.Properties).BeginInit();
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
            lblBaslik.Text = "Yeni makara";
            //
            // lblAciklama
            //
            lblAciklama.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblAciklama.Appearance.Options.UseForeColor = true;
            lblAciklama.Location = new System.Drawing.Point(24, 50);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.TabIndex = 1;
            lblAciklama.Text = "Bilgileri doldur; sağda makaranın listede nasıl görüneceğini görürsün.";
            // 
            // pnlFormKart  (sol taraftaki beyaz kart; alanlar bunun içinde)
            // 
            pnlFormKart.Appearance.BackColor = System.Drawing.Color.White;
            pnlFormKart.Appearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            pnlFormKart.Appearance.Options.UseBackColor = true;
            pnlFormKart.Appearance.Options.UseBorderColor = true;
            pnlFormKart.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            pnlFormKart.Controls.Add(lblBolumFilament);
            pnlFormKart.Controls.Add(lblMarka);
            pnlFormKart.Controls.Add(cmbMarka);
            pnlFormKart.Controls.Add(lblMalzeme);
            pnlFormKart.Controls.Add(cmbMalzeme);
            pnlFormKart.Controls.Add(lblBolumRenk);
            pnlFormKart.Controls.Add(lblRenk);
            pnlFormKart.Controls.Add(popRenk);
            pnlFormKart.Controls.Add(lblRenkAdi);
            pnlFormKart.Controls.Add(txtRenkAdi);
            pnlFormKart.Controls.Add(lblBolumAgirlik);
            pnlFormKart.Controls.Add(lblToplam);
            pnlFormKart.Controls.Add(spnToplam);
            pnlFormKart.Controls.Add(flpBoyutlar);
            pnlFormKart.Controls.Add(lblKalan);
            pnlFormKart.Controls.Add(spnKalan);
            pnlFormKart.Controls.Add(trkKalan);
            pnlFormKart.Controls.Add(lblBolumDiger);
            pnlFormKart.Controls.Add(lblKonum);
            pnlFormKart.Controls.Add(btnKonumRaf);
            pnlFormKart.Controls.Add(btnKonumHarici);
            pnlFormKart.Controls.Add(btnKonumAms);
            pnlFormKart.Controls.Add(cmbAmsYuvasi);
            pnlFormKart.Controls.Add(lblAdet);
            pnlFormKart.Controls.Add(spnAdet);
            pnlFormKart.Controls.Add(lblNot);
            pnlFormKart.Controls.Add(txtNot);
            pnlFormKart.Location = new System.Drawing.Point(20, 80);
            pnlFormKart.Name = "pnlFormKart";
            pnlFormKart.Size = new System.Drawing.Size(468, 478);
            pnlFormKart.TabIndex = 2;
            //
            // lblBolumFilament
            //
            lblBolumFilament.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            lblBolumFilament.Appearance.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            lblBolumFilament.Appearance.Options.UseFont = true;
            lblBolumFilament.Appearance.Options.UseForeColor = true;
            lblBolumFilament.Location = new System.Drawing.Point(16, 14);
            lblBolumFilament.Name = "lblBolumFilament";
            lblBolumFilament.TabIndex = 30;
            lblBolumFilament.Text = "FİLAMENT";
            //
            // lblBolumRenk
            //
            lblBolumRenk.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            lblBolumRenk.Appearance.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            lblBolumRenk.Appearance.Options.UseFont = true;
            lblBolumRenk.Appearance.Options.UseForeColor = true;
            lblBolumRenk.Location = new System.Drawing.Point(16, 100);
            lblBolumRenk.Name = "lblBolumRenk";
            lblBolumRenk.TabIndex = 31;
            lblBolumRenk.Text = "RENK";
            //
            // lblBolumAgirlik
            //
            lblBolumAgirlik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            lblBolumAgirlik.Appearance.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            lblBolumAgirlik.Appearance.Options.UseFont = true;
            lblBolumAgirlik.Appearance.Options.UseForeColor = true;
            lblBolumAgirlik.Location = new System.Drawing.Point(16, 190);
            lblBolumAgirlik.Name = "lblBolumAgirlik";
            lblBolumAgirlik.TabIndex = 32;
            lblBolumAgirlik.Text = "AĞIRLIK";
            //
            // lblBolumDiger
            //
            lblBolumDiger.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            lblBolumDiger.Appearance.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            lblBolumDiger.Appearance.Options.UseFont = true;
            lblBolumDiger.Appearance.Options.UseForeColor = true;
            lblBolumDiger.Location = new System.Drawing.Point(16, 334);
            lblBolumDiger.Name = "lblBolumDiger";
            lblBolumDiger.TabIndex = 33;
            lblBolumDiger.Text = "KONUM VE NOT";
            //
            // lblMarka
            //
            lblMarka.Location = new System.Drawing.Point(16, 38);
            lblMarka.Name = "lblMarka";
            lblMarka.TabIndex = 2;
            lblMarka.Text = "Marka";
            //
            // cmbMarka
            //
            cmbMarka.Location = new System.Drawing.Point(16, 56);
            cmbMarka.Name = "cmbMarka";
            cmbMarka.Properties.NullValuePrompt = "Marka seç";
            cmbMarka.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbMarka.Size = new System.Drawing.Size(210, 28);
            cmbMarka.TabIndex = 3;
            cmbMarka.ButtonClick += cmbMarka_ButtonClick;
            cmbMarka.EditValueChanged += cmbMarka_EditValueChanged;
            //
            // lblMalzeme
            //
            lblMalzeme.Location = new System.Drawing.Point(242, 38);
            lblMalzeme.Name = "lblMalzeme";
            lblMalzeme.TabIndex = 4;
            lblMalzeme.Text = "Malzeme";
            //
            // cmbMalzeme
            //
            cmbMalzeme.Enabled = false;
            cmbMalzeme.Location = new System.Drawing.Point(242, 56);
            cmbMalzeme.Name = "cmbMalzeme";
            cmbMalzeme.Properties.NullValuePrompt = "Önce marka seç";
            cmbMalzeme.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbMalzeme.Size = new System.Drawing.Size(210, 28);
            cmbMalzeme.TabIndex = 5;
            cmbMalzeme.ButtonClick += cmbMalzeme_ButtonClick;
            cmbMalzeme.EditValueChanged += cmbMalzeme_EditValueChanged;
            //
            // lblRenk
            //
            lblRenk.Location = new System.Drawing.Point(16, 124);
            lblRenk.Name = "lblRenk";
            lblRenk.TabIndex = 6;
            lblRenk.Text = "Renk";
            //
            // popRenk  (tıklayınca hex renk seçici açılır)
            //
            popRenk.Location = new System.Drawing.Point(16, 142);
            popRenk.Name = "popRenk";
            popRenk.Properties.CloseOnOuterMouseClick = true;
            popRenk.Properties.NullValuePrompt = "Renk seç";
            popRenk.Properties.PopupControl = popRenkPaneli;
            popRenk.Properties.ShowPopupCloseButton = false;
            popRenk.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            popRenk.Size = new System.Drawing.Size(210, 28);
            popRenk.TabIndex = 7;
            popRenk.QueryPopUp += popRenk_QueryPopUp;
            popRenk.QueryDisplayText += popRenk_QueryDisplayText;
            popRenk.QueryResultValue += popRenk_QueryResultValue;
            //
            // popRenkPaneli  (HexRenkSecici kodla buraya eklenir; çalışırken yalnız açılır pencerede görünür)
            //
            popRenkPaneli.Location = new System.Drawing.Point(508, 104);
            popRenkPaneli.Name = "popRenkPaneli";
            popRenkPaneli.Size = new System.Drawing.Size(300, 372);
            popRenkPaneli.TabIndex = 40;
            //
            // lblKonum
            //
            lblKonum.Location = new System.Drawing.Point(16, 358);
            lblKonum.Name = "lblKonum";
            lblKonum.TabIndex = 20;
            lblKonum.Text = "Makara nerede?";
            //
            // btnKonumRaf
            //
            btnKonumRaf.Checked = true;
            btnKonumRaf.GroupIndex = 1;
            btnKonumRaf.Location = new System.Drawing.Point(16, 376);
            btnKonumRaf.Name = "btnKonumRaf";
            btnKonumRaf.Size = new System.Drawing.Size(76, 28);
            btnKonumRaf.TabIndex = 21;
            btnKonumRaf.Text = "Rafta";
            btnKonumRaf.CheckedChanged += konum_CheckedChanged;
            //
            // btnKonumHarici
            //
            btnKonumHarici.GroupIndex = 1;
            btnKonumHarici.Location = new System.Drawing.Point(96, 376);
            btnKonumHarici.Name = "btnKonumHarici";
            btnKonumHarici.Size = new System.Drawing.Size(76, 28);
            btnKonumHarici.TabIndex = 22;
            btnKonumHarici.Text = "Harici";
            btnKonumHarici.ToolTip = "Yazıcının harici makara tutucusunda";
            btnKonumHarici.CheckedChanged += konum_CheckedChanged;
            //
            // btnKonumAms
            //
            btnKonumAms.GroupIndex = 1;
            btnKonumAms.Location = new System.Drawing.Point(176, 376);
            btnKonumAms.Name = "btnKonumAms";
            btnKonumAms.Size = new System.Drawing.Size(76, 28);
            btnKonumAms.TabIndex = 23;
            btnKonumAms.Text = "AMS";
            btnKonumAms.ToolTip = "AMS ünitesindeki bir yuvada";
            btnKonumAms.CheckedChanged += konum_CheckedChanged;
            //
            // cmbAmsYuvasi
            //
            cmbAmsYuvasi.Enabled = false;
            cmbAmsYuvasi.Location = new System.Drawing.Point(262, 376);
            cmbAmsYuvasi.Name = "cmbAmsYuvasi";
            cmbAmsYuvasi.Properties.NullValuePrompt = "AMS yuvası seç";
            cmbAmsYuvasi.Size = new System.Drawing.Size(190, 28);
            cmbAmsYuvasi.TabIndex = 24;
            cmbAmsYuvasi.EditValueChanged += alan_DegerDegisti;
            //
            // lblRenkAdi
            //
            lblRenkAdi.Location = new System.Drawing.Point(242, 124);
            lblRenkAdi.Name = "lblRenkAdi";
            lblRenkAdi.TabIndex = 8;
            lblRenkAdi.Text = "Renk adı (isteğe bağlı)";
            //
            // txtRenkAdi
            //
            txtRenkAdi.Location = new System.Drawing.Point(242, 142);
            txtRenkAdi.Name = "txtRenkAdi";
            txtRenkAdi.Properties.MaxLength = 30;
            txtRenkAdi.Properties.NullValuePrompt = "ör. Gece Mavisi";
            txtRenkAdi.Size = new System.Drawing.Size(210, 28);
            txtRenkAdi.TabIndex = 9;
            txtRenkAdi.EditValueChanged += alan_DegerDegisti;
            //
            // lblToplam
            //
            lblToplam.Location = new System.Drawing.Point(16, 214);
            lblToplam.Name = "lblToplam";
            lblToplam.TabIndex = 12;
            lblToplam.Text = "Makara boyutu (toplam net, g)";
            //
            // spnToplam
            //
            spnToplam.EditValue = new decimal(new int[] { 1000, 0, 0, 0 });
            spnToplam.Location = new System.Drawing.Point(16, 232);
            spnToplam.Name = "spnToplam";
            spnToplam.Properties.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            spnToplam.Properties.MaxValue = new decimal(new int[] { 10000, 0, 0, 0 });
            spnToplam.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            spnToplam.Size = new System.Drawing.Size(120, 28);
            spnToplam.TabIndex = 13;
            spnToplam.EditValueChanged += spnToplam_EditValueChanged;
            //
            // flpBoyutlar  (hazır makara boyutları)
            //
            flpBoyutlar.BackColor = System.Drawing.Color.Transparent;
            flpBoyutlar.Controls.Add(btnBoyut250);
            flpBoyutlar.Controls.Add(btnBoyut500);
            flpBoyutlar.Controls.Add(btnBoyut1000);
            flpBoyutlar.Controls.Add(btnBoyut2000);
            flpBoyutlar.Location = new System.Drawing.Point(146, 231);
            flpBoyutlar.Name = "flpBoyutlar";
            flpBoyutlar.Size = new System.Drawing.Size(310, 32);
            flpBoyutlar.TabIndex = 14;
            flpBoyutlar.WrapContents = false;
            //
            // btnBoyut250
            //
            btnBoyut250.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            btnBoyut250.Name = "btnBoyut250";
            btnBoyut250.Size = new System.Drawing.Size(70, 28);
            btnBoyut250.TabIndex = 0;
            btnBoyut250.Tag = "250";
            btnBoyut250.Text = "250 g";
            btnBoyut250.Click += btnBoyut_Click;
            //
            // btnBoyut500
            //
            btnBoyut500.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            btnBoyut500.Name = "btnBoyut500";
            btnBoyut500.Size = new System.Drawing.Size(70, 28);
            btnBoyut500.TabIndex = 1;
            btnBoyut500.Tag = "500";
            btnBoyut500.Text = "500 g";
            btnBoyut500.Click += btnBoyut_Click;
            //
            // btnBoyut1000
            //
            btnBoyut1000.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            btnBoyut1000.Name = "btnBoyut1000";
            btnBoyut1000.Size = new System.Drawing.Size(70, 28);
            btnBoyut1000.TabIndex = 2;
            btnBoyut1000.Tag = "1000";
            btnBoyut1000.Text = "1 kg";
            btnBoyut1000.Click += btnBoyut_Click;
            //
            // btnBoyut2000
            //
            btnBoyut2000.Margin = new System.Windows.Forms.Padding(0);
            btnBoyut2000.Name = "btnBoyut2000";
            btnBoyut2000.Size = new System.Drawing.Size(70, 28);
            btnBoyut2000.TabIndex = 3;
            btnBoyut2000.Tag = "2000";
            btnBoyut2000.Text = "2 kg";
            btnBoyut2000.Click += btnBoyut_Click;
            //
            // lblKalan
            //
            lblKalan.Location = new System.Drawing.Point(16, 272);
            lblKalan.Name = "lblKalan";
            lblKalan.TabIndex = 15;
            lblKalan.Text = "Kalan filament (g)";
            //
            // spnKalan
            //
            spnKalan.EditValue = new decimal(new int[] { 1000, 0, 0, 0 });
            spnKalan.Location = new System.Drawing.Point(16, 290);
            spnKalan.Name = "spnKalan";
            spnKalan.Properties.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            spnKalan.Properties.MaxValue = new decimal(new int[] { 10000, 0, 0, 0 });
            spnKalan.Size = new System.Drawing.Size(120, 28);
            spnKalan.TabIndex = 16;
            spnKalan.EditValueChanged += spnKalan_EditValueChanged;
            //
            // trkKalan  (kalan grama kaydırıcı)
            //
            trkKalan.EditValue = 1000;
            trkKalan.Location = new System.Drawing.Point(140, 286);
            trkKalan.Name = "trkKalan";
            trkKalan.Properties.Appearance.BackColor = System.Drawing.Color.White;
            trkKalan.Properties.Appearance.Options.UseBackColor = true;
            trkKalan.Properties.LargeChange = 100;
            trkKalan.Properties.Maximum = 1000;
            trkKalan.Properties.SmallChange = 10;
            trkKalan.Properties.TickStyle = System.Windows.Forms.TickStyle.None;
            trkKalan.Size = new System.Drawing.Size(316, 36);
            trkKalan.TabIndex = 17;
            trkKalan.Value = 1000;
            trkKalan.EditValueChanged += trkKalan_EditValueChanged;
            //
            // lblAdet
            //
            lblAdet.Location = new System.Drawing.Point(16, 416);
            lblAdet.Name = "lblAdet";
            lblAdet.TabIndex = 20;
            lblAdet.Text = "Adet";
            //
            // spnAdet
            //
            spnAdet.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
            spnAdet.Location = new System.Drawing.Point(16, 434);
            spnAdet.Name = "spnAdet";
            spnAdet.Properties.IsFloatValue = false;
            spnAdet.Properties.MaxValue = new decimal(new int[] { 20, 0, 0, 0 });
            spnAdet.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            spnAdet.Size = new System.Drawing.Size(80, 28);
            spnAdet.TabIndex = 21;
            //
            // lblNot
            //
            lblNot.Location = new System.Drawing.Point(110, 416);
            lblNot.Name = "lblNot";
            lblNot.TabIndex = 22;
            lblNot.Text = "Not (en fazla 50 karakter)";
            //
            // txtNot
            //
            txtNot.Location = new System.Drawing.Point(110, 434);
            txtNot.Name = "txtNot";
            txtNot.Properties.MaxLength = 50;
            txtNot.Properties.NullValuePrompt = "ör. kuru kutuda, nem alıcılı";
            txtNot.Size = new System.Drawing.Size(342, 28);
            txtNot.TabIndex = 23;
            txtNot.EditValueChanged += alan_DegerDegisti;
            //
            // lblOnizleme
            //
            lblOnizleme.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            lblOnizleme.Appearance.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            lblOnizleme.Appearance.Options.UseFont = true;
            lblOnizleme.Appearance.Options.UseForeColor = true;
            lblOnizleme.Location = new System.Drawing.Point(510, 84);
            lblOnizleme.Name = "lblOnizleme";
            lblOnizleme.TabIndex = 24;
            lblOnizleme.Text = "ÖNİZLEME";
            //
            // pnlOnizlemeYeri  (MakaraOnizleme kartı FilamentEkleForm.cs içinde buraya eklenir)
            //
            pnlOnizlemeYeri.BackColor = System.Drawing.Color.Transparent;
            pnlOnizlemeYeri.Location = new System.Drawing.Point(508, 104);
            pnlOnizlemeYeri.Name = "pnlOnizlemeYeri";
            pnlOnizlemeYeri.Size = new System.Drawing.Size(292, 454);
            pnlOnizlemeYeri.TabIndex = 25;
            //
            // lblDurumMesaji  (neyin eksik olduğunu söyler)
            //
            lblDurumMesaji.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblDurumMesaji.ImageAlignToText = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            lblDurumMesaji.IndentBetweenImageAndText = 6;
            lblDurumMesaji.Appearance.Options.UseTextOptions = true;
            lblDurumMesaji.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblDurumMesaji.Location = new System.Drawing.Point(24, 570);
            lblDurumMesaji.Name = "lblDurumMesaji";
            lblDurumMesaji.Size = new System.Drawing.Size(540, 36);
            lblDurumMesaji.TabIndex = 28;
            //
            // btnVazgec
            //
            btnVazgec.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnVazgec.Location = new System.Drawing.Point(588, 570);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new System.Drawing.Size(100, 36);
            btnVazgec.TabIndex = 26;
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
            btnKaydet.Enabled = false;
            btnKaydet.Location = new System.Drawing.Point(696, 570);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(104, 36);
            btnKaydet.TabIndex = 27;
            btnKaydet.Text = "Ekle";
            btnKaydet.Click += btnKaydet_Click;
            //
            // FilamentEkleForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            CancelButton = btnVazgec;
            ClientSize = new System.Drawing.Size(820, 622);
            Controls.Add(lblBaslik);
            Controls.Add(lblAciklama);
            Controls.Add(lblOnizleme);
            Controls.Add(pnlFormKart);
            Controls.Add(popRenkPaneli);
            Controls.Add(pnlOnizlemeYeri);
            Controls.Add(lblDurumMesaji);
            Controls.Add(btnVazgec);
            Controls.Add(btnKaydet);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FilamentEkleForm";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Yeni Makara";
            ((System.ComponentModel.ISupportInitialize)pnlFormKart).EndInit();
            pnlFormKart.ResumeLayout(false);
            pnlFormKart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cmbMarka.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbMalzeme.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)popRenk.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)popRenkPaneli).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtRenkAdi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnToplam.Properties).EndInit();
            flpBoyutlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)spnKalan.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkKalan.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkKalan).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbAmsYuvasi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnAdet.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtNot.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.LabelControl lblMarka;
        private DevExpress.XtraEditors.ComboBoxEdit cmbMarka;
        private DevExpress.XtraEditors.LabelControl lblMalzeme;
        private DevExpress.XtraEditors.ComboBoxEdit cmbMalzeme;
        private DevExpress.XtraEditors.LabelControl lblRenk;
        private DevExpress.XtraEditors.PopupContainerEdit popRenk;
        private DevExpress.XtraEditors.PopupContainerControl popRenkPaneli;
        private DevExpress.XtraEditors.LabelControl lblRenkAdi;
        private DevExpress.XtraEditors.TextEdit txtRenkAdi;
        private DevExpress.XtraEditors.LabelControl lblToplam;
        private DevExpress.XtraEditors.SpinEdit spnToplam;
        private System.Windows.Forms.FlowLayoutPanel flpBoyutlar;
        private DevExpress.XtraEditors.SimpleButton btnBoyut250;
        private DevExpress.XtraEditors.SimpleButton btnBoyut500;
        private DevExpress.XtraEditors.SimpleButton btnBoyut1000;
        private DevExpress.XtraEditors.SimpleButton btnBoyut2000;
        private DevExpress.XtraEditors.LabelControl lblKalan;
        private DevExpress.XtraEditors.SpinEdit spnKalan;
        private DevExpress.XtraEditors.TrackBarControl trkKalan;
        private DevExpress.XtraEditors.LabelControl lblKonum;
        private DevExpress.XtraEditors.CheckButton btnKonumRaf;
        private DevExpress.XtraEditors.CheckButton btnKonumHarici;
        private DevExpress.XtraEditors.CheckButton btnKonumAms;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbAmsYuvasi;
        private DevExpress.XtraEditors.LabelControl lblAdet;
        private DevExpress.XtraEditors.SpinEdit spnAdet;
        private DevExpress.XtraEditors.LabelControl lblNot;
        private DevExpress.XtraEditors.TextEdit txtNot;
        private DevExpress.XtraEditors.LabelControl lblOnizleme;
        private System.Windows.Forms.Panel pnlOnizlemeYeri;
        private DevExpress.XtraEditors.PanelControl pnlFormKart;
        private DevExpress.XtraEditors.LabelControl lblBolumFilament;
        private DevExpress.XtraEditors.LabelControl lblBolumRenk;
        private DevExpress.XtraEditors.LabelControl lblBolumAgirlik;
        private DevExpress.XtraEditors.LabelControl lblBolumDiger;
        private DevExpress.XtraEditors.LabelControl lblDurumMesaji;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
    }
}
