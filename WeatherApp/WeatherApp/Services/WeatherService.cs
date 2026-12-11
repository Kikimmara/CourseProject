using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Globalization;
using System.Net.Http.Json;
using WeatherApp.Models;

namespace WeatherApp.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient = new();
        //private readonly string _apiKey = apiKey;
        //private const string BaseUrl = "https://api.openweathermap.org/data/2.5/weather";


        //private static string ConvertQParamsToString(Dictionary<string, string> queryParams)
        //{
        //    return string.Join(
        //        "&",
        //        queryParams.Select(kvp =>
        //            $"{Uri.EscapeDataString(kvp.Key)} = {Uri.EscapeDataString(kvp.Value)}"
        //        )
        //    );
        //}

        public async Task<WeatherResponse> GetWeatherAsync(string locationName)
        {
            try
            {
                GeocodingResult location = await GetLocationAsync(locationName);

                ForecastResponse forecast = await GetForecastAsync(
                    location.Latitude,
                    location.Longitude);

                CurrentWeather current = forecast.Current
                    ?? throw new Exception("No current weather data.");

                return new WeatherResponse
                {
                    CityName = location.Name,
                    Country = location.CountryCode ?? "",
                    Temperature = current.Temperature,
                    FeelsLike = current.ApparentTemperature,
                    Humidity = current.Humidity,
                    WindSpeed = current.WindSpeed,
                    WindDirection = current.WindDirection,
                    Pressure = current.Pressure,
                    Precipitation = current.Precipitation,
                    CloudCover = current.CloudCover,
                    Description = GetWeatherDescription(current.WeatherCode)
                };
            }
            catch (Exception ex) 
            {
                throw new Exception($"Error fetching weather data: {ex.Message}");
            }
        }

        private async Task<GeocodingResult> GetLocationAsync(string name)
        {
            string url =
                "https://geocoding-api.open-meteo.com/v1/search" +
                $"?name={Uri.EscapeDataString(name)}" +
                "&count=1&language=en&format=json";

            GeocodingResponse? response =
                await _httpClient.GetFromJsonAsync<GeocodingResponse>(url);

            return response?.Results?.FirstOrDefault()
                ?? throw new Exception("Location not found.");
        }

        private async Task<ForecastResponse> GetForecastAsync(
            double latitude,
            double longitude)
        {
            string lat = latitude.ToString(CultureInfo.InvariantCulture);
            string lon = longitude.ToString(CultureInfo.InvariantCulture);

            string url =
                "https://api.open-meteo.com/v1/forecast" +
                $"?latitude={lat}&longitude={lon}" +
                "&current=temperature_2m,relative_humidity_2m," +
                "apparent_temperature,precipitation,weather_code," +
                "cloud_cover,pressure_msl,wind_speed_10m,wind_direction_10m" +
                "&wind_speed_unit=ms&timezone=auto";

            ForecastResponse? response =
            await _httpClient.GetFromJsonAsync<ForecastResponse>(url);

            return response ?? throw new Exception("Failed to read weather data.");
        }

        public static string GetWindDirection(double degrees)
        {
            string[] names = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };
            int index = (int)Math.Round(degrees / 45.0) % 8;
            return names[index];
        }

        public static string GetWeatherDescription(int code)
        {
            return code switch
            {
                0 => "Clear sky",
                1 => "Mainly clear",
                2 => "Partly cloudy",
                3 => "Overcast",
                45 => "Fog",
                48 => "Depositing rime fog",
                51 => "Light drizzle",
                53 => "Moderate drizzle",
                55 => "Dense drizzle",
                56 => "Light freezing drizzle",
                57 => "Dense freezing drizzle",
                61 => "Slight rain",
                63 => "Moderate rain",
                65 => "Heavy rain",
                66 => "Light freezing rain",
                67 => "Heavy freezing rain",
                71 => "Slight snowfall",
                73 => "Moderate snowfall",
                75 => "Heavy snowfall",
                77 => "Snow grains",
                80 => "Slight rain showers",
                81 => "Moderate rain showers",
                82 => "Violent rain showers",
                85 => "Slight snow showers",
                86 => "Heavy snow showers",
                95 => "Thunderstorm",
                96 => "Thunderstorm with slight hail",
                97 => "Heavy thunderstorm",
                99 => "Thunderstorm with heavy hail",
                _ => "Unknown"
            };
        }

        public async Task<(string City, List<DayForecastItem> Days)> GetDailyForecastAsync(
    string locationName, int days = 7)
        {
            GeocodingResult location = await GetLocationAsync(locationName);

            string lat = location.Latitude.ToString(CultureInfo.InvariantCulture);
            string lon = location.Longitude.ToString(CultureInfo.InvariantCulture);

            string url =
                "https://api.open-meteo.com/v1/forecast" +
                $"?latitude={lat}&longitude={lon}" +
                "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_sum" +
                $"&forecast_days={days}&timezone=auto";

            var response = await _httpClient.GetFromJsonAsync<DailyForecastResponse>(url)
                ?? throw new Exception("Failed to read forecast data.");
            var d = response.Daily ?? throw new Exception("No daily data.");

            var items = new List<DayForecastItem>();
            for (int i = 0; i < d.Time.Count; i++)
            {
                var date = DateTime.Parse(d.Time[i], CultureInfo.InvariantCulture);
                items.Add(new DayForecastItem
                {
                    Date = date.ToString("ddd, dd MMM", CultureInfo.InvariantCulture),
                    Description = GetWeatherDescription(d.WeatherCode[i]),
                    TempMax = $"{Math.Round(d.TempMax[i])}°",
                    TempMin = $"{Math.Round(d.TempMin[i])}°",
                    Precipitation = $"{d.PrecipitationSum[i]} mm"
                });
            }
            return (location.Name, items);
        }
    }
}
