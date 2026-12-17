using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Text;
using WeatherApp.Models;
using System.Threading.Tasks;

namespace WeatherApp.Data
{
    public class WeatherDbContext : DbContext
    {
        public DbSet<Settlement> Settlements => Set<Settlement>();
        public DbSet<WeatherRecord> WeatherRecords => Set<WeatherRecord>();
        public DbSet<SearchHistory> SearchHistory => Set<SearchHistory>();

        public static string DbPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "WeatherApp", "weather.db");

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DbPath)!);
            options.UseSqlite($"Data Source={DbPath}");
        }

        protected override void OnModelCreating(ModelBuilder model)
        {
            model.Entity<Settlement>()
                 .HasIndex(s => new { s.Name, s.CountryCode });

            model.Entity<Settlement>()
                 .HasMany(s => s.WeatherRecords)
                 .WithOne(w => w.Settlement!)
                 .HasForeignKey(w => w.SettlementId)
                 .OnDelete(DeleteBehavior.Cascade);

            model.Entity<SearchHistory>()
                 .HasOne(h => h.Settlement)
                 .WithMany(s => s.Searches)
                 .HasForeignKey(h => h.SettlementId)
                 .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
