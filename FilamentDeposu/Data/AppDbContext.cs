using FilamentDeposu.Models;
using Microsoft.Data.Sqlite;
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

        public const string DosyaAdi = "filament_takip.db";

        /// <summary>
        /// Verilerin durduğu klasör: %LocalAppData%\FilamentDeposu. Programın klasöründen ayrıdır;
        /// program silinse ya da yeniden derlense de veriler kalır.
        /// </summary>
        public static string VarsayilanKlasor =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FilamentDeposu");

        /// <summary>
        /// Veritabanı dosyasının yolu. Varsayılan: veri klasöründeki filament_takip.db.
        /// Testler her test için ayrı bir geçici dosya verir (FilamentDeposu.Tests).
        /// </summary>
        public static string VeritabaniYolu { get; set; } = Path.Combine(VarsayilanKlasor, DosyaAdi);

        private readonly string _dosya;

        public AppDbContext() : this(VeritabaniYolu)
        {
        }

        /// <summary>Belirli bir veritabanı dosyasını açar (geri yüklenecek yedek hazırlanırken).</summary>
        public AppDbContext(string dosya)
        {
            _dosya = dosya;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(new SqliteConnectionStringBuilder { DataSource = _dosya }.ToString());
        }
    }
}