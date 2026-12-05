using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilamentDeposu.Models
{
    public class PrinterConfig
    {
        public int Id { get; set; }
        public string Name { get; set; } = "Bambu Lab";
        public string IpAddress { get; set; } = string.Empty;
        public string AccessCode { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
    }
}
