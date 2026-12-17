using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using WeatherApp.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace WeatherApp.Tests
{
    [TestClass]
    public class WeatherServiceTests
    {
        private const string GeoJson = """
            {"results":[{"name":"London","latitude":51.5,"longitude":-0.12,"country_code":"GB"}]}
            """;

        private const string CurrentJson = """
            {"current":{"temperature_2m":15.4,"relative_humidity_2m":80,"apparent_temperature":14.2,
            "precipitation":0,"weather_code":3,"cloud_cover":90,"pressure_msl":1012.4,
            "wind_speed_10m":4,"wind_direction_10m":270}}
            """;

        private const string DailyJson = """
            {"daily":{"time":["2026-12-17","2026-12-18"],"weather_code":[3,61],
            "temperature_2m_max":[7.4,5],"temperature_2m_min":[2.6,1],"precipitation_sum":[0,2]}}
            """;

        private const string HourlyJson = """
            {"hourly":{"time":["2026-12-17T08:00","2026-12-17T09:00"],
            "temperature_2m":[10.2,11],"apparent_temperature":[9,10],"relative_humidity_2m":[80,75],
            "precipitation":[0,0],"cloud_cover":[50,60],"pressure_msl":[1012.4,1013],
            "wind_speed_10m":[4,5],"wind_direction_10m":[0,90],"weather_code":[1,2]}}
            """;

        private static (WeatherService service, FakeHttpMessageHandler handler) Create(
            string forecastJson, string geoJson = GeoJson)
        {
            var handler = new FakeHttpMessageHandler(request =>
                request.RequestUri!.Host.StartsWith("geocoding")
                    ? FakeHttpMessageHandler.Json(geoJson)
                    : FakeHttpMessageHandler.Json(forecastJson));
            return (new WeatherService(new HttpClient(handler)), handler);
        }

        [TestMethod]
        [DataRow(0.0, "N")]
        [DataRow(45.0, "NE")]
        [DataRow(90.0, "E")]
        [DataRow(180.0, "S")]
        [DataRow(270.0, "W")]
        [DataRow(315.0, "NW")]
        [DataRow(350.0, "N")]
        [DataRow(360.0, "N")]
        public void GetWindDirection_ReturnsCompassPoint(double degrees, string expected) =>
            Assert.AreEqual(expected, WeatherService.GetWindDirection(degrees));

        [TestMethod]
        [DataRow(0, "Clear sky")]
        [DataRow(3, "Overcast")]
        [DataRow(61, "Slight rain")]
        [DataRow(95, "Thunderstorm")]
        [DataRow(1234, "Unknown")]
        public void GetWeatherDescription_MapsCodes(int code, string expected) =>
            Assert.AreEqual(expected, WeatherService.GetWeatherDescription(code));

        [TestMethod]
        public async Task GetWeatherAsync_ParsesCurrentWeather()
        {
            var (service, handler) = Create(CurrentJson);

            var weather = await service.GetWeatherAsync("London");

            Assert.AreEqual("London", weather.CityName);
            Assert.AreEqual("GB", weather.Country);
            Assert.AreEqual(15.4, weather.Temperature);
            Assert.AreEqual(80, weather.Humidity);
            Assert.AreEqual(270, weather.WindDirection);
            Assert.AreEqual("Overcast", weather.Description);
            Assert.AreEqual(2, handler.Requests.Count);
            StringAssert.Contains(handler.Requests[0], "name=London");
            StringAssert.Contains(handler.Requests[1], "latitude=51.5");
            StringAssert.Contains(handler.Requests[1], "longitude=-0.12");
        }

        [TestMethod]
        public async Task GetWeatherAsync_LocationNotFound_Throws()
        {
            var (service, _) = Create(CurrentJson, geoJson: """{"generationtime_ms":0.5}""");

            var ex = await Assert.ThrowsExceptionAsync<Exception>(() => service.GetWeatherAsync("Nowhere"));

            StringAssert.Contains(ex.Message, "Location not found.");
            StringAssert.StartsWith(ex.Message, "Error fetching weather data");
        }

        [TestMethod]
        public async Task GetWeatherAsync_NoCurrentBlock_Throws()
        {
            var (service, _) = Create("{}");

            var ex = await Assert.ThrowsExceptionAsync<Exception>(() => service.GetWeatherAsync("Nowhere"));
            StringAssert.Contains(ex.Message, "No current weather data.");
        }

        [TestMethod]
        public async Task GetWeatherAsync_ServerError_Throws()
        {
            var handler = new FakeHttpMessageHandler(request =>
                request.RequestUri!.Host.StartsWith("geocoding")
                    ? FakeHttpMessageHandler.Json(GeoJson)
                    : new HttpResponseMessage(HttpStatusCode.InternalServerError));
            var service = new WeatherService(new HttpClient(handler));

            var ex = await Assert.ThrowsExceptionAsync<Exception>(() => service.GetWeatherAsync("Nowhere"));

            StringAssert.StartsWith(ex.Message, "Error fetching weather data");
        }

        [TestMethod]
        public async Task GetDailyForecastAsync_ParsesDays()
        {
            var (service, handler) = Create(DailyJson);

            var (city, days) = await service.GetDailyForecastAsync("London", 2);

            Assert.AreEqual("London", city);
            Assert.AreEqual(2, days.Count);
            Assert.AreEqual("Thu, 17 Dec", days[0].Date);
            Assert.AreEqual("Overcast", days[0].Description);
            Assert.AreEqual("7°", days[0].TempMax);
            Assert.AreEqual("3°", days[0].TempMin);
            Assert.AreEqual("0 mm", days[0].Precipitation);
            Assert.AreEqual("Slight rain", days[1].Description);
            StringAssert.Contains(handler.Requests[1], "forecast_days=2");
        }

        [TestMethod]
        public async Task GetDailyForecastAsync_NoDailyBlock_Throws()
        {
            var (service, _) = Create("{}");

            var ex = await Assert.ThrowsExceptionAsync<Exception>(() => service.GetDailyForecastAsync("Nowhere"));

            Assert.AreEqual("No daily data.", ex.Message);
        }

        [TestMethod]
        public async Task GetHourlyForecastAsync_ParsesHoursAndSendsRange()
        {
            var (service, handler) = Create(HourlyJson);
            var start = new DateTime(2026, 12, 17, 8, 0, 0);
            var end = new DateTime(2026, 12, 17, 9, 0, 0);

            var (city, hours) = await service.GetHourlyForecastAsync("London", start, end);

            Assert.AreEqual("London", city);
            Assert.AreEqual(2, hours.Count);
            Assert.AreEqual("17 Dec 08:00", hours[0].Time);
            Assert.AreEqual("Mainly clear", hours[0].Description);
            Assert.AreEqual("10°C", hours[0].Temperature);
            Assert.AreEqual("80%", hours[0].Humidity);
            Assert.AreEqual("4 m/s N", hours[0].Wind);
            Assert.AreEqual("1012 hPa", hours[0].Pressure);
            Assert.AreEqual("0 mm", hours[0].Precipitation);
            Assert.AreEqual("5 m/s E", hours[1].Wind);
            StringAssert.Contains(handler.Requests[1], "start_hour=2026-12-17T08:00");
            StringAssert.Contains(handler.Requests[1], "end_hour=2026-12-17T09:00");
        }

        [TestMethod]
        public async Task GetHourlyForecastAsync_NoHourlyBlock_Throws()
        {
            var (service, _) = Create("{}");

            var ex = await Assert.ThrowsExceptionAsync<Exception>(() =>
                service.GetHourlyForecastAsync("London", DateTime.Today, DateTime.Today.AddHours(1)));

            Assert.AreEqual("No hourly data.", ex.Message);
        }
    }
}
