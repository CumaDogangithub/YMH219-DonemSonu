namespace FilamentDeposu.Forms
{
    partial class BaskiForm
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
            pnlDosyaKart = new DevExpress.XtraEditors.PanelControl();
            lblModel = new DevExpress.XtraEditors.LabelControl();
            txtModel = new DevExpress.XtraEditors.TextEdit();
            lblDosya = new DevExpress.XtraEditors.LabelControl();
            btnDosyaSec = new DevExpress.XtraEditors.SimpleButton();
            lblDosyaAdi = new DevExpress.XtraEditors.LabelControl();
            lblDosyaBilgisi = new DevExpress.XtraEditors.LabelControl();
            lblPlaka = new DevExpress.XtraEditors.LabelControl();
            cmbPlaka = new DevExpress.XtraEditors.ComboBoxEdit();
            lblFilamentler = new DevExpress.XtraEditors.LabelControl();
            btnSatirEkle = new DevExpress.XtraEditors.SimpleButton();
            btnSatirSil = new DevExpress.XtraEditors.SimpleButton();
            gridFilamentler = new DevExpress.XtraGrid.GridControl();
            gridViewFilamentler = new DevExpress.XtraGrid.Views.Grid.GridView();
            colRenk = new DevExpress.XtraGrid.Columns.GridColumn();
            colDosyada = new DevExpress.XtraGrid.Columns.GridColumn();
            colMakara = new DevExpress.XtraGrid.Columns.GridColumn();
            repoMakara = new DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox();
            colGram = new DevExpress.XtraGrid.Columns.GridColumn();
            repoGram = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            colKalan = new DevExpress.XtraGrid.Columns.GridColumn();
            colSonuc = new DevExpress.XtraGrid.Columns.GridColumn();
            pnlSonuc = new DevExpress.XtraEditors.PanelControl();
            lblSonucBaslik = new DevExpress.XtraEditors.LabelControl();
            lblSonucAyrinti = new DevExpress.XtraEditors.LabelControl();
            lnkPayAyari = new DevExpress.XtraEditors.HyperlinkLabelControl();
            pnlKayitKart = new DevExpress.XtraEditors.PanelControl();
            lblDurum = new DevExpress.XtraEditors.LabelControl();
            cmbDurum = new DevExpress.XtraEditors.ComboBoxEdit();
            lblOran = new DevExpress.XtraEditors.LabelControl();
            spnOran = new DevExpress.XtraEditors.SpinEdit();
            lblKayitMesaji = new DevExpress.XtraEditors.LabelControl();
            btnOneri = new DevExpress.XtraEditors.SimpleButton();
            btnKapat = new DevExpress.XtraEditors.SimpleButton();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)pnlDosyaKart).BeginInit();
            pnlDosyaKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtModel.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbPlaka.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridFilamentler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewFilamentler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoMakara).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoGram).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlSonuc).BeginInit();
            pnlSonuc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlKayitKart).BeginInit();
            pnlKayitKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnOran.Properties).BeginInit();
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
            lblBaslik.Text = "Yetecek mi?";
            //
            // lblAciklama
            //
            lblAciklama.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblAciklama.Appearance.Options.UseForeColor = true;
            lblAciklama.Location = new System.Drawing.Point(24, 50);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.TabIndex = 1;
            lblAciklama.Text = "Bambu Studio'da dilimlediğin .gcode.3mf dosyasını seç ya da filamentleri elle ekle; makaralarının yetip yetmeyeceğini gör.";
            //
            // pnlDosyaKart
            //
            pnlDosyaKart.Appearance.BackColor = System.Drawing.Color.White;
            pnlDosyaKart.Appearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            pnlDosyaKart.Appearance.Options.UseBackColor = true;
            pnlDosyaKart.Appearance.Options.UseBorderColor = true;
            pnlDosyaKart.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            pnlDosyaKart.Controls.Add(lblModel);
            pnlDosyaKart.Controls.Add(txtModel);
            pnlDosyaKart.Controls.Add(lblDosya);
            pnlDosyaKart.Controls.Add(btnDosyaSec);
            pnlDosyaKart.Controls.Add(lblDosyaAdi);
            pnlDosyaKart.Controls.Add(lblDosyaBilgisi);
            pnlDosyaKart.Controls.Add(lblPlaka);
            pnlDosyaKart.Controls.Add(cmbPlaka);
            pnlDosyaKart.Location = new System.Drawing.Point(20, 80);
            pnlDosyaKart.Name = "pnlDosyaKart";
            pnlDosyaKart.Size = new System.Drawing.Size(840, 96);
            pnlDosyaKart.TabIndex = 2;
            //
            // lblModel
            //
            lblModel.Location = new System.Drawing.Point(16, 10);
            lblModel.Name = "lblModel";
            lblModel.TabIndex = 0;
            lblModel.Text = "Model adı";
            //
            // txtModel
            //
            txtModel.Location = new System.Drawing.Point(16, 28);
            txtModel.Name = "txtModel";
            txtModel.Properties.MaxLength = 100;
            txtModel.Properties.NullValuePrompt = "Örn. Benchy";
            txtModel.Size = new System.Drawing.Size(296, 28);
            txtModel.TabIndex = 1;
            txtModel.EditValueChanged += txtModel_EditValueChanged;
            //
            // lblDosya
            //
            lblDosya.Location = new System.Drawing.Point(328, 10);
            lblDosya.Name = "lblDosya";
            lblDosya.TabIndex = 2;
            lblDosya.Text = "Bambu Studio dosyası";
            //
            // btnDosyaSec
            //
            btnDosyaSec.Location = new System.Drawing.Point(328, 28);
            btnDosyaSec.Name = "btnDosyaSec";
            btnDosyaSec.Size = new System.Drawing.Size(124, 28);
            btnDosyaSec.TabIndex = 3;
            btnDosyaSec.Text = "Dosya seç…";
            btnDosyaSec.Click += btnDosyaSec_Click;
            //
            // lblDosyaAdi
            //
            lblDosyaAdi.Appearance.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            lblDosyaAdi.Appearance.Options.UseForeColor = true;
            lblDosyaAdi.Appearance.Options.UseTextOptions = true;
            lblDosyaAdi.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisPath;
            lblDosyaAdi.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblDosyaAdi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblDosyaAdi.Location = new System.Drawing.Point(460, 28);
            lblDosyaAdi.Name = "lblDosyaAdi";
            lblDosyaAdi.Size = new System.Drawing.Size(224, 28);
            lblDosyaAdi.TabIndex = 4;
            lblDosyaAdi.Text = "Dosya seçilmedi";
            //
            // lblDosyaBilgisi
            //
            lblDosyaBilgisi.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblDosyaBilgisi.Appearance.Options.UseForeColor = true;
            lblDosyaBilgisi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblDosyaBilgisi.Location = new System.Drawing.Point(16, 64);
            lblDosyaBilgisi.Name = "lblDosyaBilgisi";
            lblDosyaBilgisi.Size = new System.Drawing.Size(808, 20);
            lblDosyaBilgisi.TabIndex = 5;
            lblDosyaBilgisi.Text = "Dosya seçince filamentler ve gramlar kendiliğinden gelir.";
            //
            // lblPlaka
            //
            lblPlaka.Location = new System.Drawing.Point(700, 10);
            lblPlaka.Name = "lblPlaka";
            lblPlaka.TabIndex = 6;
            lblPlaka.Text = "Plaka";
            //
            // cmbPlaka
            //
            cmbPlaka.Enabled = false;
            cmbPlaka.Location = new System.Drawing.Point(700, 28);
            cmbPlaka.Name = "cmbPlaka";
            cmbPlaka.Properties.NullValuePrompt = "-";
            cmbPlaka.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbPlaka.Size = new System.Drawing.Size(124, 28);
            cmbPlaka.TabIndex = 7;
            cmbPlaka.SelectedIndexChanged += cmbPlaka_SelectedIndexChanged;
            //
            // lblFilamentler
            //
            lblFilamentler.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            lblFilamentler.Appearance.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            lblFilamentler.Appearance.Options.UseFont = true;
            lblFilamentler.Appearance.Options.UseForeColor = true;
            lblFilamentler.Location = new System.Drawing.Point(24, 196);
            lblFilamentler.Name = "lblFilamentler";
            lblFilamentler.TabIndex = 3;
            lblFilamentler.Text = "FİLAMENTLER VE MAKARALAR";
            //
            // btnSatirEkle
            //
            btnSatirEkle.Location = new System.Drawing.Point(620, 188);
            btnSatirEkle.Name = "btnSatirEkle";
            btnSatirEkle.Size = new System.Drawing.Size(116, 28);
            btnSatirEkle.TabIndex = 4;
            btnSatirEkle.Text = "Filament ekle";
            btnSatirEkle.Click += btnSatirEkle_Click;
            //
            // btnSatirSil
            //
            btnSatirSil.Location = new System.Drawing.Point(744, 188);
            btnSatirSil.Name = "btnSatirSil";
            btnSatirSil.Size = new System.Drawing.Size(116, 28);
            btnSatirSil.TabIndex = 5;
            btnSatirSil.Text = "Satırı sil";
            btnSatirSil.Click += btnSatirSil_Click;
            //
            // gridFilamentler
            //
            gridFilamentler.Location = new System.Drawing.Point(20, 224);
            gridFilamentler.MainView = gridViewFilamentler;
            gridFilamentler.Name = "gridFilamentler";
            gridFilamentler.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repoMakara, repoGram });
            gridFilamentler.Size = new System.Drawing.Size(840, 206);
            gridFilamentler.TabIndex = 6;
            gridFilamentler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewFilamentler });
            //
            // gridViewFilamentler
            //
            gridViewFilamentler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colRenk, colDosyada, colMakara, colGram, colKalan, colSonuc });
            gridViewFilamentler.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            gridViewFilamentler.GridControl = gridFilamentler;
            gridViewFilamentler.Name = "gridViewFilamentler";
            gridViewFilamentler.OptionsBehavior.EditorShowMode = DevExpress.Utils.EditorShowMode.MouseDown;
            gridViewFilamentler.OptionsCustomization.AllowColumnMoving = false;
            gridViewFilamentler.OptionsCustomization.AllowFilter = false;
            gridViewFilamentler.OptionsCustomization.AllowGroup = false;
            gridViewFilamentler.OptionsCustomization.AllowSort = false;
            gridViewFilamentler.OptionsEditForm.ShowOnDoubleClick = DevExpress.Utils.DefaultBoolean.False;
            gridViewFilamentler.OptionsMenu.EnableColumnMenu = false;
            gridViewFilamentler.OptionsView.ShowGroupPanel = false;
            gridViewFilamentler.OptionsView.ShowIndicator = false;
            gridViewFilamentler.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
            gridViewFilamentler.CustomDrawCell += gridViewFilamentler_CustomDrawCell;
            gridViewFilamentler.CustomDrawEmptyForeground += gridViewFilamentler_CustomDrawEmptyForeground;
            gridViewFilamentler.CalcRowHeight += gridViewFilamentler_CalcRowHeight;
            gridViewFilamentler.CellValueChanged += gridViewFilamentler_CellValueChanged;
            //
            // colRenk
            //
            colRenk.FieldName = "RenkKodu";
            colRenk.Name = "colRenk";
            colRenk.OptionsColumn.AllowEdit = false;
            colRenk.OptionsColumn.AllowFocus = false;
            colRenk.OptionsColumn.FixedWidth = true;
            colRenk.OptionsColumn.ShowCaption = false;
            colRenk.Visible = true;
            colRenk.VisibleIndex = 0;
            colRenk.Width = 40;
            //
            // colDosyada
            //
            colDosyada.AppearanceCell.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            colDosyada.AppearanceCell.Options.UseForeColor = true;
            colDosyada.Caption = "Dosyada";
            colDosyada.FieldName = "DosyaEtiketi";
            colDosyada.Name = "colDosyada";
            colDosyada.OptionsColumn.AllowEdit = false;
            colDosyada.OptionsColumn.AllowFocus = false;
            colDosyada.Visible = true;
            colDosyada.VisibleIndex = 1;
            colDosyada.Width = 110;
            //
            // colMakara
            //
            colMakara.Caption = "Makara";
            colMakara.ColumnEdit = repoMakara;
            colMakara.FieldName = "MakaraId";
            colMakara.Name = "colMakara";
            colMakara.Visible = true;
            colMakara.VisibleIndex = 2;
            colMakara.Width = 300;
            //
            // repoMakara
            //
            repoMakara.AutoHeight = false;
            repoMakara.Name = "repoMakara";
            repoMakara.NullText = "Makara seç";
            repoMakara.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            repoMakara.EditValueChanged += repoMakara_EditValueChanged;
            //
            // colGram
            //
            colGram.Caption = "Gereken (g)";
            colGram.ColumnEdit = repoGram;
            colGram.DisplayFormat.FormatString = "0.##";
            colGram.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colGram.FieldName = "Gram";
            colGram.Name = "colGram";
            colGram.Visible = true;
            colGram.VisibleIndex = 3;
            colGram.Width = 100;
            //
            // repoGram
            //
            repoGram.AutoHeight = false;
            repoGram.DisplayFormat.FormatString = "0.##";
            repoGram.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            repoGram.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            repoGram.MaxValue = new decimal(new int[] { 10000, 0, 0, 0 });
            repoGram.Name = "repoGram";
            //
            // colKalan
            //
            colKalan.Caption = "Makarada (g)";
            colKalan.DisplayFormat.FormatString = "0.#";
            colKalan.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colKalan.FieldName = "Kalan";
            colKalan.Name = "colKalan";
            colKalan.OptionsColumn.AllowEdit = false;
            colKalan.OptionsColumn.AllowFocus = false;
            colKalan.Visible = true;
            colKalan.VisibleIndex = 4;
            colKalan.Width = 110;
            //
            // colSonuc
            //
            colSonuc.Caption = "Sonuç";
            colSonuc.FieldName = "Durum";
            colSonuc.Name = "colSonuc";
            colSonuc.OptionsColumn.AllowEdit = false;
            colSonuc.OptionsColumn.AllowFocus = false;
            colSonuc.Visible = true;
            colSonuc.VisibleIndex = 5;
            colSonuc.Width = 160;
            //
            // pnlSonuc  (zemin rengi sonuca göre kodda değişir)
            //
            pnlSonuc.Appearance.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            pnlSonuc.Appearance.Options.UseBackColor = true;
            pnlSonuc.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlSonuc.Controls.Add(lblSonucBaslik);
            pnlSonuc.Controls.Add(lblSonucAyrinti);
            pnlSonuc.Controls.Add(lnkPayAyari);
            pnlSonuc.Location = new System.Drawing.Point(20, 442);
            pnlSonuc.Name = "pnlSonuc";
            pnlSonuc.Size = new System.Drawing.Size(840, 64);
            pnlSonuc.TabIndex = 7;
            //
            // lblSonucBaslik
            //
            lblSonucBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            lblSonucBaslik.Appearance.Options.UseFont = true;
            lblSonucBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblSonucBaslik.Location = new System.Drawing.Point(16, 9);
            lblSonucBaslik.Name = "lblSonucBaslik";
            lblSonucBaslik.Size = new System.Drawing.Size(640, 24);
            lblSonucBaslik.TabIndex = 0;
            lblSonucBaslik.Text = "Dosya seç ya da filament ekle";
            //
            // lblSonucAyrinti
            //
            lblSonucAyrinti.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblSonucAyrinti.Location = new System.Drawing.Point(16, 36);
            lblSonucAyrinti.Name = "lblSonucAyrinti";
            lblSonucAyrinti.Size = new System.Drawing.Size(640, 20);
            lblSonucAyrinti.TabIndex = 1;
            lblSonucAyrinti.Text = "Güvenlik payı %10";
            //
            // lnkPayAyari
            //
            lnkPayAyari.Cursor = System.Windows.Forms.Cursors.Hand;
            lnkPayAyari.Location = new System.Drawing.Point(680, 24);
            lnkPayAyari.Name = "lnkPayAyari";
            lnkPayAyari.TabIndex = 2;
            lnkPayAyari.Text = "Güvenlik payını değiştir";
            lnkPayAyari.Click += lnkPayAyari_Click;
            //
            // pnlKayitKart
            //
            pnlKayitKart.Appearance.BackColor = System.Drawing.Color.White;
            pnlKayitKart.Appearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            pnlKayitKart.Appearance.Options.UseBackColor = true;
            pnlKayitKart.Appearance.Options.UseBorderColor = true;
            pnlKayitKart.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            pnlKayitKart.Controls.Add(lblDurum);
            pnlKayitKart.Controls.Add(cmbDurum);
            pnlKayitKart.Controls.Add(lblOran);
            pnlKayitKart.Controls.Add(spnOran);
            pnlKayitKart.Controls.Add(lblKayitMesaji);
            pnlKayitKart.Location = new System.Drawing.Point(20, 518);
            pnlKayitKart.Name = "pnlKayitKart";
            pnlKayitKart.Size = new System.Drawing.Size(840, 66);
            pnlKayitKart.TabIndex = 8;
            //
            // lblDurum
            //
            lblDurum.Location = new System.Drawing.Point(16, 8);
            lblDurum.Name = "lblDurum";
            lblDurum.TabIndex = 0;
            lblDurum.Text = "Baskı bittiyse sonucu";
            //
            // cmbDurum
            //
            cmbDurum.Location = new System.Drawing.Point(16, 26);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Properties.Items.AddRange(new object[] { "Tamamlandı", "Başarısız", "İptal edildi" });
            cmbDurum.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbDurum.Size = new System.Drawing.Size(160, 28);
            cmbDurum.TabIndex = 1;
            cmbDurum.SelectedIndexChanged += cmbDurum_SelectedIndexChanged;
            //
            // lblOran
            //
            lblOran.Location = new System.Drawing.Point(192, 8);
            lblOran.Name = "lblOran";
            lblOran.TabIndex = 2;
            lblOran.Text = "Harcanan (%)";
            //
            // spnOran
            //
            spnOran.EditValue = new decimal(new int[] { 100, 0, 0, 0 });
            spnOran.Enabled = false;
            spnOran.Location = new System.Drawing.Point(192, 26);
            spnOran.Name = "spnOran";
            spnOran.Properties.IsFloatValue = false;
            spnOran.Properties.MaxValue = new decimal(new int[] { 100, 0, 0, 0 });
            spnOran.Size = new System.Drawing.Size(90, 28);
            spnOran.TabIndex = 3;
            spnOran.EditValueChanged += spnOran_EditValueChanged;
            //
            // lblKayitMesaji
            //
            lblKayitMesaji.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblKayitMesaji.Appearance.Options.UseForeColor = true;
            lblKayitMesaji.Appearance.Options.UseTextOptions = true;
            lblKayitMesaji.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lblKayitMesaji.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblKayitMesaji.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblKayitMesaji.Location = new System.Drawing.Point(300, 16);
            lblKayitMesaji.Name = "lblKayitMesaji";
            lblKayitMesaji.Size = new System.Drawing.Size(524, 40);
            lblKayitMesaji.TabIndex = 4;
            lblKayitMesaji.Text = "Kaydedince harcanan gramlar makaralardan düşülür; kaydı silersen geri eklenir.";
            //
            // btnOneri
            //
            btnOneri.Location = new System.Drawing.Point(20, 596);
            btnOneri.Name = "btnOneri";
            btnOneri.Size = new System.Drawing.Size(186, 36);
            btnOneri.TabIndex = 11;
            btnOneri.Text = "Makara önerisi al";
            btnOneri.ToolTip = "Yapay zeka, bu baskıdaki her filament için hangi makarayı kullanacağını gerekçesiyle önerir";
            btnOneri.Click += btnOneri_Click;
            //
            // btnKapat
            //
            btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnKapat.Location = new System.Drawing.Point(612, 596);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new System.Drawing.Size(104, 36);
            btnKapat.TabIndex = 9;
            btnKapat.Text = "Kapat";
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
            btnKaydet.Location = new System.Drawing.Point(724, 596);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(136, 36);
            btnKaydet.TabIndex = 10;
            btnKaydet.Text = "Baskıyı kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // BaskiForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            CancelButton = btnKapat;
            ClientSize = new System.Drawing.Size(880, 648);
            Controls.Add(lblBaslik);
            Controls.Add(lblAciklama);
            Controls.Add(pnlDosyaKart);
            Controls.Add(lblFilamentler);
            Controls.Add(btnSatirEkle);
            Controls.Add(btnSatirSil);
            Controls.Add(gridFilamentler);
            Controls.Add(pnlSonuc);
            Controls.Add(pnlKayitKart);
            Controls.Add(btnOneri);
            Controls.Add(btnKapat);
            Controls.Add(btnKaydet);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BaskiForm";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Yetecek mi?";
            Load += BaskiForm_Load;
            ((System.ComponentModel.ISupportInitialize)pnlDosyaKart).EndInit();
            pnlDosyaKart.ResumeLayout(false);
            pnlDosyaKart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtModel.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbPlaka.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridFilamentler).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewFilamentler).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoMakara).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoGram).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlSonuc).EndInit();
            pnlSonuc.ResumeLayout(false);
            pnlSonuc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pnlKayitKart).EndInit();
            pnlKayitKart.ResumeLayout(false);
            pnlKayitKart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnOran.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.PanelControl pnlDosyaKart;
        private DevExpress.XtraEditors.LabelControl lblModel;
        private DevExpress.XtraEditors.TextEdit txtModel;
        private DevExpress.XtraEditors.LabelControl lblDosya;
        private DevExpress.XtraEditors.SimpleButton btnDosyaSec;
        private DevExpress.XtraEditors.LabelControl lblDosyaAdi;
        private DevExpress.XtraEditors.LabelControl lblDosyaBilgisi;
        private DevExpress.XtraEditors.LabelControl lblPlaka;
        private DevExpress.XtraEditors.ComboBoxEdit cmbPlaka;
        private DevExpress.XtraEditors.LabelControl lblFilamentler;
        private DevExpress.XtraEditors.SimpleButton btnSatirEkle;
        private DevExpress.XtraEditors.SimpleButton btnSatirSil;
        private DevExpress.XtraGrid.GridControl gridFilamentler;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewFilamentler;
        private DevExpress.XtraGrid.Columns.GridColumn colRenk;
        private DevExpress.XtraGrid.Columns.GridColumn colDosyada;
        private DevExpress.XtraGrid.Columns.GridColumn colMakara;
        private DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox repoMakara;
        private DevExpress.XtraGrid.Columns.GridColumn colGram;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repoGram;
        private DevExpress.XtraGrid.Columns.GridColumn colKalan;
        private DevExpress.XtraGrid.Columns.GridColumn colSonuc;
        private DevExpress.XtraEditors.PanelControl pnlSonuc;
        private DevExpress.XtraEditors.LabelControl lblSonucBaslik;
        private DevExpress.XtraEditors.LabelControl lblSonucAyrinti;
        private DevExpress.XtraEditors.HyperlinkLabelControl lnkPayAyari;
        private DevExpress.XtraEditors.PanelControl pnlKayitKart;
        private DevExpress.XtraEditors.LabelControl lblDurum;
        private DevExpress.XtraEditors.ComboBoxEdit cmbDurum;
        private DevExpress.XtraEditors.LabelControl lblOran;
        private DevExpress.XtraEditors.SpinEdit spnOran;
        private DevExpress.XtraEditors.LabelControl lblKayitMesaji;
        private DevExpress.XtraEditors.SimpleButton btnOneri;
        private DevExpress.XtraEditors.SimpleButton btnKapat;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
    }
}
