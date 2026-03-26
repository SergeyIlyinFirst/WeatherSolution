using Newtonsoft.Json;

namespace WeatherApp.Common.Models
{
    public class Location
    {
        [JsonProperty("name")]
        public string Name { get; set; }
        
        [JsonProperty("country")]
        public string Country { get; set; }
        
        [JsonProperty("localtime")]
        public string Localtime { get; set; }
    }
}