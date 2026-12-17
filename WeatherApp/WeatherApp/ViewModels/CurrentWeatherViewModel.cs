using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WeatherApp.Models;
using WeatherApp.Services;

namespace WeatherApp.ViewModels
{
    public class CurrentWeatherViewModel : ViewModelBase
    {
        private readonly IWeatherService _weatherService;
        private readonly Action<string> _showForecast;
        private readonly Action<string> _showPeriod;
        private readonly IHistoryService _history;
        private readonly Action _showHistory;

        private string _lastLocation = "";
        private string _lastUpdated = "";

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

        public ICommand ShowHistoryCommand { get; }
        public ICommand ShowPeriodCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand ShowForecastCommand { get; }
        public ICommand RefreshCommand { get; }

        public CurrentWeatherViewModel(IWeatherService service, IHistoryService history, Action<string> showForecast, Action<string> showPeriod, Action showHistory)
        {
            _weatherService = service;
            _history = history;
            _showForecast = showForecast;
            _showPeriod = showPeriod;
            _showHistory = showHistory;

            SearchCommand = new AsyncRelayCommand(SearchAsync, () => !IsBusy);
            ShowForecastCommand = new RelayCommand(
                () => _showForecast(LocationName.Trim()),
                () => !string.IsNullOrWhiteSpace(LocationName));
            ShowPeriodCommand = new RelayCommand(
                () => _showPeriod(LocationName.Trim()),
                () => !string.IsNullOrWhiteSpace(LocationName));

            RefreshCommand = new AsyncRelayCommand(
                () => LoadWeatherAsync(_lastLocation, true),
                () => !IsBusy && !string.IsNullOrEmpty(_lastLocation));

            ShowHistoryCommand = new RelayCommand(_showHistory);

            _history.Items.CollectionChanged += (_, _) => OnPropertyChanged(nameof(RecentLocations));
        }

        public string LastUpdated
        {
            get => _lastUpdated;
            set => SetProperty(ref _lastUpdated, value);
        }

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

            await LoadWeatherAsync(LocationName.Trim());
        }

        private async Task LoadWeatherAsync(string location, bool isRefresh = false)
        {
            IsBusy = true;

            if (isRefresh)
            {
                LastUpdated = "Updating...";
            }
            else
            {
                IsWeatherVisible = false;
                StatusText = "Fetching weather data...";
                IsStatusVisible = true;
            }

            try
            {
                WeatherResponse weather = await _weatherService.GetWeatherAsync(location);

                UpdateWeather(weather);
                _lastLocation = location;
                LastUpdated = $"Updated: {DateTime.Now:HH:mm:ss}";

                if (!isRefresh)
                {
                    _history.Add(new HistoryItem
                    {
                        SearchedAt = DateTime.Now,
                        Query = location,
                        Location = $"{weather.CityName}, {weather.Country}",
                        Temperature = TemperatureDisplay,
                        Description = weather.Description,
                        Weather = weather
                    });
                }

                IsWeatherVisible = true;
                IsStatusVisible = false;
            }
            catch (Exception ex)
            {
                if (isRefresh)
                {
                    LastUpdated = $"Update failed: {ex.Message}";
                }
                else
                {
                    StatusText = $"Error: {ex.Message}";
                    IsStatusVisible = true;
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        public IEnumerable<string> RecentLocations =>
            _history.Items
                .Select(i => string.IsNullOrEmpty(i.Query) ? i.Location : i.Query)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(10);

        public void ShowSaved(HistoryItem item)
        {
            string query = !string.IsNullOrEmpty(item.Query)
                ? item.Query
                : item.Weather?.CityName ?? item.Location.Split(',')[0].Trim();

            LocationName = query;

            if (item.Weather == null)
            {
                SearchCommand.Execute(null);
                return;
            }

            UpdateWeather(item.Weather);
            _lastLocation = query;
            LastUpdated = $"Saved: {item.SearchedAtText}";
            IsWeatherVisible = true;
            IsStatusVisible = false;
        }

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
    }
}
