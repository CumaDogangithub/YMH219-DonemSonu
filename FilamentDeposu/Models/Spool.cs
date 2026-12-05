using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilamentDeposu.Models
{
    public class Spool
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;      // eSUN, Sunlu, Bambu
        public string Material { get; set; } = string.Empty;   // PLA+, PETG, ABS-CF, ASA
        public string Color { get; set; } = string.Empty;      // Siyah, Beyaz
        public double InitialWeight { get; set; } = 1000;      // İlk ağırlık (g)
        public double RemainingWeight { get; set; } = 1000;    // Kalan ağırlık (g)
        public bool IsActive { get; set; } = true;             // Biten makarayı gizlemek için
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
