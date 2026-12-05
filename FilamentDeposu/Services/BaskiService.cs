using FilamentDeposu.Data;
using Microsoft.EntityFrameworkCore;

namespace FilamentDeposu.Services
{
    /// <summary>Baskı geçmişi penceresinde bir satır.</summary>
    public class BaskiSatiri
    {
        public DateTime Tarih { get; set; }
        public string Model { get; set; } = string.Empty;
        public string Filament { get; set; } = string.Empty;
        public string RenkKodu { get; set; } = string.Empty;
        public double TahminiGram { get; set; }
        public double KullanilanGram { get; set; }
        public string Durum { get; set; } = string.Empty;
    }

    /// <summary>
    /// Baskı kayıtları (PrintJobs). Şimdilik yalnızca okuma var;
    /// yazıcıdan gelen baskıların otomatik kaydı bir sonraki adımda buraya eklenecek.
    /// </summary>
    public class BaskiService
    {
        public List<BaskiSatiri> TumBaskilariGetir()
        {
            using var db = new AppDbContext();
            return db.PrintJobs
                .AsNoTracking()
                .Include(b => b.Spool)
                .OrderByDescending(b => b.PrintDate)
                .ToList()
                .Select(b => new BaskiSatiri
                {
                    Tarih = b.PrintDate,
                    Model = b.ModelName,
                    Filament = b.Spool == null ? "-" : b.Spool.DisplayName,
                    RenkKodu = b.Spool?.ColorHex ?? "#FFFFFF",
                    TahminiGram = b.EstimatedGrams,
                    KullanilanGram = b.ActualUsedGrams,
                    Durum = DurumMetni(b.Status)
                })
                .ToList();
        }

        /// <summary>Seçili makarayla yapılmış son baskılar (detay panelindeki "Son baskılar").</summary>
        public List<BaskiSatiri> MakaraninSonBaskilari(int makaraId, int adet = 5)
        {
            using var db = new AppDbContext();
            return db.PrintJobs
                .AsNoTracking()
                .Where(b => b.SpoolId == makaraId)
                .OrderByDescending(b => b.PrintDate)
                .Take(adet)
                .ToList()
                .Select(b => new BaskiSatiri
                {
                    Tarih = b.PrintDate,
                    Model = b.ModelName,
                    TahminiGram = b.EstimatedGrams,
                    KullanilanGram = b.ActualUsedGrams,
                    Durum = DurumMetni(b.Status)
                })
                .ToList();
        }

        public static string DurumMetni(string durum) => durum switch
        {
            "Running" => "Basılıyor",
            "Completed" => "Tamamlandı",
            "Failed" => "Başarısız",
            _ => durum
        };
    }
}
