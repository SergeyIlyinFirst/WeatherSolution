using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using WeatherApp.Common.Contracts;
using WeatherApp.Common.Models;
using WeatherApp.WinForms.Models.ViewModels;
using WeatherApp.WinForms.Presenters;
using WeatherApp.WinForms.Views;
using Xunit;

namespace WeatherApp.Tests.WinForms
{
    public class WeatherPresenterTests
    {
        private readonly Mock<IWeatherView> _mockView;
        private readonly Mock<IWeatherApiClient> _mockApiClient;
        private readonly WeatherPresenter _presenter;

        public WeatherPresenterTests()
        {
            _mockView = new Mock<IWeatherView>();
            _mockApiClient = new Mock<IWeatherApiClient>();
            _presenter = new WeatherPresenter(_mockView.Object, _mockApiClient.Object);
        }

        [Fact]
        public async Task LoadWeatherAsync_Success_ShowsWeather()
        {
            // Arrange
            var apiResponse = new WeatherResponse
            {
                Location = new Location { Name = "Moscow", Country = "Russia" },
                Current = new CurrentWeather
                {
                    TempC = 15, 
                    FeelslikeC = 13,
                    WindKph = 10, 
                    Humidity = 65, 
                    Condition = new Condition()
                    {
                        Text = string.Empty, 
                        Icon = string.Empty
                    }
                },
                Forecast = new Forecast
                {
                    ForecastDay = new List<ForecastDay>()
                    {
                        new ForecastDay()
                        {
                            Date = DateTime.Now,
                            Day = new Day()
                            {
                                MaxtempC = 0,
                                MintempC = 0,
                                Condition = new Condition()
                                {
                                    Text = string.Empty, 
                                    Icon = string.Empty
                                }
                            },
                            Hour = new List<Hour>()
                            {
                                new Hour()
                                {
                                    TempC = 0,
                                    Time = DateTime.Now,
                                    Condition = new Condition()
                                    {
                                        Text = string.Empty, 
                                        Icon = string.Empty
                                    }
                                }
                            }
                        }
                    }
                }
            };
            _mockApiClient.Setup(c => c.GetWeatherAsync("Moscow"))
                .ReturnsAsync(apiResponse);

            // Act
            await _presenter.LoadWeatherAsync("Moscow");

            // Assert
            _mockView.Verify(v => v.ShowLoading(), Times.Once);
            _mockView.Verify(v => v.ShowWeather(It.IsAny<WeatherViewModel>()), Times.Once());
            _mockView.Verify(v => v.ShowLastUpdateTime(It.IsAny<DateTime>()), Times.Once());
        }

        [Fact]
        public async Task LoadWeatherAsync_Error_ShowsError()
        {
            // Arrange
            _mockApiClient.Setup(c => c.GetWeatherAsync("Moscow"))
                .ThrowsAsync(new Exception("Network error"));

            // Act
            await _presenter.LoadWeatherAsync("Moscow");

            // Assert
            _mockView.Verify(v => v.ShowLoading(), Times.Once);
            _mockView.Verify(v => v.ShowError(It.Is<string>(s => s.Contains("Network error"))), Times.Once);
        }
    }
}