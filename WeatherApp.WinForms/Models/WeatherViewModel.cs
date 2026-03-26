using System;
using System.Collections.Generic;

namespace WeatherApp.WinForms.Models.ViewModels
{
    public class WeatherViewModel
    {
        public string LocationDisplay { get; set; }
        public string TemperatureDisplay { get; set; }
        public string FeelsLikeDisplay { get; set; }
        public string ConditionText { get; set; }
        public string ConditionIconUrl { get; set; }
        public string WindDisplay { get; set; }
        public string HumidityDisplay { get; set; }
        public List<HourlyViewModel> HourlyForecast { get; set; }
        public List<DailyViewModel> DailyForecast { get; set; }
        public DateTime RetrievedAt { get; set; }
    }
}