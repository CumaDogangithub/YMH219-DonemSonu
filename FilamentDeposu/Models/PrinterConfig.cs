using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilamentDeposu.Models
{
    /// <summary>Yazıcı bağlantı ayarları (PrinterConfigs tablosu; uygulama ilk satırı kullanır, bkz. YaziciAyarService).</summary>
    public class PrinterConfig
    {
        public int Id { get; set; }
        public string Name { get; set; } = "Bambu Lab";
        public string IpAddress { get; set; } = string.Empty;
        /// <summary>Erişim kodu, Windows DPAPI ile şifrelenmiş olarak (Base64). Düz metin tutulmaz.</summary>
        public string AccessCode { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
    }
}
