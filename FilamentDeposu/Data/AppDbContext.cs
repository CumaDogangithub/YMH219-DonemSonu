using FilamentDeposu.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;

namespace FilamentDeposu.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Spool> Spools { get; set; }
        public DbSet<PrintJob> PrintJobs { get; set; }
        public DbSet<PrinterConfig> PrinterConfigs { get; set; }
        public DbSet<CatalogEntry> CatalogEntries => Set<CatalogEntry>();   // kullanıcının eklediği marka/malzemeler
        public DbSet<PrintJobFilament> PrintJobFilaments => Set<PrintJobFilament>(); // baskı + filament satırları
        public DbSet<AppSetting> AppSettings => Set<AppSetting>();                // uygulama ayarları

        /// <summary>
        /// Veritabanı dosyasının yolu. Varsayılan: .exe'nin çalıştığı klasördeki filament_takip.db.
        /// Testler her test için ayrı bir geçici dosya verir (FilamentDeposu.Tests).
        /// </summary>
        public static string VeritabaniYolu { get; set; } =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "filament_takip.db");

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite($"Data Source={VeritabaniYolu}");
        }
    }
}