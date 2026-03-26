using System;
using WeatherApp.WinForms.Models.ViewModels;

namespace WeatherApp.WinForms.Views
{
    public interface IWeatherView
    {
        void ShowLoading();
        void ShowWeather(WeatherViewModel data);
        void ShowError(string message);
        void ShowLastUpdateTime(DateTime time);
    }
}