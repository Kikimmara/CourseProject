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
    public class HistoryViewModel : ViewModelBase
    {
        private readonly HistoryService _history;

        public HistoryViewModel(HistoryService history, Action goBack)
        {
            _history = history;
            BackCommand = new RelayCommand(goBack);
            ClearCommand = new RelayCommand(_history.Clear, () => Items.Count > 0);

            Items.CollectionChanged += (_, _) => OnPropertyChanged(nameof(IsEmpty));
        }

        public ObservableCollection<HistoryItem> Items => _history.Items;
        public bool IsEmpty => Items.Count == 0;

        public ICommand BackCommand { get; }
        public ICommand ClearCommand { get; }
    }
}
