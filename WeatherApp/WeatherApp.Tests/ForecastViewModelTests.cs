using Moq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherApp.Models;
using WeatherApp.Services;
using WeatherApp.ViewModels;

namespace WeatherApp.Tests
{
    [TestClass]
    public class ForecastViewModelTests
    {
        private readonly Mock<IWeatherService> _service = new();

        private static List<DayForecastItem> TwoDays() => new()
        {
            new DayForecastItem { Date = "Thu, 17 Dec", Description = "Overcast" },
            new DayForecastItem { Date = "Fri, 18 Dec", Description = "Slight rain" }
        };

        [TestMethod]
        public async Task Constructor_LoadsForecast()
        {
            _service.Setup(s => s.GetDailyForecastAsync("London", 7))
                    .ReturnsAsync(("London", TwoDays()));

            var vm = new ForecastViewModel(_service.Object, "London", () => { });
            await TestHelpers.WaitUntil(() => !vm.IsStatusVisible);

            Assert.AreEqual("7-day forecast: London", vm.Title);
            Assert.AreEqual(2, vm.Days.Count);
            Assert.IsFalse(vm.IsStatusVisible);
        }

        [TestMethod]
        public async Task Constructor_ServiceFails_ShowsError()
        {
            _service.Setup(s => s.GetDailyForecastAsync("London", 7))
                    .ThrowsAsync(new Exception("boom"));

            var vm = new ForecastViewModel(_service.Object, "London", () => { });
            await TestHelpers.WaitUntil(() => vm.StatusText != "Loading...");

            Assert.AreEqual("Error: boom", vm.StatusText);
            Assert.IsTrue(vm.IsStatusVisible);
            Assert.AreEqual(0, vm.Days.Count);
        }

        [TestMethod]
        public async Task Refresh_ReloadsWithoutDuplicatingItems()
        {
            int calls = 0;
            _service.Setup(s => s.GetDailyForecastAsync("London", 7))
                    .Callback(() => calls++)
                    .ReturnsAsync(("London", TwoDays()));
            var vm = new ForecastViewModel(_service.Object, "London", () => { });
            await TestHelpers.WaitUntil(() => !vm.IsStatusVisible);

            vm.RefreshCommand.Execute(null);
            await TestHelpers.WaitUntil(() => calls == 2 && !vm.IsStatusVisible);

            Assert.AreEqual(2, calls);
            Assert.AreEqual(2, vm.Days.Count);
        }

        [TestMethod]
        public async Task Refresh_AfterError_Recovers()
        {
            _service.SetupSequence(s => s.GetDailyForecastAsync("London", 7))
                    .ThrowsAsync(new Exception("offline"))
                    .ReturnsAsync(("London", TwoDays()));
            var vm = new ForecastViewModel(_service.Object, "London", () => { });
            await TestHelpers.WaitUntil(() => vm.StatusText == "Error: offline");

            vm.RefreshCommand.Execute(null);
            await TestHelpers.WaitUntil(() => !vm.IsStatusVisible);

            Assert.AreEqual(2, vm.Days.Count);
        }

        [TestMethod]
        public void BackCommand_InvokesCallback()
        {
            _service.Setup(s => s.GetDailyForecastAsync("London", 7))
                    .ReturnsAsync(("London", TwoDays()));
            bool called = false;
            var vm = new ForecastViewModel(_service.Object, "London", () => called = true);

            vm.BackCommand.Execute(null);

            Assert.IsTrue(called);
        }
    }
}
