using System;
using Newtonsoft.Json;

namespace WeatherApp.Common.Models
{
    public class Hour
    {
        [JsonProperty("time")]
        public DateTime Time { get; set; }
        
        [JsonProperty("temp_c")]
        public double TempC { get; set; }
        
        [JsonProperty("condition")]
        public Condition Condition { get; set; }
    }
}