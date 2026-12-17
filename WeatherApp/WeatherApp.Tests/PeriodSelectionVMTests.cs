using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherApp.ViewModels;

namespace WeatherApp.Tests
{
    [TestClass]
    public class PeriodSelectionVMTests
    {
        private static PeriodSelectionViewModel Create(
            Action<DateTime, DateTime>? show = null, Action? back = null) =>
            new("London", show ?? ((_, _) => { }), back ?? (() => { }));

        [TestMethod]
        public void Defaults_AreTodayFrom8To20()
        {
            var vm = Create();

            Assert.AreEqual("London", vm.Location);
            Assert.AreEqual(DateTime.Today, vm.SelectedDate);
            Assert.AreEqual(8, vm.StartHour);
            Assert.AreEqual(20, vm.EndHour);
            Assert.AreEqual(24, vm.Hours.Count);
            Assert.AreEqual(0, vm.Hours.First());
            Assert.AreEqual(23, vm.Hours.Last());
        }

        [TestMethod]
        public void DateRange_IsTodayPlusSixDays()
        {
            var vm = Create();

            Assert.AreEqual(DateTime.Today, vm.MinDate);
            Assert.AreEqual(DateTime.Today.AddDays(6), vm.MaxDate);
        }

        [TestMethod]
        public void Show_ValidPeriod_PassesStartAndEnd()
        {
            DateTime? start = null, end = null;
            var vm = Create((s, e) => { start = s; end = e; });
            vm.SelectedDate = new DateTime(2026, 12, 18, 15, 30, 0);
            vm.StartHour = 9;
            vm.EndHour = 17;

            vm.ShowWeatherCommand.Execute(null);

            Assert.AreEqual(new DateTime(2026, 12, 18, 9, 0, 0), start);
            Assert.AreEqual(new DateTime(2026, 12, 18, 17, 0, 0), end);
            Assert.AreEqual("", vm.ErrorText);
        }

        [TestMethod]
        public void Show_StartLaterThanEnd_SetsErrorAndDoesNotNavigate()
        {
            bool called = false;
            var vm = Create((_, _) => called = true);
            vm.StartHour = 18;
            vm.EndHour = 10;

            vm.ShowWeatherCommand.Execute(null);

            Assert.IsFalse(called);
            Assert.AreEqual("Start hour must not be later than end hour.", vm.ErrorText);
        }

        [TestMethod]
        public void Show_SameStartAndEnd_IsAllowed()
        {
            bool called = false;
            var vm = Create((_, _) => called = true);
            vm.StartHour = 12;
            vm.EndHour = 12;

            vm.ShowWeatherCommand.Execute(null);

            Assert.IsTrue(called);
        }

        [TestMethod]
        public void Show_AfterError_ClearsErrorText()
        {
            var vm = Create();
            vm.StartHour = 18;
            vm.EndHour = 10;
            vm.ShowWeatherCommand.Execute(null);

            vm.StartHour = 8;
            vm.ShowWeatherCommand.Execute(null);

            Assert.AreEqual("", vm.ErrorText);
        }

        [TestMethod]
        public void BackCommand_InvokesCallback()
        {
            bool called = false;
            var vm = Create(back: () => called = true);

            vm.BackCommand.Execute(null);

            Assert.IsTrue(called);
        }
    }
}
