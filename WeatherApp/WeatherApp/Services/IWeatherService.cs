using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherApp.Models;

namespace WeatherApp.Services
{
    public interface IWeatherService
    {
        Task<WeatherResponse> GetWeatherAsync(string locationName);

        Task<(string City, List<DayForecastItem> Days)> GetDailyForecastAsync(
            string locationName, int days = 7);

        Task<(string City, List<HourForecastItem> Hours)> GetHourlyForecastAsync(
            string locationName, DateTime start, DateTime end);
    }
}
