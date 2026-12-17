using System.Configuration;
using System.Data;
using System.Windows;
using WeatherApp.Data;
using WeatherApp.Services;
using WeatherApp.ViewModels;

namespace WeatherApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private WeatherDbContext? _db;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            _db = new WeatherDbContext();
            var repository = new WeatherRepository(_db);
            var mainViewModel = new MainViewModel(repository);

            var mainWindow = new MainWindow
            {
                DataContext = mainViewModel
            };
            mainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _db?.Dispose();
            base.OnExit(e);
        }
    }

}
