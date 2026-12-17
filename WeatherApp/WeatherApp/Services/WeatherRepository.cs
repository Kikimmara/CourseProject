using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WeatherApp.Data;
using WeatherApp.Models;

namespace WeatherApp.Services
{
    public class WeatherRepository
    {
        private readonly WeatherDbContext _db;

        public WeatherRepository(WeatherDbContext db) => _db = db;

        public async Task<WeatherRecord> SaveAsync(
            string query, GeocodingResult location, WeatherResponse weather)
        {
            Settlement? settlement = await _db.Settlements.FirstOrDefaultAsync(s =>
                s.Name == location.Name &&
                s.CountryCode == location.CountryCode &&
                Math.Abs(s.Latitude - location.Latitude) < 0.0001 &&
                Math.Abs(s.Longitude - location.Longitude) < 0.0001);

            if (settlement == null)
            {
                settlement = new Settlement
                {
                    Name = location.Name,
                    Country = weather.Country,
                    CountryCode = location.CountryCode,
                    Latitude = location.Latitude,
                    Longitude = location.Longitude
                };
                _db.Settlements.Add(settlement);
            }

            var record = new WeatherRecord
            {
                Settlement = settlement,
                Temperature = weather.Temperature,
                FeelsLike = weather.FeelsLike,
                Humidity = (int)Math.Round(weather.Humidity),
                WindSpeed = weather.WindSpeed,
                WindDirection = weather.WindDirection,
                Pressure = weather.Pressure,
                Precipitation = weather.Precipitation,
                CloudCover = weather.CloudCover,
                Description = weather.Description,
                RecordedAt = DateTime.Now
            };
            _db.WeatherRecords.Add(record);

            _db.SearchHistory.Add(new SearchHistory
            {
                Query = query,
                Settlement = settlement,
                WeatherRecord = record,
                SearchedAt = DateTime.Now
            });

            await _db.SaveChangesAsync();
            return record;
        }

        public async Task<WeatherRecord?> GetLastForAsync(string query)
        {
            return await _db.WeatherRecords
                .Include(w => w.Settlement)
                .Where(w => w.Settlement!.Name == query)
                .OrderByDescending(w => w.RecordedAt)
                .FirstOrDefaultAsync();
        }

        public async Task<List<SearchHistory>> GetHistoryAsync(int take = 50)
        {
            return await _db.SearchHistory
                .Include(h => h.Settlement)
                .Include(h => h.WeatherRecord)
                .OrderByDescending(h => h.SearchedAt)
                .Take(take)
                .ToListAsync();
        }
    }
}
