using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp.Models
{
    public class WeatherRecord
    {
        public int Id { get; set; }
        public int SettlementId { get; set; }
        public Settlement? Settlement { get; set; }

        public double Temperature { get; set; }
        public double FeelsLike { get; set; }
        public int Humidity { get; set; }
        public double WindSpeed { get; set; }
        public double WindDirection { get; set; }
        public double Pressure { get; set; }
        public double Precipitation { get; set; }
        public double CloudCover { get; set; }
        public string Description { get; set; } = "";
        public DateTime RecordedAt { get; set; }
    }
}
