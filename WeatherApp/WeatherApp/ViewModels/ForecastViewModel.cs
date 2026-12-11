using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WeatherApp.Models;
using WeatherApp.Services;

namespace WeatherApp.ViewModels
{
    public class ForecastViewModel : INotifyPropertyChanged
    {
        private readonly WeatherService _service;
        private readonly string _location;

        private string _title = "";
        private string _statusText = "Loading...";
        private bool _isStatusVisible = true;

        public ForecastViewModel(WeatherService service, string location, Action goBack)
        {
            _service = service;
            _location = location;
            BackCommand = new RelayCommand(goBack);
            _ = LoadAsync();
        }

        public ObservableCollection<DayForecastItem> Days { get; } = new();
        public ICommand BackCommand { get; }

        public string Title { get => _title; set => SetProperty(ref _title, value); }
        public string StatusText { get => _statusText; set => SetProperty(ref _statusText, value); }
        public bool IsStatusVisible { get => _isStatusVisible; set => SetProperty(ref _isStatusVisible, value); }

        private async Task LoadAsync()
        {
            try
            {
                var (city, items) = await _service.GetDailyForecastAsync(_location, 7);
                Title = $"7-day forecast: {city}";
                Days.Clear();
                foreach (var item in items) Days.Add(item);
                IsStatusVisible = false;
            }
            catch (Exception ex)
            {
                StatusText = $"Error: {ex.Message}";
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? name = null)
        {
            if (Equals(field, value)) return false;
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            return true;
        }
    }
}
