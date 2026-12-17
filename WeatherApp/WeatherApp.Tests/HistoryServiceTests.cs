using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WeatherApp.Models;
using WeatherApp.Services;
using System.IO;

namespace WeatherApp.Tests
{
    [TestClass]
    public class HistoryServiceTests
    {
        private readonly string _dir =
            Path.Combine(Path.GetTempPath(), "WeatherAppTests_" + Guid.NewGuid());
        private string FilePath => Path.Combine(_dir, "history.json");

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        private static HistoryItem Item(string name) =>
            new() { Location = name, Query = name, SearchedAt = DateTime.Now };

        [TestMethod]
        public void Add_PutsNewestFirst()
        {
            var service = new HistoryService(FilePath);
            service.Add(Item("Paris"));
            service.Add(Item("Tokyo"));

            Assert.AreEqual("Tokyo", service.Items[0].Location);
            Assert.AreEqual("Paris", service.Items[1].Location);
        }

        [TestMethod]
        public void Add_MoreThanLimit_KeepsOnlyMax()
        {
            var service = new HistoryService(FilePath);
            for (int i = 0; i < HistoryService.MaxItems + 5; i++)
                service.Add(Item("City" + i));

            Assert.AreEqual(HistoryService.MaxItems, service.Items.Count);
            Assert.AreEqual("City" + (HistoryService.MaxItems + 4), service.Items[0].Location);
        }

        [TestMethod]
        public void Clear_RemovesAllItems()
        {
            var service = new HistoryService(FilePath);
            service.Add(Item("Paris"));
            service.Clear();

            Assert.AreEqual(0, service.Items.Count);
        }

        [TestMethod]
        public void NewInstance_LoadsSavedItems()
        {
            new HistoryService(FilePath).Add(Item("Berlin"));

            var second = new HistoryService(FilePath);

            Assert.AreEqual(1, second.Items.Count);
            Assert.AreEqual("Berlin", second.Items[0].Location);
        }

        [TestMethod]
        public void CorruptedFile_DoesNotThrow()
        {
            Directory.CreateDirectory(_dir);
            File.WriteAllText(FilePath, "{ not json");

            var service = new HistoryService(FilePath);

            Assert.AreEqual(0, service.Items.Count);
        }
    }
}
