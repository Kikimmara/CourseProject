using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace WeatherApp.Models
{
    public class WeatherResponse
    {
        public required string CityName { get; set; }
        public required string Country { get; set; }
        public double Temperature { get; set; }
        public double FeelsLike { get; set; }
        public double Humidity { get; set; }
        public double WindSpeed { get; set; }
        public double WindDirection { get; set; }
        public double Pressure { get; set; }
        public double Precipitation { get; set; }
        public double CloudCover { get; set; }
        public required string Description { get; set; }
    }

    public class GeocodingResponse
    {
        [JsonPropertyName("results")]
        public List<GeocodingResult>? Results { get; set; }
    }

    public class GeocodingResult
    {
        [JsonPropertyName("name")]
        public required string Name { get; set; }

        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }

        [JsonPropertyName("country_code")]
        public string? CountryCode { get; set; }
    }

    public class ForecastResponse
    {
        [JsonPropertyName("current")]
        public CurrentWeather? Current { get; set; }
    }

    public class CurrentWeather
    {
        [JsonPropertyName("temperature_2m")]
        public double Temperature { get; set; }

        [JsonPropertyName("apparent_temperature")]
        public double ApparentTemperature { get; set; }

        [JsonPropertyName("relative_humidity_2m")]
        public double Humidity { get; set; }

        [JsonPropertyName("precipitation")]
        public double Precipitation { get; set; }

        [JsonPropertyName("cloud_cover")]
        public double CloudCover { get; set; }

        [JsonPropertyName("pressure_msl")]
        public double Pressure { get; set; }

        [JsonPropertyName("wind_speed_10m")]
        public double WindSpeed { get; set; }

        [JsonPropertyName("wind_direction_10m")]
        public double WindDirection { get; set; }

        [JsonPropertyName("weather_code")]
        public int WeatherCode { get; set; }
    }

    public class DailyData
    {
        [JsonPropertyName("time")]
        public List<string> Time { get; set; } = new();

        [JsonPropertyName("weather_code")]
        public List<int> WeatherCode { get; set; } = new();

        [JsonPropertyName("temperature_2m_max")]
        public List<double> TempMax { get; set; } = new();

        [JsonPropertyName("temperature_2m_min")]
        public List<double> TempMin { get; set; } = new();

        [JsonPropertyName("precipitation_sum")]
        public List<double> PrecipitationSum { get; set; } = new();
    }

    public class DailyForecastResponse
    {
        [JsonPropertyName("daily")]
        public DailyData? Daily { get; set; }
    }

    public class DayForecastItem
    {
        public string Date { get; set; } = "";
        public string Description { get; set; } = "";
        public string TempMax { get; set; } = "";
        public string TempMin { get; set; } = "";
        public string Precipitation { get; set; } = "";
    }

    public class HourlyData
    {
        [JsonPropertyName("time")] public List<string> Time { get; set; } = new();
        [JsonPropertyName("temperature_2m")] public List<double> Temperature { get; set; } = new();
        [JsonPropertyName("apparent_temperature")] public List<double> FeelsLike { get; set; } = new();
        [JsonPropertyName("relative_humidity_2m")] public List<double> Humidity { get; set; } = new();
        [JsonPropertyName("precipitation")] public List<double> Precipitation { get; set; } = new();
        [JsonPropertyName("cloud_cover")] public List<double> CloudCover { get; set; } = new();
        [JsonPropertyName("pressure_msl")] public List<double> Pressure { get; set; } = new();
        [JsonPropertyName("wind_speed_10m")] public List<double> WindSpeed { get; set; } = new();
        [JsonPropertyName("wind_direction_10m")] public List<double> WindDirection { get; set; } = new();
        [JsonPropertyName("weather_code")] public List<int> WeatherCode { get; set; } = new();
    }

    public class HourlyForecastResponse
    {
        [JsonPropertyName("hourly")] public HourlyData? Hourly { get; set; }
    }

    public class HourForecastItem
    {
        public string Time { get; set; } = "";
        public string Description { get; set; } = "";
        public string Temperature { get; set; } = "";
        public string FeelsLike { get; set; } = "";
        public string Humidity { get; set; } = "";
        public string Wind { get; set; } = "";
        public string Pressure { get; set; } = "";
        public string Precipitation { get; set; } = "";
        public string CloudCover { get; set; } = "";
    }
}
