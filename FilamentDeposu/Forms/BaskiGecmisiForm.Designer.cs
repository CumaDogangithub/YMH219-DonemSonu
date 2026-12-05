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
            ((System.ComponentModel.ISupportInitialize)gridBaskilar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewBaskilar).BeginInit();
            SuspendLayout();
            //
            // gridBaskilar
            //
            gridBaskilar.Dock = System.Windows.Forms.DockStyle.Fill;
            gridBaskilar.Location = new System.Drawing.Point(12, 12);
            gridBaskilar.MainView = gridViewBaskilar;
            gridBaskilar.Name = "gridBaskilar";
            gridBaskilar.Size = new System.Drawing.Size(876, 496);
            gridBaskilar.TabIndex = 0;
            gridBaskilar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewBaskilar });
            //
            // gridViewBaskilar
            //
            gridViewBaskilar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colTarih, colModel, colFilament, colRenk, colTahmini, colKullanilan, colDurum });
            gridViewBaskilar.GridControl = gridBaskilar;
            gridViewBaskilar.Name = "gridViewBaskilar";
            gridViewBaskilar.OptionsBehavior.Editable = false;
            gridViewBaskilar.OptionsFind.AlwaysVisible = true;
            gridViewBaskilar.OptionsView.ShowGroupPanel = false;
            gridViewBaskilar.OptionsView.ShowIndicator = false;
            gridViewBaskilar.RowHeight = 32;
            gridViewBaskilar.CustomDrawCell += gridViewBaskilar_CustomDrawCell;
            gridViewBaskilar.CustomDrawEmptyForeground += gridViewBaskilar_CustomDrawEmptyForeground;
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
            // colRenk  (özel çizim: renk karesi + kod)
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
            // BaskiGecmisiForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            ClientSize = new System.Drawing.Size(900, 520);
            Controls.Add(gridBaskilar);
            MinimizeBox = false;
            Name = "BaskiGecmisiForm";
            Padding = new System.Windows.Forms.Padding(12);
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Baskı Geçmişi";
            Load += BaskiGecmisiForm_Load;
            ((System.ComponentModel.ISupportInitialize)gridBaskilar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewBaskilar).EndInit();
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
    }
}
