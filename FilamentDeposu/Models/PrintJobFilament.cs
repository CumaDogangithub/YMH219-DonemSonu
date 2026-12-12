namespace FilamentDeposu.Models
{
    /// <summary>Bir baskıda bir makaradan harcanan filament (baskı + filament satırı).</summary>
    public class PrintJobFilament
    {
        public int Id { get; set; }
        public int PrintJobId { get; set; }
        public PrintJob? PrintJob { get; set; }
        public int SpoolId { get; set; }
        public Spool? Spool { get; set; }
        public int FilamentNo { get; set; }                    // Dosyadaki filament sırası (1, 2…); elle girilende 0
        public string Type { get; set; } = string.Empty;       // Dosyadaki filament türü (PLA, PETG…)
        public string ColorHex { get; set; } = string.Empty;   // Dosyadaki renk (#RRGGBB)
        public double EstimatedGrams { get; set; }             // Slicer tahmini (g)
        public double UsedGrams { get; set; }                  // Makaradan düşülen (g)
        public double ShortGrams { get; set; }                 // Makarada kalmadığı için düşülemeyen kısım (g; makara 0 g'a indiyse)
    }
}
