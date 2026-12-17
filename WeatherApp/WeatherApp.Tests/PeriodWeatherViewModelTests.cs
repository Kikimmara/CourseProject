using Moq;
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
    public class PeriodWeatherViewModelTests
    {
        private readonly Mock<IWeatherService> _service = new();
        private readonly DateTime _start = new(2026, 12, 17, 8, 0, 0);
        private readonly DateTime _end = new(2026, 12, 17, 12, 0, 0);

        private static List<HourForecastItem> TwoHours() => new()
        {
            new HourForecastItem { Time = "17 Dec 08:00", Temperature = "10°C" },
            new HourForecastItem { Time = "17 Dec 09:00", Temperature = "11°C" }
        };

        [TestMethod]
        public async Task Constructor_LoadsHoursForGivenPeriod()
        {
            _service.Setup(s => s.GetHourlyForecastAsync("London", _start, _end))
                    .ReturnsAsync(("London", TwoHours()));

            var vm = new PeriodWeatherViewModel(_service.Object, "London", _start, _end, () => { });
            await TestHelpers.WaitUntil(() => !vm.IsStatusVisible);

            Assert.AreEqual(2, vm.Hours.Count);
            Assert.AreEqual("London: 17.12 08:00 – 12:00", vm.Title);
            _service.Verify(s => s.GetHourlyForecastAsync("London", _start, _end), Times.Once);
        }

        [TestMethod]
        public async Task Constructor_ServiceFails_ShowsError()
        {
            _service.Setup(s => s.GetHourlyForecastAsync(It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                    .ThrowsAsync(new Exception("no data"));

            var vm = new PeriodWeatherViewModel(_service.Object, "London", _start, _end, () => { });
            await TestHelpers.WaitUntil(() => vm.StatusText != "Loading...");

            Assert.AreEqual("Error: no data", vm.StatusText);
            Assert.IsTrue(vm.IsStatusVisible);
            Assert.AreEqual(0, vm.Hours.Count);
        }

        [TestMethod]
        public async Task Refresh_ReloadsWithoutDuplicatingItems()
        {
            int calls = 0;
            _service.Setup(s => s.GetHourlyForecastAsync("London", _start, _end))
                    .Callback(() => calls++)
                    .ReturnsAsync(("London", TwoHours()));
            var vm = new PeriodWeatherViewModel(_service.Object, "London", _start, _end, () => { });
            await TestHelpers.WaitUntil(() => !vm.IsStatusVisible);

            vm.RefreshCommand.Execute(null);
            await TestHelpers.WaitUntil(() => calls == 2 && !vm.IsStatusVisible);

            Assert.AreEqual(2, calls);
            Assert.AreEqual(2, vm.Hours.Count);
        }

        [TestMethod]
        public void BackCommand_InvokesCallback()
        {
            _service.Setup(s => s.GetHourlyForecastAsync("London", _start, _end))
                    .ReturnsAsync(("London", TwoHours()));
            bool called = false;
            var vm = new PeriodWeatherViewModel(_service.Object, "London", _start, _end, () => called = true);

            vm.BackCommand.Execute(null);

            Assert.IsTrue(called);
        }
    }
}
