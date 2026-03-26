using System;
using System.Configuration;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using WeatherApp.Common.Contracts;
using WeatherApp.Common.Models;

namespace WeatherApp.WinForms.Services
{
    public class WeatherApiClient : IWeatherApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public WeatherApiClient()
        {
            _baseUrl = ConfigurationManager.AppSettings["WebApiBaseUrl"];
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        public async Task<WeatherResponse> GetWeatherAsync(string query)
        {
            try
            {
                var response = await _httpClient.GetStringAsync($"{_baseUrl}{query}");
                return JsonConvert.DeserializeObject<WeatherResponse>(response);
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Failed to connect to weather service: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new Exception($"Failed to parse weather data: {ex.Message}", ex);
            }
        }
    }
}