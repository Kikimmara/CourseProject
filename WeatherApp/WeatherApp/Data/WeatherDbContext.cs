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
        public static readonly string DbPath =
            Path.Combine(AppContext.BaseDirectory, "weather.db");

        public WeatherDbContext()
        {
            Database.EnsureCreated();
            System.Diagnostics.Debug.WriteLine($"DB PATH: {DbPath}");

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = $"Data Source={DbPath}";
            optionsBuilder.UseSqlite(connectionString);
            optionsBuilder.LogTo(
                msg => System.Diagnostics.Debug.WriteLine(msg),
                new[] { DbLoggerCategory.Database.Command.Name },
                Microsoft.Extensions.Logging.LogLevel.Information);
        }

        public DbSet<Settlement> Settlements => Set<Settlement>();
        public DbSet<WeatherRecord> WeatherRecords => Set<WeatherRecord>();
        public DbSet<SearchHistory> SearchHistory => Set<SearchHistory>();
    }
}
