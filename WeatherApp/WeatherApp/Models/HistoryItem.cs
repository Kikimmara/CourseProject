using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WeatherApp.Models
{
    public class HistoryItem
    {
        public DateTime SearchedAt { get; set; }
        public string Location { get; set; } = "";
        public string Temperature { get; set; } = "";
        public string Description { get; set; } = "";
        public string Query { get; set; } = "";
        public WeatherResponse? Weather { get; set; }

        [JsonIgnore]
        public string SearchedAtText => SearchedAt.ToString("dd.MM.yyyy HH:mm");
    }
}
