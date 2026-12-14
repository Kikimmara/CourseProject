using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WeatherApp.ViewModels
{
    public class PeriodSelectionViewModel : ViewModelBase
    {
        private readonly Action<DateTime, DateTime> _showWeather;
        private DateTime _selectedDate = DateTime.Today;
        private int _startHour = 8;
        private int _endHour = 20;
        private string _errorText = "";

        public PeriodSelectionViewModel(string location,
            Action<DateTime, DateTime> showWeather, Action goBack)
        {
            Location = location;
            _showWeather = showWeather;
            BackCommand = new RelayCommand(goBack);
            ShowWeatherCommand = new RelayCommand(Show);
        }

        public string Location { get; }
        public List<int> Hours { get; } = Enumerable.Range(0, 24).ToList();
        public DateTime MinDate => DateTime.Today;
        public DateTime MaxDate => DateTime.Today.AddDays(6);

        public ICommand BackCommand { get; }
        public ICommand ShowWeatherCommand { get; }

        public DateTime SelectedDate { get => _selectedDate; set => SetProperty(ref _selectedDate, value); }
        public int StartHour { get => _startHour; set => SetProperty(ref _startHour, value); }
        public int EndHour { get => _endHour; set => SetProperty(ref _endHour, value); }
        public string ErrorText { get => _errorText; set => SetProperty(ref _errorText, value); }

        private void Show()
        {
            if (StartHour > EndHour)
            {
                ErrorText = "Start hour must not be later than end hour.";
                return;
            }
            ErrorText = "";
            var date = SelectedDate.Date;
            _showWeather(date.AddHours(StartHour), date.AddHours(EndHour));
        }
    }
}
