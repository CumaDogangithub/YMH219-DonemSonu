namespace FilamentDeposu
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlBaslik = new DevExpress.XtraEditors.PanelControl();
            flpAksiyonlar = new FlowLayoutPanel();
            btnYeniMakara = new DevExpress.XtraEditors.SimpleButton();
            btnGecmis = new DevExpress.XtraEditors.SimpleButton();
            btnRaporlar = new DevExpress.XtraEditors.SimpleButton();
            btnAsistan = new DevExpress.XtraEditors.SimpleButton();
            btnDisaAktar = new DevExpress.XtraEditors.SimpleButton();
            btnYenile = new DevExpress.XtraEditors.SimpleButton();
            btnYetecekMi = new DevExpress.XtraEditors.SimpleButton();
            btnAyarlar = new DevExpress.XtraEditors.SimpleButton();
            lblAltBaslik = new DevExpress.XtraEditors.LabelControl();
            lblUygulama = new DevExpress.XtraEditors.LabelControl();
            tlpOzet = new TableLayoutPanel();
            pnlYaziciYeri = new Panel();
            pnlDetay = new DevExpress.XtraEditors.PanelControl();
            pnlDetayKart = new DevExpress.XtraEditors.PanelControl();
            gridSonBaskilar = new DevExpress.XtraGrid.GridControl();
            gridViewSonBaskilar = new DevExpress.XtraGrid.Views.Grid.GridView();
            colSBModel = new DevExpress.XtraGrid.Columns.GridColumn();
            colSBGram = new DevExpress.XtraGrid.Columns.GridColumn();
            colSBTarih = new DevExpress.XtraGrid.Columns.GridColumn();
            tlpDetayButonlar = new TableLayoutPanel();
            btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            btnYaziciDegistir = new DevExpress.XtraEditors.SimpleButton();
            btnAyniEkle = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            lblSonBaskilar = new DevExpress.XtraEditors.LabelControl();
            pnlOnizlemeYeri = new Panel();
            lblDetayBaslik = new DevExpress.XtraEditors.LabelControl();
            pnlListe = new DevExpress.XtraEditors.PanelControl();
            gridMakaralar = new DevExpress.XtraGrid.GridControl();
            gridViewMakaralar = new DevExpress.XtraGrid.Views.Grid.GridView();
            colRenk = new DevExpress.XtraGrid.Columns.GridColumn();
            colFilament = new DevExpress.XtraGrid.Columns.GridColumn();
            colRenkAdi = new DevExpress.XtraGrid.Columns.GridColumn();
            colKalan = new DevExpress.XtraGrid.Columns.GridColumn();
            colDoluluk = new DevExpress.XtraGrid.Columns.GridColumn();
            colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            colXMarka = new DevExpress.XtraGrid.Columns.GridColumn();
            colXMalzeme = new DevExpress.XtraGrid.Columns.GridColumn();
            colXCap = new DevExpress.XtraGrid.Columns.GridColumn();
            colXToplam = new DevExpress.XtraGrid.Columns.GridColumn();
            colXNot = new DevExpress.XtraGrid.Columns.GridColumn();
            colXEklenme = new DevExpress.XtraGrid.Columns.GridColumn();
            pnlListeUst = new DevExpress.XtraEditors.PanelControl();
            flpListeAraclari = new FlowLayoutPanel();
            searchMakara = new DevExpress.XtraEditors.SearchControl();
            cmbMalzemeFiltre = new DevExpress.XtraEditors.ComboBoxEdit();
            lblListe = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)pnlBaslik).BeginInit();
            pnlBaslik.SuspendLayout();
            flpAksiyonlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlDetay).BeginInit();
            pnlDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlDetayKart).BeginInit();
            pnlDetayKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridSonBaskilar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewSonBaskilar).BeginInit();
            tlpDetayButonlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlListe).BeginInit();
            pnlListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridMakaralar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewMakaralar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlListeUst).BeginInit();
            pnlListeUst.SuspendLayout();
            flpListeAraclari.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)searchMakara.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbMalzemeFiltre.Properties).BeginInit();
            SuspendLayout();
            // 
            // pnlBaslik
            // 
            pnlBaslik.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlBaslik.Controls.Add(flpAksiyonlar);
            pnlBaslik.Controls.Add(lblAltBaslik);
            pnlBaslik.Controls.Add(lblUygulama);
            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Location = new Point(16, 16);
            pnlBaslik.Name = "pnlBaslik";
            pnlBaslik.Size = new Size(1248, 66);
            pnlBaslik.TabIndex = 0;
            // 
            // flpAksiyonlar
            // 
            flpAksiyonlar.AutoSize = true;
            flpAksiyonlar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpAksiyonlar.BackColor = Color.Transparent;
            flpAksiyonlar.Controls.Add(btnYeniMakara);
            flpAksiyonlar.Controls.Add(btnYetecekMi);
            flpAksiyonlar.Controls.Add(btnGecmis);
            flpAksiyonlar.Controls.Add(btnAsistan);
            flpAksiyonlar.Controls.Add(btnRaporlar);
            flpAksiyonlar.Controls.Add(btnDisaAktar);
            flpAksiyonlar.Controls.Add(btnYenile);
            flpAksiyonlar.Controls.Add(btnAyarlar);
            flpAksiyonlar.Dock = DockStyle.Right;
            flpAksiyonlar.FlowDirection = FlowDirection.RightToLeft;
            flpAksiyonlar.Location = new Point(366, 0);
            flpAksiyonlar.Name = "flpAksiyonlar";
            flpAksiyonlar.Size = new Size(882, 66);
            flpAksiyonlar.TabIndex = 2;
            flpAksiyonlar.WrapContents = false;
            // 
            // btnYeniMakara
            // 
            btnYeniMakara.Appearance.BackColor = Color.FromArgb(249, 115, 22);
            btnYeniMakara.Appearance.Font = new Font("Segoe UI Semibold", 9.5F);
            btnYeniMakara.Appearance.ForeColor = Color.White;
            btnYeniMakara.Appearance.Options.UseBackColor = true;
            btnYeniMakara.Appearance.Options.UseFont = true;
            btnYeniMakara.Appearance.Options.UseForeColor = true;
            btnYeniMakara.Location = new Point(736, 14);
            btnYeniMakara.Margin = new Padding(8, 14, 0, 0);
            btnYeniMakara.Name = "btnYeniMakara";
            btnYeniMakara.Size = new Size(146, 36);
            btnYeniMakara.TabIndex = 0;
            btnYeniMakara.Text = "Yeni Makara";
            btnYeniMakara.Click += btnYeniMakara_Click;
            // 
            // btnGecmis
            // 
            btnGecmis.Location = new Point(428, 14);
            btnGecmis.Margin = new Padding(8, 14, 0, 0);
            btnGecmis.Name = "btnGecmis";
            btnGecmis.Size = new Size(142, 36);
            btnGecmis.TabIndex = 2;
            btnGecmis.Text = "Baskı Geçmişi";
            btnGecmis.Click += btnGecmis_Click;
            // 
            // btnRaporlar
            // 
            btnRaporlar.Location = new Point(308, 14);
            btnRaporlar.Margin = new Padding(8, 14, 0, 0);
            btnRaporlar.Name = "btnRaporlar";
            btnRaporlar.Size = new Size(112, 36);
            btnRaporlar.TabIndex = 3;
            btnRaporlar.Text = "Raporlar";
            btnRaporlar.ToolTip = "Aylık harcanan filament, malzeme ve renk dağılımı, başarısız baskı oranı";
            btnRaporlar.Click += btnRaporlar_Click;
            // 
            // btnAsistan
            // 
            btnAsistan.Location = new Point(428, 14);
            btnAsistan.Margin = new Padding(8, 14, 0, 0);
            btnAsistan.Name = "btnAsistan";
            btnAsistan.Size = new Size(110, 36);
            btnAsistan.TabIndex = 7;
            btnAsistan.Text = "Asistan";
            btnAsistan.ToolTip = "Makaraların ve baskıların hakkında yapay zekaya soru sor";
            btnAsistan.Click += btnAsistan_Click;
            // 
            // btnDisaAktar
            // 
            btnDisaAktar.Location = new Point(162, 14);
            btnDisaAktar.Margin = new Padding(8, 14, 0, 0);
            btnDisaAktar.Name = "btnDisaAktar";
            btnDisaAktar.Size = new Size(138, 36);
            btnDisaAktar.TabIndex = 4;
            btnDisaAktar.Text = "Excel'e Aktar";
            btnDisaAktar.Click += btnDisaAktar_Click;
            // 
            // btnYenile
            // 
            btnYenile.Location = new Point(56, 14);
            btnYenile.Margin = new Padding(8, 14, 0, 0);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(98, 36);
            btnYenile.TabIndex = 5;
            btnYenile.Text = "Yenile";
            btnYenile.Click += btnYenile_Click;
            // 
            // btnYetecekMi
            // 
            btnYetecekMi.Appearance.Font = new Font("Segoe UI Semibold", 9.5F);
            btnYetecekMi.Appearance.ForeColor = Color.FromArgb(234, 88, 12);
            btnYetecekMi.Appearance.Options.UseFont = true;
            btnYetecekMi.Appearance.Options.UseForeColor = true;
            btnYetecekMi.Location = new Point(578, 14);
            btnYetecekMi.Margin = new Padding(8, 14, 0, 0);
            btnYetecekMi.Name = "btnYetecekMi";
            btnYetecekMi.Size = new Size(150, 36);
            btnYetecekMi.TabIndex = 1;
            btnYetecekMi.Text = "Yetecek mi?";
            btnYetecekMi.ToolTip = "Basacağın modele makaraların yeter mi? Baskıyı kaydet, gramları düş.";
            btnYetecekMi.Click += btnYetecekMi_Click;
            // 
            // btnAyarlar
            // 
            btnAyarlar.Location = new Point(8, 14);
            btnAyarlar.Margin = new Padding(8, 14, 0, 0);
            btnAyarlar.Name = "btnAyarlar";
            btnAyarlar.Size = new Size(40, 36);
            btnAyarlar.TabIndex = 6;
            btnAyarlar.ToolTip = "Ayarlar";
            btnAyarlar.Click += btnAyarlar_Click;
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.Appearance.ForeColor = Color.FromArgb(107, 114, 128);
            lblAltBaslik.Appearance.Options.UseForeColor = true;
            lblAltBaslik.Location = new Point(46, 40);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(160, 13);
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "Bambu Lab makara ve baskı takibi";
            // 
            // lblUygulama
            // 
            lblUygulama.Appearance.Font = new Font("Segoe UI Semibold", 16F);
            lblUygulama.Appearance.ForeColor = Color.FromArgb(31, 41, 55);
            lblUygulama.Appearance.Options.UseFont = true;
            lblUygulama.Appearance.Options.UseForeColor = true;
            lblUygulama.ImageAlignToText = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            lblUygulama.IndentBetweenImageAndText = 10;
            lblUygulama.Location = new Point(0, 4);
            lblUygulama.Name = "lblUygulama";
            lblUygulama.Size = new Size(161, 30);
            lblUygulama.TabIndex = 0;
            lblUygulama.Text = "Filament Deposu";
            // 
            // tlpOzet
            // 
            tlpOzet.BackColor = Color.Transparent;
            tlpOzet.ColumnCount = 4;
            tlpOzet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpOzet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpOzet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpOzet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpOzet.Dock = DockStyle.Top;
            tlpOzet.Location = new Point(16, 82);
            tlpOzet.Name = "tlpOzet";
            tlpOzet.Padding = new Padding(0, 6, 0, 10);
            tlpOzet.RowCount = 1;
            tlpOzet.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpOzet.Size = new Size(1248, 112);
            tlpOzet.TabIndex = 1;
            // 
            // pnlYaziciYeri
            // 
            pnlYaziciYeri.BackColor = Color.Transparent;
            pnlYaziciYeri.Dock = DockStyle.Top;
            pnlYaziciYeri.Location = new Point(16, 194);
            pnlYaziciYeri.Name = "pnlYaziciYeri";
            pnlYaziciYeri.Padding = new Padding(0, 0, 0, 12);
            pnlYaziciYeri.Size = new Size(1248, 96);
            pnlYaziciYeri.TabIndex = 4;
            // 
            // pnlDetay
            // 
            pnlDetay.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlDetay.Controls.Add(pnlDetayKart);
            pnlDetay.Dock = DockStyle.Right;
            pnlDetay.Location = new Point(888, 290);
            pnlDetay.Name = "pnlDetay";
            pnlDetay.Padding = new Padding(16, 0, 0, 0);
            pnlDetay.Size = new Size(376, 554);
            pnlDetay.TabIndex = 3;
            // 
            // pnlDetayKart
            // 
            pnlDetayKart.Appearance.BackColor = Color.White;
            pnlDetayKart.Appearance.BorderColor = Color.FromArgb(229, 231, 235);
            pnlDetayKart.Appearance.Options.UseBackColor = true;
            pnlDetayKart.Appearance.Options.UseBorderColor = true;
            pnlDetayKart.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            pnlDetayKart.Controls.Add(gridSonBaskilar);
            pnlDetayKart.Controls.Add(tlpDetayButonlar);
            pnlDetayKart.Controls.Add(lblSonBaskilar);
            pnlDetayKart.Controls.Add(pnlOnizlemeYeri);
            pnlDetayKart.Controls.Add(lblDetayBaslik);
            pnlDetayKart.Dock = DockStyle.Fill;
            pnlDetayKart.Location = new Point(16, 0);
            pnlDetayKart.Name = "pnlDetayKart";
            pnlDetayKart.Padding = new Padding(14, 12, 14, 14);
            pnlDetayKart.Size = new Size(360, 590);
            pnlDetayKart.TabIndex = 0;
            // 
            // gridSonBaskilar
            // 
            gridSonBaskilar.Dock = DockStyle.Fill;
            gridSonBaskilar.Location = new Point(16, 408);
            gridSonBaskilar.MainView = gridViewSonBaskilar;
            gridSonBaskilar.Name = "gridSonBaskilar";
            gridSonBaskilar.Size = new Size(328, 76);
            gridSonBaskilar.TabIndex = 4;
            gridSonBaskilar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewSonBaskilar });
            // 
            // gridViewSonBaskilar
            // 
            gridViewSonBaskilar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            gridViewSonBaskilar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colSBModel, colSBGram, colSBTarih });
            gridViewSonBaskilar.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            gridViewSonBaskilar.GridControl = gridSonBaskilar;
            gridViewSonBaskilar.Name = "gridViewSonBaskilar";
            gridViewSonBaskilar.OptionsBehavior.Editable = false;
            gridViewSonBaskilar.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridViewSonBaskilar.OptionsView.ShowGroupPanel = false;
            gridViewSonBaskilar.OptionsView.ShowIndicator = false;
            gridViewSonBaskilar.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
            gridViewSonBaskilar.CustomDrawEmptyForeground += gridViewSonBaskilar_CustomDrawEmptyForeground;
            // 
            // colSBModel
            // 
            colSBModel.Caption = "Model";
            colSBModel.FieldName = "Model";
            colSBModel.Name = "colSBModel";
            colSBModel.Visible = true;
            colSBModel.VisibleIndex = 0;
            colSBModel.Width = 150;
            // 
            // colSBGram
            // 
            colSBGram.Caption = "Gram";
            colSBGram.DisplayFormat.FormatString = "0.# g";
            colSBGram.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colSBGram.FieldName = "KullanilanGram";
            colSBGram.Name = "colSBGram";
            colSBGram.Visible = true;
            colSBGram.VisibleIndex = 1;
            colSBGram.Width = 70;
            // 
            // colSBTarih
            // 
            colSBTarih.Caption = "Tarih";
            colSBTarih.DisplayFormat.FormatString = "dd.MM HH:mm";
            colSBTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colSBTarih.FieldName = "Tarih";
            colSBTarih.Name = "colSBTarih";
            colSBTarih.Visible = true;
            colSBTarih.VisibleIndex = 2;
            colSBTarih.Width = 90;
            // 
            // tlpDetayButonlar
            // 
            tlpDetayButonlar.BackColor = Color.Transparent;
            tlpDetayButonlar.ColumnCount = 2;
            tlpDetayButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDetayButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDetayButonlar.Controls.Add(btnDuzenle, 0, 0);
            tlpDetayButonlar.Controls.Add(btnYaziciDegistir, 1, 0);
            tlpDetayButonlar.Controls.Add(btnAyniEkle, 0, 1);
            tlpDetayButonlar.Controls.Add(btnSil, 1, 1);
            tlpDetayButonlar.Dock = DockStyle.Bottom;
            tlpDetayButonlar.Location = new Point(16, 484);
            tlpDetayButonlar.Name = "tlpDetayButonlar";
            tlpDetayButonlar.Padding = new Padding(0, 8, 0, 0);
            tlpDetayButonlar.RowCount = 2;
            tlpDetayButonlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpDetayButonlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpDetayButonlar.Size = new Size(328, 90);
            tlpDetayButonlar.TabIndex = 3;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Dock = DockStyle.Fill;
            btnDuzenle.Location = new Point(0, 8);
            btnDuzenle.Margin = new Padding(0, 0, 4, 4);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(160, 37);
            btnDuzenle.TabIndex = 0;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnYaziciDegistir
            // 
            btnYaziciDegistir.Dock = DockStyle.Fill;
            btnYaziciDegistir.Location = new Point(168, 8);
            btnYaziciDegistir.Margin = new Padding(4, 0, 0, 4);
            btnYaziciDegistir.Name = "btnYaziciDegistir";
            btnYaziciDegistir.Size = new Size(160, 37);
            btnYaziciDegistir.TabIndex = 1;
            btnYaziciDegistir.Text = "Yazıcıya Tak";
            btnYaziciDegistir.Click += btnYaziciDegistir_Click;
            // 
            // btnAyniEkle
            // 
            btnAyniEkle.Dock = DockStyle.Fill;
            btnAyniEkle.Location = new Point(0, 53);
            btnAyniEkle.Margin = new Padding(0, 4, 4, 0);
            btnAyniEkle.Name = "btnAyniEkle";
            btnAyniEkle.Size = new Size(160, 37);
            btnAyniEkle.TabIndex = 2;
            btnAyniEkle.Text = "Aynısından Ekle";
            btnAyniEkle.Click += btnAyniEkle_Click;
            // 
            // btnSil
            // 
            btnSil.Appearance.ForeColor = Color.FromArgb(220, 38, 38);
            btnSil.Appearance.Options.UseForeColor = true;
            btnSil.Dock = DockStyle.Fill;
            btnSil.Location = new Point(168, 53);
            btnSil.Margin = new Padding(4, 4, 0, 0);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(160, 37);
            btnSil.TabIndex = 3;
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            // 
            // lblSonBaskilar
            // 
            lblSonBaskilar.Appearance.Font = new Font("Segoe UI Semibold", 10F);
            lblSonBaskilar.Appearance.Options.UseFont = true;
            lblSonBaskilar.Appearance.Options.UseTextOptions = true;
            lblSonBaskilar.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom;
            lblSonBaskilar.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblSonBaskilar.Dock = DockStyle.Top;
            lblSonBaskilar.Location = new Point(16, 374);
            lblSonBaskilar.Name = "lblSonBaskilar";
            lblSonBaskilar.Padding = new Padding(0, 0, 0, 6);
            lblSonBaskilar.Size = new Size(328, 34);
            lblSonBaskilar.TabIndex = 2;
            lblSonBaskilar.Text = "Son baskılar";
            // 
            // pnlOnizlemeYeri
            // 
            pnlOnizlemeYeri.BackColor = Color.Transparent;
            pnlOnizlemeYeri.Dock = DockStyle.Top;
            pnlOnizlemeYeri.Location = new Point(16, 44);
            pnlOnizlemeYeri.Name = "pnlOnizlemeYeri";
            pnlOnizlemeYeri.Size = new Size(328, 330);
            pnlOnizlemeYeri.TabIndex = 1;
            // 
            // lblDetayBaslik
            // 
            lblDetayBaslik.Appearance.Font = new Font("Segoe UI Semibold", 11F);
            lblDetayBaslik.Appearance.Options.UseFont = true;
            lblDetayBaslik.Appearance.Options.UseTextOptions = true;
            lblDetayBaslik.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            lblDetayBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblDetayBaslik.Dock = DockStyle.Top;
            lblDetayBaslik.Location = new Point(16, 14);
            lblDetayBaslik.Name = "lblDetayBaslik";
            lblDetayBaslik.Size = new Size(328, 30);
            lblDetayBaslik.TabIndex = 0;
            lblDetayBaslik.Text = "Seçili makara";
            // 
            // pnlListe
            // 
            pnlListe.Appearance.BackColor = Color.White;
            pnlListe.Appearance.BorderColor = Color.FromArgb(229, 231, 235);
            pnlListe.Appearance.Options.UseBackColor = true;
            pnlListe.Appearance.Options.UseBorderColor = true;
            pnlListe.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            pnlListe.Controls.Add(gridMakaralar);
            pnlListe.Controls.Add(pnlListeUst);
            pnlListe.Dock = DockStyle.Fill;
            pnlListe.Location = new Point(16, 290);
            pnlListe.Name = "pnlListe";
            pnlListe.Padding = new Padding(14, 10, 14, 14);
            pnlListe.Size = new Size(872, 554);
            pnlListe.TabIndex = 2;
            // 
            // gridMakaralar
            // 
            gridMakaralar.Dock = DockStyle.Fill;
            gridMakaralar.Location = new Point(16, 56);
            gridMakaralar.MainView = gridViewMakaralar;
            gridMakaralar.Name = "gridMakaralar";
            gridMakaralar.Size = new Size(840, 518);
            gridMakaralar.TabIndex = 1;
            gridMakaralar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewMakaralar });
            // 
            // gridViewMakaralar
            // 
            gridViewMakaralar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            gridViewMakaralar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colRenk, colFilament, colRenkAdi, colKalan, colDoluluk, colDurum, colXMarka, colXMalzeme, colXCap, colXToplam, colXNot, colXEklenme });
            gridViewMakaralar.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            gridViewMakaralar.GridControl = gridMakaralar;
            gridViewMakaralar.Name = "gridViewMakaralar";
            gridViewMakaralar.OptionsBehavior.Editable = false;
            gridViewMakaralar.OptionsCustomization.AllowGroup = false;
            gridViewMakaralar.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridViewMakaralar.OptionsSelection.MultiSelect = true;
            gridViewMakaralar.OptionsView.ShowGroupPanel = false;
            gridViewMakaralar.OptionsView.ShowIndicator = false;
            gridViewMakaralar.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
            gridViewMakaralar.CustomDrawCell += gridViewMakaralar_CustomDrawCell;
            gridViewMakaralar.CalcRowHeight += gridViewMakaralar_CalcRowHeight;
            gridViewMakaralar.CustomDrawEmptyForeground += gridViewMakaralar_CustomDrawEmptyForeground;
            gridViewMakaralar.FocusedRowChanged += gridViewMakaralar_FocusedRowChanged;
            gridViewMakaralar.KeyDown += gridViewMakaralar_KeyDown;
            gridViewMakaralar.DoubleClick += gridViewMakaralar_DoubleClick;
            // 
            // colRenk
            // 
            colRenk.FieldName = "ColorHex";
            colRenk.Name = "colRenk";
            colRenk.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            colRenk.OptionsColumn.FixedWidth = true;
            colRenk.OptionsColumn.ShowCaption = false;
            colRenk.Visible = true;
            colRenk.VisibleIndex = 0;
            colRenk.Width = 44;
            // 
            // colFilament
            // 
            colFilament.AppearanceCell.Font = new Font("Segoe UI Semibold", 9.5F);
            colFilament.AppearanceCell.Options.UseFont = true;
            colFilament.Caption = "Filament";
            colFilament.FieldName = "DisplayName";
            colFilament.Name = "colFilament";
            colFilament.Visible = true;
            colFilament.VisibleIndex = 1;
            colFilament.Width = 230;
            // 
            // colRenkAdi
            // 
            colRenkAdi.AppearanceCell.ForeColor = Color.FromArgb(107, 114, 128);
            colRenkAdi.AppearanceCell.Options.UseForeColor = true;
            colRenkAdi.Caption = "Renk";
            colRenkAdi.FieldName = "ColorLabel";
            colRenkAdi.Name = "colRenkAdi";
            colRenkAdi.Visible = true;
            colRenkAdi.VisibleIndex = 2;
            colRenkAdi.Width = 120;
            // 
            // colKalan
            // 
            colKalan.Caption = "Kalan";
            colKalan.FieldName = "RemainingWeight";
            colKalan.Name = "colKalan";
            colKalan.OptionsColumn.FixedWidth = true;
            colKalan.Visible = true;
            colKalan.VisibleIndex = 3;
            colKalan.Width = 130;
            // 
            // colDoluluk
            // 
            colDoluluk.Caption = "Doluluk";
            colDoluluk.FieldName = "RemainingPercent";
            colDoluluk.Name = "colDoluluk";
            colDoluluk.OptionsColumn.FixedWidth = true;
            colDoluluk.Visible = true;
            colDoluluk.VisibleIndex = 4;
            colDoluluk.Width = 170;
            // 
            // colDurum
            // 
            colDurum.Caption = "Durum";
            colDurum.FieldName = "IsLoaded";
            colDurum.Name = "colDurum";
            colDurum.OptionsColumn.FixedWidth = true;
            colDurum.Visible = true;
            colDurum.VisibleIndex = 5;
            colDurum.Width = 160;
            // 
            // colXMarka
            // 
            colXMarka.Caption = "Marka";
            colXMarka.FieldName = "Brand";
            colXMarka.Name = "colXMarka";
            colXMarka.OptionsColumn.ShowInCustomizationForm = false;
            // 
            // colXMalzeme
            // 
            colXMalzeme.Caption = "Malzeme";
            colXMalzeme.FieldName = "Material";
            colXMalzeme.Name = "colXMalzeme";
            colXMalzeme.OptionsColumn.ShowInCustomizationForm = false;
            // 
            // colXCap
            // 
            colXCap.Caption = "Çap (mm)";
            colXCap.FieldName = "Diameter";
            colXCap.Name = "colXCap";
            colXCap.OptionsColumn.ShowInCustomizationForm = false;
            // 
            // colXToplam
            // 
            colXToplam.Caption = "Toplam Net (g)";
            colXToplam.FieldName = "InitialWeight";
            colXToplam.Name = "colXToplam";
            colXToplam.OptionsColumn.ShowInCustomizationForm = false;
            // 
            // colXNot
            // 
            colXNot.Caption = "Not";
            colXNot.FieldName = "Note";
            colXNot.Name = "colXNot";
            colXNot.OptionsColumn.ShowInCustomizationForm = false;
            // 
            // colXEklenme
            // 
            colXEklenme.Caption = "Eklenme";
            colXEklenme.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            colXEklenme.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colXEklenme.FieldName = "CreatedAt";
            colXEklenme.Name = "colXEklenme";
            colXEklenme.OptionsColumn.ShowInCustomizationForm = false;
            // 
            // pnlListeUst
            // 
            pnlListeUst.Appearance.BackColor = Color.White;
            pnlListeUst.Appearance.Options.UseBackColor = true;
            pnlListeUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlListeUst.Controls.Add(flpListeAraclari);
            pnlListeUst.Controls.Add(lblListe);
            pnlListeUst.Dock = DockStyle.Top;
            pnlListeUst.Location = new Point(16, 12);
            pnlListeUst.Name = "pnlListeUst";
            pnlListeUst.Size = new Size(840, 44);
            pnlListeUst.TabIndex = 0;
            // 
            // flpListeAraclari
            // 
            flpListeAraclari.AutoSize = true;
            flpListeAraclari.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpListeAraclari.BackColor = Color.Transparent;
            flpListeAraclari.Controls.Add(searchMakara);
            flpListeAraclari.Controls.Add(cmbMalzemeFiltre);
            flpListeAraclari.Dock = DockStyle.Right;
            flpListeAraclari.FlowDirection = FlowDirection.RightToLeft;
            flpListeAraclari.Location = new Point(414, 0);
            flpListeAraclari.Name = "flpListeAraclari";
            flpListeAraclari.Size = new Size(426, 44);
            flpListeAraclari.TabIndex = 1;
            flpListeAraclari.WrapContents = false;
            // 
            // searchMakara
            // 
            searchMakara.Client = gridMakaralar;
            searchMakara.Location = new Point(186, 6);
            searchMakara.Margin = new Padding(8, 6, 0, 0);
            searchMakara.Name = "searchMakara";
            searchMakara.Properties.Client = gridMakaralar;
            searchMakara.Properties.NullValuePrompt = "Makara ara (marka, malzeme, renk)";
            searchMakara.Properties.ShowClearButton = false;
            searchMakara.Properties.ShowSearchButton = false;
            searchMakara.Size = new Size(240, 20);
            searchMakara.TabIndex = 1;
            // 
            // cmbMalzemeFiltre
            // 
            cmbMalzemeFiltre.Location = new Point(8, 6);
            cmbMalzemeFiltre.Margin = new Padding(8, 6, 0, 0);
            cmbMalzemeFiltre.Name = "cmbMalzemeFiltre";
            cmbMalzemeFiltre.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbMalzemeFiltre.Size = new Size(170, 20);
            cmbMalzemeFiltre.TabIndex = 0;
            cmbMalzemeFiltre.SelectedIndexChanged += cmbMalzemeFiltre_SelectedIndexChanged;
            // 
            // lblListe
            // 
            lblListe.Appearance.Font = new Font("Segoe UI Semibold", 11F);
            lblListe.Appearance.Options.UseFont = true;
            lblListe.Location = new Point(0, 10);
            lblListe.Name = "lblListe";
            lblListe.Size = new Size(70, 20);
            lblListe.TabIndex = 0;
            lblListe.Text = "Makaralar";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1280, 860);
            Controls.Add(pnlListe);
            Controls.Add(pnlDetay);
            Controls.Add(pnlYaziciYeri);
            Controls.Add(tlpOzet);
            Controls.Add(pnlBaslik);
            MinimumSize = new Size(1280, 700);
            Name = "Form1";
            Padding = new Padding(16);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Filament Deposu";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pnlBaslik).EndInit();
            pnlBaslik.ResumeLayout(false);
            pnlBaslik.PerformLayout();
            flpAksiyonlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlDetay).EndInit();
            pnlDetay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlDetayKart).EndInit();
            pnlDetayKart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridSonBaskilar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewSonBaskilar).EndInit();
            tlpDetayButonlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlListe).EndInit();
            pnlListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridMakaralar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewMakaralar).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlListeUst).EndInit();
            pnlListeUst.ResumeLayout(false);
            pnlListeUst.PerformLayout();
            flpListeAraclari.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)searchMakara.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbMalzemeFiltre.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlBaslik;
        private DevExpress.XtraEditors.LabelControl lblUygulama;
        private DevExpress.XtraEditors.LabelControl lblAltBaslik;
        private System.Windows.Forms.FlowLayoutPanel flpAksiyonlar;
        private DevExpress.XtraEditors.SimpleButton btnYeniMakara;
        private DevExpress.XtraEditors.SimpleButton btnGecmis;
        private DevExpress.XtraEditors.SimpleButton btnRaporlar;
        private DevExpress.XtraEditors.SimpleButton btnAsistan;
        private DevExpress.XtraEditors.SimpleButton btnDisaAktar;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.SimpleButton btnYetecekMi;
        private DevExpress.XtraEditors.SimpleButton btnAyarlar;
        private System.Windows.Forms.TableLayoutPanel tlpOzet;
        private DevExpress.XtraEditors.PanelControl pnlDetay;
        private DevExpress.XtraEditors.PanelControl pnlDetayKart;
        private DevExpress.XtraEditors.LabelControl lblDetayBaslik;
        private System.Windows.Forms.Panel pnlOnizlemeYeri;
        private System.Windows.Forms.Panel pnlYaziciYeri;
        private DevExpress.XtraEditors.LabelControl lblSonBaskilar;
        private DevExpress.XtraGrid.GridControl gridSonBaskilar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewSonBaskilar;
        private DevExpress.XtraGrid.Columns.GridColumn colSBModel;
        private DevExpress.XtraGrid.Columns.GridColumn colSBGram;
        private DevExpress.XtraGrid.Columns.GridColumn colSBTarih;
        private System.Windows.Forms.TableLayoutPanel tlpDetayButonlar;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnYaziciDegistir;
        private DevExpress.XtraEditors.SimpleButton btnAyniEkle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.PanelControl pnlListe;
        private DevExpress.XtraEditors.PanelControl pnlListeUst;
        private DevExpress.XtraEditors.LabelControl lblListe;
        private System.Windows.Forms.FlowLayoutPanel flpListeAraclari;
        private DevExpress.XtraEditors.ComboBoxEdit cmbMalzemeFiltre;
        private DevExpress.XtraEditors.SearchControl searchMakara;
        private DevExpress.XtraGrid.GridControl gridMakaralar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewMakaralar;
        private DevExpress.XtraGrid.Columns.GridColumn colRenk;
        private DevExpress.XtraGrid.Columns.GridColumn colFilament;
        private DevExpress.XtraGrid.Columns.GridColumn colRenkAdi;
        private DevExpress.XtraGrid.Columns.GridColumn colKalan;
        private DevExpress.XtraGrid.Columns.GridColumn colDoluluk;
        private DevExpress.XtraGrid.Columns.GridColumn colDurum;
        private DevExpress.XtraGrid.Columns.GridColumn colXMarka;
        private DevExpress.XtraGrid.Columns.GridColumn colXMalzeme;
        private DevExpress.XtraGrid.Columns.GridColumn colXCap;
        private DevExpress.XtraGrid.Columns.GridColumn colXToplam;
        private DevExpress.XtraGrid.Columns.GridColumn colXNot;
        private DevExpress.XtraGrid.Columns.GridColumn colXEklenme;
    }
}
