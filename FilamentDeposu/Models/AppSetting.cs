using System.ComponentModel.DataAnnotations;

namespace FilamentDeposu.Models
{
    /// <summary>Uygulama ayarı (anahtar → değer). Örn. "GuvenlikPayiYuzde" → "10".</summary>
    public class AppSetting
    {
        [Key]
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }
}
