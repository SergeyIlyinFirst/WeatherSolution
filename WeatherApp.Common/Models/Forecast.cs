using System.Collections.Generic;
using Newtonsoft.Json;

namespace WeatherApp.Common.Models
{
    public class Forecast
    {
        [JsonProperty("forecastday")]
        public List<ForecastDay> ForecastDay { get; set; }
    }
}