using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp.Models
{
    public class Settlement
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Country { get; set; } = "";
        public string? CountryCode { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public List<WeatherRecord> WeatherRecords { get; set; } = new();
        public List<SearchHistory> Searches { get; set; } = new();
    }
}
