using System;
using System.Threading.Tasks;
using System.Web.Http.Results;
using Moq;
using WeatherApp.Common.Contracts;
using WeatherApp.Common.Models;
using WeatherApp.WebApi.Controllers;
using Xunit;

namespace WeatherApp.Tests.WebApi
{
    public class WeatherControllerTests
    {
        private readonly Mock<IWeatherApiClient> _mockService;
        private readonly WeatherController _controller;

        public WeatherControllerTests()
        {
            _mockService = new Mock<IWeatherApiClient>();
            _controller = new WeatherController(_mockService.Object);
        }

        [Fact]
        public async Task Get_WithValidQuery_ReturnsOkResult()
        {
            // Arrange
            var expectedResponse = new WeatherResponse
            {
                Location = new Location { Name = "Moscow", Country = "Russia" },
                Current = new CurrentWeather() { TempC = 15 }
            };
            _mockService.Setup(s => s.GetWeatherAsync("Moscow"))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Get("Moscow");

            // Assert
            var okResult = Assert.IsType<OkNegotiatedContentResult<WeatherResponse>>(result);
            Assert.Equal("Moscow", okResult.Content.Location.Name);
        }

        [Fact]
        public async Task Get_WithInvalidQuery_ReturnsInternalServerError()
        {
            // Arrange
            _mockService.Setup(s => s.GetWeatherAsync("Invalid"))
                .ThrowsAsync(new Exception("API error"));

            // Act
            var result = await _controller.Get("Invalid");

            // Assert
            Assert.IsType<ExceptionResult>(result);
        }
    }
}