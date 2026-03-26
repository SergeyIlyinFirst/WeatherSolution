using Newtonsoft.Json;

namespace WeatherApp.Common.Models
{
    public class Day
    {
        [JsonProperty("maxtemp_c")]
        public double MaxtempC { get; set; }
        
        [JsonProperty("mintemp_c")]
        public double MintempC { get; set; }
        
        [JsonProperty("condition")]
        public Condition Condition { get; set; }
    }
}