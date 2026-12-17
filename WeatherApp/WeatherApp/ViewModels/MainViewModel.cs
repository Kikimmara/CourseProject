using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WeatherApp.Services;
using WeatherApp.Models;

namespace WeatherApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly WeatherService _service = new();
        private readonly WeatherRepository _repository;
        private readonly CurrentWeatherViewModel _currentVm;
        private PeriodSelectionViewModel? _periodVm;
        private object _currentViewModel;
        private readonly HistoryService _history = new();

        public MainViewModel(WeatherRepository repository)
        {
            _currentVm = new CurrentWeatherViewModel(_service, _history, ShowForecast, ShowPeriodSelection, ShowHistory);
            _currentViewModel = _currentVm;
            _repository = repository;

        }

        public object CurrentViewModel
        {
            get => _currentViewModel;
            set
            {
                if (_currentViewModel == value) return;
                _currentViewModel = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentViewModel)));
            }
        }

        private void ShowHistory() => CurrentViewModel = new HistoryViewModel(_history, ShowCurrent, ShowHistoryItem);

        private void ShowHistoryItem(HistoryItem item)
        {
            _currentVm.ShowSaved(item);
            CurrentViewModel = _currentVm;
        }

        private void ShowForecast(string location) => CurrentViewModel = new ForecastViewModel(_service, location, ShowCurrent);

        private void ShowPeriodSelection(string location)
        {
            _periodVm = new PeriodSelectionViewModel(location,
                (start, end) => ShowPeriodWeather(location, start, end), ShowCurrent);
            CurrentViewModel = _periodVm;
        }

        private void ShowPeriodWeather(string location, DateTime start, DateTime end) =>
            CurrentViewModel = new PeriodWeatherViewModel(_service, location, start, end,
                () => CurrentViewModel = _periodVm!);

        private void ShowCurrent() => CurrentViewModel = _currentVm;

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
