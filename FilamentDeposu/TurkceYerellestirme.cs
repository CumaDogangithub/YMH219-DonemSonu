using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;

namespace FilamentDeposu
{
    /// <summary>
    /// DevExpress'in kendi yazılarını (mesaj kutusu düğmeleri, metin kutusu sağ tık menüsü,
    /// tablo arama çubuğu) Türkçeye çevirir. Program.cs'te uygulama başlarken bir kez çağrılır.
    /// </summary>
    internal static class TurkceYerellestirme
    {
        public static void Uygula()
        {
            Localizer.Active = new EditorYazilari();
            GridLocalizer.Active = new TabloYazilari();
        }

        private sealed class EditorYazilari : Localizer
        {
            public override string GetLocalizedString(StringId id) => id switch
            {
                StringId.XtraMessageBoxOkButtonText => "Tamam",
                StringId.XtraMessageBoxCancelButtonText => "İptal",
                StringId.XtraMessageBoxYesButtonText => "Evet",
                StringId.XtraMessageBoxNoButtonText => "Hayır",
                StringId.XtraMessageBoxAbortButtonText => "Durdur",
                StringId.XtraMessageBoxRetryButtonText => "Yeniden dene",
                StringId.XtraMessageBoxIgnoreButtonText => "Yok say",
                StringId.TextEditMenuUndo => "Geri al",
                StringId.TextEditMenuCut => "Kes",
                StringId.TextEditMenuCopy => "Kopyala",
                StringId.TextEditMenuPaste => "Yapıştır",
                StringId.TextEditMenuDelete => "Sil",
                StringId.TextEditMenuSelectAll => "Tümünü seç",
                _ => base.GetLocalizedString(id)
            };
        }

        private sealed class TabloYazilari : GridLocalizer
        {
            public override string GetLocalizedString(GridStringId id) => id switch
            {
                GridStringId.FindControlFindButton => "Bul",
                GridStringId.FindControlClearButton => "Temizle",
                GridStringId.FindNullPrompt => "Aramak için yaz…",
                _ => base.GetLocalizedString(id)
            };
        }
    }
}
