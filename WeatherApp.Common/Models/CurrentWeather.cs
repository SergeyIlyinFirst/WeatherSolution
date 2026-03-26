using Newtonsoft.Json;

namespace WeatherApp.Common.Models
{
    public class CurrentWeather
    {
        [JsonProperty("temp_c")]
        public double TempC { get; set; }
        
        [JsonProperty("feelslike_c")]
        public double FeelslikeC { get; set; }
        
        [JsonProperty("condition")]
        public Condition Condition { get; set; }
        
        [JsonProperty("wind_kph")]
        public double WindKph { get; set; }
        
        [JsonProperty("humidity")]
        public int Humidity { get; set; }
    }
}