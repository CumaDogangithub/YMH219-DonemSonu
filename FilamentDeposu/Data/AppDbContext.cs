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

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // .db dosyasını her zaman .exe'nin çalıştığı klasöre oluşturur
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "filament_takip.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
    }
}