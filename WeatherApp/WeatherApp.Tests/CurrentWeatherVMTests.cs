using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherApp.Models;
using WeatherApp.Services;
using WeatherApp.ViewModels;

namespace WeatherApp.Tests
{
    [TestClass]
    public class CurrentWeatherVMTests
    {
        private readonly Mock<IWeatherService> _weather;
        private readonly Mock<IHistoryService> _history;

        public CurrentWeatherVMTests()
        {
            _weather = new Mock<IWeatherService>();
            _history = new Mock<IHistoryService>();

            _history.SetupGet(h => h.Items)
                    .Returns(new ObservableCollection<HistoryItem>());
        }

        private CurrentWeatherViewModel CreateVm() =>
            new(_weather.Object, _history.Object, _ => { }, _ => { }, () => { });

        private static WeatherResponse Sample(string city = "London") => new()
        {
            CityName = city,
            Country = "GB",
            Temperature = 15.4,
            Description = "Cloudy"
        };

        private static async Task WaitUntilIdle(CurrentWeatherViewModel vm)
        {
            for (int i = 0; i < 100 && vm.IsBusy; i++)
                await Task.Delay(20);
        }

        [TestMethod]
        public async Task Search_Success_ShowsWeatherAndSavesHistory()
        {
            _weather.Setup(w => w.GetWeatherAsync("London")).ReturnsAsync(Sample());
            var vm = CreateVm();
            vm.LocationName = "  London ";

            vm.SearchCommand.Execute(null);
            await WaitUntilIdle(vm);

            Assert.IsTrue(vm.IsWeatherVisible);
            Assert.IsFalse(vm.IsStatusVisible);
            Assert.AreEqual("London, GB", vm.LocationDisplay);
            Assert.AreEqual("15°C", vm.TemperatureDisplay);
            StringAssert.StartsWith(vm.LastUpdated, "Updated:");
            _history.Verify(h => h.Add(It.Is<HistoryItem>(i =>
                i.Query == "London" && i.Location == "London, GB" && i.Weather != null)), Times.Once);
        }

        [TestMethod]
        public async Task Search_Error_ShowsMessageAndSkipsHistory()
        {
            _weather.Setup(w => w.GetWeatherAsync(It.IsAny<string>()))
                    .ThrowsAsync(new Exception("City not found"));
            var vm = CreateVm();
            vm.LocationName = "Nowhere";

            vm.SearchCommand.Execute(null);
            await WaitUntilIdle(vm);

            Assert.AreEqual("Error: City not found", vm.StatusText);
            Assert.IsTrue(vm.IsStatusVisible);
            Assert.IsFalse(vm.IsWeatherVisible);
            _history.Verify(h => h.Add(It.IsAny<HistoryItem>()), Times.Never);
        }

        [TestMethod]
        public void Search_EmptyName_DoesNotCallService()
        {
            var vm = CreateVm();
            vm.LocationName = "   ";

            vm.SearchCommand.Execute(null);

            _weather.Verify(w => w.GetWeatherAsync(It.IsAny<string>()), Times.Never);
        }

        [TestMethod]
        public async Task Search_SetsIsBusyWhileLoading()
        {
            var tcs = new TaskCompletionSource<WeatherResponse>();
            _weather.Setup(w => w.GetWeatherAsync(It.IsAny<string>())).Returns(tcs.Task);
            var vm = CreateVm();
            vm.LocationName = "London";

            vm.SearchCommand.Execute(null);

            Assert.IsTrue(vm.IsBusy);
            Assert.AreEqual("Loading...", vm.SearchButtonText);

            tcs.SetResult(Sample());
            await WaitUntilIdle(vm);

            Assert.IsFalse(vm.IsBusy);
            Assert.AreEqual("Search", vm.SearchButtonText);
        }

        [TestMethod]
        public void Refresh_BeforeAnySearch_CannotExecute()
        {
            var vm = CreateVm();
            Assert.IsFalse(vm.RefreshCommand.CanExecute(null));
        }

        [TestMethod]
        public async Task Refresh_ReloadsWithoutNewHistoryEntry()
        {
            _weather.Setup(w => w.GetWeatherAsync("London")).ReturnsAsync(Sample());
            var vm = CreateVm();
            vm.LocationName = "London";
            vm.SearchCommand.Execute(null);
            await WaitUntilIdle(vm);

            vm.RefreshCommand.Execute(null);
            await WaitUntilIdle(vm);

            _weather.Verify(w => w.GetWeatherAsync("London"), Times.Exactly(2));
            _history.Verify(h => h.Add(It.IsAny<HistoryItem>()), Times.Once);
            Assert.IsTrue(vm.IsWeatherVisible);
            StringAssert.StartsWith(vm.LastUpdated, "Updated:");
        }

        [TestMethod]
        public async Task Refresh_Failure_KeepsCardAndShowsError()
        {
            _weather.SetupSequence(w => w.GetWeatherAsync("London"))
                    .ReturnsAsync(Sample())
                    .ThrowsAsync(new Exception("offline"));
            var vm = CreateVm();
            vm.LocationName = "London";
            vm.SearchCommand.Execute(null);
            await WaitUntilIdle(vm);

            vm.RefreshCommand.Execute(null);
            await WaitUntilIdle(vm);

            Assert.IsTrue(vm.IsWeatherVisible);
            Assert.AreEqual("Update failed: offline", vm.LastUpdated);
        }

        [TestMethod]
        public void ShowSaved_DisplaysStoredWeatherWithoutNetwork()
        {
            var vm = CreateVm();
            var item = new HistoryItem
            {
                Query = "London",
                Location = "London, GB",
                SearchedAt = new DateTime(2026, 12, 17, 10, 0, 0),
                Weather = Sample()
            };

            vm.ShowSaved(item);

            Assert.AreEqual("London", vm.LocationName);
            Assert.AreEqual("London, GB", vm.LocationDisplay);
            StringAssert.StartsWith(vm.LastUpdated, "Saved:");
            Assert.IsTrue(vm.IsWeatherVisible);
            _weather.Verify(w => w.GetWeatherAsync(It.IsAny<string>()), Times.Never);
        }

        [TestMethod]
        public void ShowSaved_OldEntryWithoutQuery_UsesCityNameWithoutCountry()
        {
            var vm = CreateVm();
            var item = new HistoryItem { Query = "", Location = "London, GB", Weather = Sample() };

            vm.ShowSaved(item);

            Assert.AreEqual("London", vm.LocationName);
        }
    }
}
