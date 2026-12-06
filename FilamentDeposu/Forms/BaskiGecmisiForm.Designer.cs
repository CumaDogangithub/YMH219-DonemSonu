namespace FilamentDeposu.Forms
{
    partial class BaskiGecmisiForm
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
            gridBaskilar = new DevExpress.XtraGrid.GridControl();
            gridViewBaskilar = new DevExpress.XtraGrid.Views.Grid.GridView();
            colTarih = new DevExpress.XtraGrid.Columns.GridColumn();
            colModel = new DevExpress.XtraGrid.Columns.GridColumn();
            colFilament = new DevExpress.XtraGrid.Columns.GridColumn();
            colRenk = new DevExpress.XtraGrid.Columns.GridColumn();
            colTahmini = new DevExpress.XtraGrid.Columns.GridColumn();
            colKullanilan = new DevExpress.XtraGrid.Columns.GridColumn();
            colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            pnlAlt = new DevExpress.XtraEditors.PanelControl();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            btnBambuStudio = new DevExpress.XtraEditors.SimpleButton();
            lblSilAciklama = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)gridBaskilar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewBaskilar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
            pnlAlt.SuspendLayout();
            SuspendLayout();
            //
            // gridBaskilar
            //
            gridBaskilar.Dock = System.Windows.Forms.DockStyle.Fill;
            gridBaskilar.Location = new System.Drawing.Point(12, 12);
            gridBaskilar.MainView = gridViewBaskilar;
            gridBaskilar.Name = "gridBaskilar";
            gridBaskilar.Size = new System.Drawing.Size(876, 448);
            gridBaskilar.TabIndex = 0;
            gridBaskilar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewBaskilar });
            //
            // gridViewBaskilar
            //
            gridViewBaskilar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colTarih, colModel, colFilament, colRenk, colTahmini, colKullanilan, colDurum });
            gridViewBaskilar.GridControl = gridBaskilar;
            gridViewBaskilar.Name = "gridViewBaskilar";
            gridViewBaskilar.OptionsBehavior.Editable = false;
            gridViewBaskilar.OptionsDetail.EnableMasterViewMode = false;
            gridViewBaskilar.OptionsFind.AlwaysVisible = true;
            gridViewBaskilar.OptionsView.ShowGroupPanel = false;
            gridViewBaskilar.OptionsView.ShowIndicator = false;
            gridViewBaskilar.RowHeight = 32;
            gridViewBaskilar.CustomDrawCell += gridViewBaskilar_CustomDrawCell;
            gridViewBaskilar.CustomDrawEmptyForeground += gridViewBaskilar_CustomDrawEmptyForeground;
            gridViewBaskilar.FocusedRowChanged += gridViewBaskilar_FocusedRowChanged;
            //
            // colTarih
            //
            colTarih.Caption = "Tarih";
            colTarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            colTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colTarih.FieldName = "Tarih";
            colTarih.Name = "colTarih";
            colTarih.Visible = true;
            colTarih.VisibleIndex = 0;
            colTarih.Width = 120;
            //
            // colModel
            //
            colModel.Caption = "Model";
            colModel.FieldName = "Model";
            colModel.Name = "colModel";
            colModel.Visible = true;
            colModel.VisibleIndex = 1;
            colModel.Width = 220;
            //
            // colFilament
            //
            colFilament.Caption = "Filament";
            colFilament.FieldName = "Filament";
            colFilament.Name = "colFilament";
            colFilament.Visible = true;
            colFilament.VisibleIndex = 2;
            colFilament.Width = 180;
            //
            // colRenk  (özel çizim: makaraların renk kareleri)
            //
            colRenk.Caption = "Renk";
            colRenk.FieldName = "RenkKodu";
            colRenk.Name = "colRenk";
            colRenk.Visible = true;
            colRenk.VisibleIndex = 3;
            colRenk.Width = 100;
            //
            // colTahmini
            //
            colTahmini.Caption = "Tahmini (g)";
            colTahmini.DisplayFormat.FormatString = "0.#";
            colTahmini.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colTahmini.FieldName = "TahminiGram";
            colTahmini.Name = "colTahmini";
            colTahmini.Visible = true;
            colTahmini.VisibleIndex = 4;
            colTahmini.Width = 80;
            //
            // colKullanilan
            //
            colKullanilan.Caption = "Kullanılan (g)";
            colKullanilan.DisplayFormat.FormatString = "0.#";
            colKullanilan.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colKullanilan.FieldName = "KullanilanGram";
            colKullanilan.Name = "colKullanilan";
            colKullanilan.Visible = true;
            colKullanilan.VisibleIndex = 5;
            colKullanilan.Width = 80;
            //
            // colDurum
            //
            colDurum.Caption = "Durum";
            colDurum.FieldName = "Durum";
            colDurum.Name = "colDurum";
            colDurum.Visible = true;
            colDurum.VisibleIndex = 6;
            colDurum.Width = 90;
            //
            // pnlAlt
            //
            pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlAlt.Controls.Add(btnBambuStudio);
            pnlAlt.Controls.Add(btnSil);
            pnlAlt.Controls.Add(lblSilAciklama);
            pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlAlt.Location = new System.Drawing.Point(12, 460);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new System.Drawing.Size(876, 48);
            pnlAlt.TabIndex = 1;
            //
            // btnSil
            //
            btnSil.Enabled = false;
            btnSil.Location = new System.Drawing.Point(188, 12);
            btnSil.Name = "btnSil";
            btnSil.Size = new System.Drawing.Size(130, 32);
            btnSil.TabIndex = 1;
            btnSil.Text = "Baskıyı sil";
            btnSil.Click += btnSil_Click;
            //
            // btnBambuStudio
            //
            btnBambuStudio.Enabled = false;
            btnBambuStudio.Location = new System.Drawing.Point(0, 12);
            btnBambuStudio.Name = "btnBambuStudio";
            btnBambuStudio.Size = new System.Drawing.Size(180, 32);
            btnBambuStudio.TabIndex = 0;
            btnBambuStudio.Text = "Bambu Studio'da aç";
            btnBambuStudio.ToolTip = "Seçili baskının .gcode.3mf dosyasını Bambu Studio'da açar";
            btnBambuStudio.Click += btnBambuStudio_Click;
            //
            // lblSilAciklama
            //
            lblSilAciklama.Appearance.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblSilAciklama.Appearance.Options.UseForeColor = true;
            lblSilAciklama.Location = new System.Drawing.Point(330, 20);
            lblSilAciklama.Name = "lblSilAciklama";
            lblSilAciklama.TabIndex = 2;
            lblSilAciklama.Text = "Silinen baskıda düşülen gramlar makaralara geri eklenir.";
            //
            // BaskiGecmisiForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            ClientSize = new System.Drawing.Size(900, 520);
            Controls.Add(gridBaskilar);
            Controls.Add(pnlAlt);
            MinimizeBox = false;
            Name = "BaskiGecmisiForm";
            Padding = new System.Windows.Forms.Padding(12);
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Baskı Geçmişi";
            Load += BaskiGecmisiForm_Load;
            ((System.ComponentModel.ISupportInitialize)gridBaskilar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewBaskilar).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridBaskilar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewBaskilar;
        private DevExpress.XtraGrid.Columns.GridColumn colTarih;
        private DevExpress.XtraGrid.Columns.GridColumn colModel;
        private DevExpress.XtraGrid.Columns.GridColumn colFilament;
        private DevExpress.XtraGrid.Columns.GridColumn colRenk;
        private DevExpress.XtraGrid.Columns.GridColumn colTahmini;
        private DevExpress.XtraGrid.Columns.GridColumn colKullanilan;
        private DevExpress.XtraGrid.Columns.GridColumn colDurum;
        private DevExpress.XtraEditors.PanelControl pnlAlt;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnBambuStudio;
        private DevExpress.XtraEditors.LabelControl lblSilAciklama;
    }
}
