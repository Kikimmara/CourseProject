using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WeatherApp.Models;
using WeatherApp.Services;

namespace WeatherApp.ViewModels
{
    public class PeriodWeatherViewModel : ViewModelBase
    {
        private readonly WeatherService _service;
        private readonly string _location;
        private readonly DateTime _start, _end;

        private string _title = "";
        private string _statusText = "Loading...";
        private bool _isStatusVisible = true;

        public PeriodWeatherViewModel(WeatherService service, string location, DateTime start, DateTime end, Action goBack)
        {
            _service = service;
            _location = location;
            _start = start;
            _end = end;
            BackCommand = new RelayCommand(goBack);
            _ = LoadAsync();
        }

        public ObservableCollection<HourForecastItem> Hours { get; } = new();
        public ICommand BackCommand { get; }

        public string Title { get => _title; set => SetProperty(ref _title, value); }
        public string StatusText { get => _statusText; set => SetProperty(ref _statusText, value); }
        public bool IsStatusVisible { get => _isStatusVisible; set => SetProperty(ref _isStatusVisible, value); }

        private async Task LoadAsync()
        {
            try
            {
                var (city, items) = await _service.GetHourlyForecastAsync(_location, _start, _end);
                Title = $"{city}: {_start:dd.MM HH:mm} – {_end:HH:mm}";
                foreach (var item in items) Hours.Add(item);
                IsStatusVisible = false;
            }
            catch (Exception ex)
            {
                StatusText = $"Error: {ex.Message}";
            }
        }
    }
}
