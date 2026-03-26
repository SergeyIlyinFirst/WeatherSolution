using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace WeatherApp.Common.Models
{
    public class ForecastDay
    {
        [JsonProperty("date")]
        public DateTime Date { get; set; }
        
        [JsonProperty("day")]
        public Day Day { get; set; }
        
        [JsonProperty("hour")]
        public List<Hour> Hour { get; set; }
    }
}