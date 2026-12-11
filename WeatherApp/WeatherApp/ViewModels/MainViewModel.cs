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
        private readonly CurrentWeatherViewModel _currentVm;
        private object _currentViewModel;

        public MainViewModel()
        {
            _currentVm = new CurrentWeatherViewModel(_service, ShowForecast);
            _currentViewModel = _currentVm;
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

        private void ShowForecast(string location) =>
            CurrentViewModel = new ForecastViewModel(_service, location, ShowCurrent);

        private void ShowCurrent() => CurrentViewModel = _currentVm; // тот же экземпляр, город сохранится

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
