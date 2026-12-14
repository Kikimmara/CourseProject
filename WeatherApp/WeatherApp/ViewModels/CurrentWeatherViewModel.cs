using System;
using System.Collections.Generic;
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
    public class CurrentWeatherViewModel : INotifyPropertyChanged
    {
        private readonly WeatherService _weatherService;
        private readonly Action<string> _showForecast;

        private string _locationName = "";
        private string _statusText = "Enter a location name and click Search";
        private bool _isStatusVisible = true;
        private bool _isWeatherVisible;
        private bool _isBusy;

        private string _locationDisplay = "";
        private string _temperatureDisplay = "";
        private string _description = "";
        private string _feelsLikeDisplay = "";
        private string _humidityDisplay = "";
        private string _windSpeedDisplay = "";
        private string _windDirectionDisplay = "";
        private string _pressureDisplay = "";
        private string _precipitationDisplay = "";
        private string _cloudCoverDisplay = "";

        public CurrentWeatherViewModel(WeatherService service, Action<string> showForecast)
        {
            _weatherService = service;
            _showForecast = showForecast;

            SearchCommand = new AsyncRelayCommand(SearchAsync, () => !IsBusy);
            ShowForecastCommand = new RelayCommand(
                () => _showForecast(LocationName.Trim()),
                () => !string.IsNullOrWhiteSpace(LocationName));
        }

        public ICommand SearchCommand { get; }
        public ICommand ShowForecastCommand { get; }

        public string LocationName
        {
            get => _locationName;
            set => SetProperty(ref _locationName, value);
        }

        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public bool IsStatusVisible
        {
            get => _isStatusVisible;
            set => SetProperty(ref _isStatusVisible, value);
        }

        public bool IsWeatherVisible
        {
            get => _isWeatherVisible;
            set => SetProperty(ref _isWeatherVisible, value);
        }

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (SetProperty(ref _isBusy, value))
                    OnPropertyChanged(nameof(SearchButtonText));
            }
        }

        public string SearchButtonText => IsBusy ? "Loading..." : "Search";

        public string LocationDisplay
        {
            get => _locationDisplay;
            set => SetProperty(ref _locationDisplay, value);
        }

        public string TemperatureDisplay
        {
            get => _temperatureDisplay;
            set => SetProperty(ref _temperatureDisplay, value);
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public string FeelsLikeDisplay
        {
            get => _feelsLikeDisplay;
            set => SetProperty(ref _feelsLikeDisplay, value);
        }

        public string HumidityDisplay
        {
            get => _humidityDisplay;
            set => SetProperty(ref _humidityDisplay, value);
        }

        public string WindSpeedDisplay
        {
            get => _windSpeedDisplay;
            set => SetProperty(ref _windSpeedDisplay, value);
        }

        public string WindDirectionDisplay
        {
            get => _windDirectionDisplay;
            set => SetProperty(ref _windDirectionDisplay, value);
        }

        public string PressureDisplay
        {
            get => _pressureDisplay;
            set => SetProperty(ref _pressureDisplay, value);
        }

        public string PrecipitationDisplay
        {
            get => _precipitationDisplay;
            set => SetProperty(ref _precipitationDisplay, value);
        }

        public string CloudCoverDisplay
        {
            get => _cloudCoverDisplay;
            set => SetProperty(ref _cloudCoverDisplay, value);
        }

        private async Task SearchAsync()
        {
            if (string.IsNullOrWhiteSpace(LocationName))
                return;

            IsBusy = true;
            IsWeatherVisible = false;
            StatusText = "Fetching weather data...";
            IsStatusVisible = true;

            try
            {
                WeatherResponse weather =
                    await _weatherService.GetWeatherAsync(LocationName.Trim());

                UpdateWeather(weather);

                IsWeatherVisible = true;
                IsStatusVisible = false;
            }
            catch (Exception ex)
            {
                StatusText = $"Error: {ex.Message}";
                IsStatusVisible = true;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private readonly Action<string> _showPeriod;

        public CurrentWeatherViewModel(WeatherService service,
            Action<string> showForecast, Action<string> showPeriod)
        {
            _weatherService = service;
            _showForecast = showForecast;
            _showPeriod = showPeriod;

            SearchCommand = new AsyncRelayCommand(SearchAsync, () => !IsBusy);
            ShowForecastCommand = new RelayCommand(
                () => _showForecast(LocationName.Trim()),
                () => !string.IsNullOrWhiteSpace(LocationName));
            ShowPeriodCommand = new RelayCommand(
                () => _showPeriod(LocationName.Trim()),
                () => !string.IsNullOrWhiteSpace(LocationName));
        }

        public ICommand ShowPeriodCommand { get; }

        private void UpdateWeather(WeatherResponse weather)
        {
            LocationDisplay = $"{weather.CityName}, {weather.Country}";
            TemperatureDisplay = $"{Math.Round(weather.Temperature)}°C";
            Description = weather.Description;
            FeelsLikeDisplay = $"{Math.Round(weather.FeelsLike)}°C";
            HumidityDisplay = $"{weather.Humidity}%";
            WindSpeedDisplay = $"{weather.WindSpeed} m/s";
            WindDirectionDisplay =
                $"{WeatherService.GetWindDirection(weather.WindDirection)} " +
                $"({Math.Round(weather.WindDirection)}°)";
            PressureDisplay =
                $"{Math.Round(weather.Pressure)} hPa " +
                $"({Math.Round(weather.Pressure * 0.750062)} mmHg)";
            PrecipitationDisplay = $"{weather.Precipitation} mm";
            CloudCoverDisplay = $"{Math.Round(weather.CloudCover)}%";
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected bool SetProperty<T>(
            ref T field, T value, [CallerMemberName] string? name = null)
        {
            if (Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(name);
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
