using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WeatherApp.Common.Contracts;
using WeatherApp.Common.Models;
using WeatherApp.WinForms.Models.ViewModels;
using WeatherApp.WinForms.Views;

namespace WeatherApp.WinForms.Presenters
{
    public class WeatherPresenter
    {
        private readonly IWeatherView _view;
        private readonly IWeatherApiClient _apiClient;

        public WeatherPresenter(IWeatherView view, IWeatherApiClient apiClient)
        {
            _view = view;
            _apiClient = apiClient;
        }

        public async Task LoadWeatherAsync(string location = "moscow")
        {
            try
            {
                _view.ShowLoading();

                var data = await _apiClient.GetWeatherAsync(location);

                var viewModel = new WeatherViewModel
                {
                    LocationDisplay = $"{data.Location.Name}, {data.Location.Country}",
                    TemperatureDisplay = $"{data.Current.TempC:0}°C",
                    FeelsLikeDisplay = $"{data.Current.FeelslikeC:0}°C",
                    ConditionText = data.Current.Condition.Text,
                    ConditionIconUrl = $"https:{data.Current.Condition.Icon}",
                    WindDisplay = $"Ветер: {data.Current.WindKph} км/ч",
                    HumidityDisplay = $"Влажность: {data.Current.Humidity}%",
                    RetrievedAt = DateTime.Now,
                    HourlyForecast = CreateHourlyForecast(data),
                    DailyForecast = CreateDailyForecast(data)
                };

                _view.ShowWeather(viewModel);
                _view.ShowLastUpdateTime(viewModel.RetrievedAt);
            }
            catch (Exception ex)
            {
                _view.ShowError($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private List<HourlyViewModel> CreateHourlyForecast(WeatherResponse data)
        {
            var now = DateTime.Now;
            var today = now.Date;
            var tomorrow = today.AddDays(1);

            return data.Forecast.ForecastDay?
                .Where(d => d.Date.Date == today || d.Date.Date == tomorrow)
                .SelectMany(d => d.Hour)
                .Where(h => h.Time >= now || h.Time.Date == tomorrow)
                .Select(h => new HourlyViewModel
                {
                    TimeDisplay = h.Time.ToString("HH:mm"),
                    TemperatureDisplay = $"{h.TempC:0}°C",
                    ConditionIconUrl = $"https:{h.Condition.Icon}"
                })
                .ToList() ?? new List<HourlyViewModel>();
        }

        private List<DailyViewModel> CreateDailyForecast(WeatherResponse data)
        {
            return data.Forecast.ForecastDay?
                .Take(3)
                .Select(d => new DailyViewModel
                {
                    DateDisplay = d.Date.ToString("ddd, d MMM"),
                    TemperatureRangeDisplay = $"{d.Day.MintempC:0}° / {d.Day.MaxtempC:0}°",
                    ConditionText = d.Day.Condition.Text,
                    ConditionIconUrl = $"https:{d.Day.Condition.Icon}"
                })
                .ToList() ?? new List<DailyViewModel>();
        }
    }
}