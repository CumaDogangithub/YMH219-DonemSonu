namespace FilamentDeposu.Models
{
    /// <summary>
    /// Bir baskı. Hangi makaradan kaç gram harcandığı <see cref="Filaments"/> satırlarındadır
    /// (çok renkli AMS baskısında her makara için bir satır).
    /// </summary>
    public class PrintJob
    {
        public const string Basiliyor = "Running";
        public const string Tamamlandi = "Completed";
        public const string Basarisiz = "Failed";
        public const string IptalEdildi = "Cancelled";
        /// <summary>Yazıcıdan otomatik kaydedilen baskının bitişi görülmedi (uygulama kapalıydı); gram düşülmedi.</summary>
        public const string Bilinmiyor = "Unknown";

        public int Id { get; set; }
        public string ModelName { get; set; } = string.Empty;
        public int SpoolId { get; set; }                       // Ana makara (ilk filament satırı); eski kayıtlarla uyum için
        public Spool? Spool { get; set; }
        public double EstimatedGrams { get; set; }             // Slicer tahmini, tüm filamentlerin toplamı (g)
        public double ActualUsedGrams { get; set; }            // Gerçekleşen harcama, toplam (g)
        public string Status { get; set; } = Basiliyor;       // Running, Completed, Failed, Cancelled, Unknown
        public DateTime PrintDate { get; set; } = DateTime.Now; // Başlangıç
        public DateTime? FinishedAt { get; set; }              // Bitiş (bilinmiyorsa boş)
        public string FileName { get; set; } = string.Empty;   // .gcode.3mf dosya adı (elle girilen baskıda boş)
        public string FilePath { get; set; } = string.Empty;   // Dosyanın tam yolu ("Bambu Studio'da aç" için; elle girilen baskıda boş)
        public int PlateIndex { get; set; }                    // Dosyadaki plaka no (bilinmiyorsa 0)
        public int EstimatedSeconds { get; set; }              // Slicer'ın tahmini süresi (sn)
        public string Note { get; set; } = string.Empty;
        /// <summary>Yazıcının baskı görevi numarası (task_id); yazıcıdan otomatik kaydedilen baskıda dolu, elle girilende boş.</summary>
        public string PrinterTaskId { get; set; } = string.Empty;

        public List<PrintJobFilament> Filaments { get; set; } = new();
    }
}
