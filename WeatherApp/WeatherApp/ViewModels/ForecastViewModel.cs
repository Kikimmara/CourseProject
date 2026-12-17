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
    public class ForecastViewModel : ViewModelBase
    {
        private readonly IWeatherService _service;
        private readonly string _location;
        private bool _isLoading;

        private string _title = "";
        private string _statusText = "Loading...";
        private bool _isStatusVisible = true;

        public ForecastViewModel(IWeatherService service, string location, Action goBack)
        {
            _service = service;
            _location = location;
            BackCommand = new RelayCommand(goBack);
            RefreshCommand = new RelayCommand(() => _ = LoadAsync(), () => !_isLoading);
            _ = LoadAsync();
        }

        public ObservableCollection<DayForecastItem> Days { get; } = new();
        public ICommand BackCommand { get; }
        public ICommand RefreshCommand { get; }

        public string Title { get => _title; set => SetProperty(ref _title, value); }
        public string StatusText { get => _statusText; set => SetProperty(ref _statusText, value); }
        public bool IsStatusVisible { get => _isStatusVisible; set => SetProperty(ref _isStatusVisible, value); }

        private async Task LoadAsync()
        {
            _isLoading = true;
            StatusText = "Loading...";
            IsStatusVisible = true;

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
            finally
            {
                _isLoading = false;
            }
        }
    }
}
