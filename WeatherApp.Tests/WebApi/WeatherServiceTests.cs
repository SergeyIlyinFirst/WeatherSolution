using System.Threading.Tasks;
using WeatherApp.Common.Contracts;
using WeatherApp.WebApi.Services;
using Xunit;

namespace WeatherApp.Tests.WebApi
{
    public class WeatherServiceTests
    {
        private readonly IWeatherApiClient _apiClient;

        public WeatherServiceTests()
        {
            _apiClient = new WeatherApiClient();
        }

        [Fact]
        public async Task GetWeatherAsync_ReturnsMappedData()
        {
            // Act
            var result = await _apiClient.GetWeatherAsync("Moscow");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Moscow", result.Location.Name);
        }
    }
}