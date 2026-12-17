using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WeatherApp.Models;

namespace WeatherApp.Services
{
    public class HistoryService : IHistoryService
    {
        public const int MaxItems = 50;

        private readonly string _path;

        public ObservableCollection<HistoryItem> Items { get; } = new();

        public HistoryService()
            : this(Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "WeatherApp", "history.json"))
        {
        }

        public HistoryService(string path)
        {
            _path = path;
            Load();
        }

        public void Add(HistoryItem item)
        {
            Items.Insert(0, item);
            while (Items.Count > MaxItems)
                Items.RemoveAt(Items.Count - 1);
            Save();
        }

        public void Clear()
        {
            Items.Clear();
            Save();
        }

        private void Load()
        {
            try
            {
                if (!File.Exists(_path)) return;
                var list = JsonSerializer.Deserialize<List<HistoryItem>>(File.ReadAllText(_path));
                if (list == null) return;
                foreach (var item in list) Items.Add(item);
            }
            catch
            {
                // повреждённый файл истории не должен мешать запуску
            }
        }

        private void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
                File.WriteAllText(_path, JsonSerializer.Serialize(Items));
            }
            catch
            {
                // ошибка записи не должна ломать приложение
            }
        }
    }
}
