using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilamentDeposu.Models
{
    public class PrintJob
    {
        public int Id { get; set; }
        public string ModelName { get; set; } = string.Empty;
        public int SpoolId { get; set; }
        public Spool? Spool { get; set; }                      // Makara ilişkisi
        public double EstimatedGrams { get; set; }             // Slicer tahmini (g)
        public double ActualUsedGrams { get; set; }            // Gerçekleşen harcama (g)
        public string Status { get; set; } = "Running";        // Running, Completed, Failed
        public DateTime PrintDate { get; set; } = DateTime.Now;
    }
}
