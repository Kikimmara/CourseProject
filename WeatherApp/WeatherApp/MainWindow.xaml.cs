using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Globalization;

 
namespace WeatherApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly WeatherService _weatherService = new WeatherService();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ShowStatus(string message)
        {
            StatusText.Text = message;
            StatusText.Visibility = Visibility.Visible;
            WeatherPanel.Visibility = Visibility.Collapsed;
        }

        private static string ToTitleCase(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(input.ToLower());
        }

        private void DisplayWeather(WeatherResponse weather)
        {
            if (weather == null)
            {
                ShowStatus("No weather data available");
                return;
            }

            StatusText.Visibility = Visibility.Collapsed;
            WeatherPanel.Visibility = Visibility.Visible;

            LocationNameText.Text = $"{weather.CityName}, {weather.Country}";
            TemperatureText.Text = $"{Math.Round(weather.Temperature)}°C";
            DescriptionText.Text = weather.Description;
            FeelsLikeText.Text = $"{Math.Round(weather.FeelsLike)}°C";
            HumidityText.Text = $"{weather.Humidity}%";
            WindSpeedText.Text = $"{weather.WindSpeed} m/s";
            WindDirectionText.Text =$"{WeatherService.GetWindDirection(weather.WindDirection)} ({Math.Round(weather.WindDirection)}°)";
            PressureText.Text =$"{Math.Round(weather.Pressure)} hPa ({Math.Round(weather.Pressure * 0.750062)} mmHg)";
            PrecipitationText.Text = $"{weather.Precipitation} mm";
            CloudCoverText.Text = $"{Math.Round(weather.CloudCover)}%";
        }

        private async void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            string locationName = LocationTextBox.Text.Trim();

            if (string.IsNullOrEmpty(locationName))
                return;

            SearchButton.IsEnabled = false;
            SearchButton.Content = "Loading...";
            ShowStatus("Fetching weather data...");
            WeatherPanel.Visibility = Visibility.Collapsed;

            try
            {
                var weatherData = await _weatherService.GetWeatherAsync(locationName);
                DisplayWeather(weatherData);
            }
            catch (Exception ex)
            {
                ShowStatus($"Error: {ex.Message}");
            }
            finally
            {
                SearchButton.IsEnabled = true;
                SearchButton.Content = "Search";
            }
        }

        private void LocationTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) 
                SearchButton_Click(sender, e);
        }
    }
}