using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilamentDeposu.Models
{
    public class Spool
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;      // Generic, Bambu Lab, eSUN
        public string Material { get; set; } = string.Empty;   // PLA High Speed, PETG, ABS
        public string Color { get; set; } = string.Empty;      // Renk adı (Mavi, Siyah); özel renkte boş kalabilir
        public string ColorHex { get; set; } = "#FFFFFF";      // Renk kodu (#46A8F9)
        public double Diameter { get; set; } = 1.75;           // Filament çapı (mm)
        public double InitialWeight { get; set; } = 1000;      // Toplam net ağırlık (g)
        public double RemainingWeight { get; set; } = 1000;    // Mevcut (kalan) net ağırlık (g)
        public string Note { get; set; } = string.Empty;       // En fazla 50 karakter
        public bool IsLoaded { get; set; }                     // Şu an yazıcıda mı (Slot boş değilse true)
        public string Slot { get; set; } = string.Empty;       // "" rafta, "EXT" harici makara, "A1"…"D4" AMS yuvası
        public bool IsActive { get; set; } = true;             // Silinen makarayı gizlemek için
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>Kalan filament bu gramın altına inince makara "az kaldı" sayılır.</summary>
        public const double AzKalanSiniriGram = 150;

        // ---- Aşağıdakilerin veritabanında sütunu yok; ekranda göstermek için hesaplanır ----

        /// <summary>Listede görünen ad: "Generic PLA High Speed"</summary>
        [NotMapped]
        public string DisplayName => $"{Brand} {Material}".Trim();

        /// <summary>Gruplama anahtarı (aynı marka + malzeme aynı grupta toplanır).</summary>
        [NotMapped]
        public string GroupName => DisplayName;

        /// <summary>Listede "Renk" sütunu: renk adı yoksa renk kodu.</summary>
        [NotMapped]
        public string ColorLabel => string.IsNullOrWhiteSpace(Color) ? ColorHex.ToUpperInvariant() : Color;

        [NotMapped]
        public bool AzKaldi => RemainingWeight < AzKalanSiniriGram;

        /// <summary>"Rafta", "Harici" ya da "AMS A2".</summary>
        [NotMapped]
        public string KonumKisa => YaziciKonumu.KisaAd(Slot);

        [NotMapped]
        public double RemainingPercent => InitialWeight > 0
            ? Math.Round(RemainingWeight / InitialWeight * 100, 1)
            : 0;
    }
}
