using Newtonsoft.Json;

namespace WeatherApp.Common.Models
{
    public class WeatherResponse
    {
        [JsonProperty("location")]
        public Location Location { get; set; }
        
        [JsonProperty("current")]
        public CurrentWeather Current { get; set; }
        
        [JsonProperty("forecast")]
        public Forecast Forecast { get; set; }
    }
}