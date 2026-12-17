using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp.Models
{
    public class SearchHistory
    {
        public int Id { get; set; }
        public string Query { get; set; } = "";
        public int? SettlementId { get; set; }
        public Settlement? Settlement { get; set; }
        public int? WeatherRecordId { get; set; }
        public WeatherRecord? WeatherRecord { get; set; }
        public DateTime SearchedAt { get; set; }
    }
}
