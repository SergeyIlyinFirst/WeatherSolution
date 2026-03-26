using System;
using System.Configuration;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using WeatherApp.Common.Contracts;
using WeatherApp.Common.Exceptions;
using WeatherApp.Common.Models;

namespace WeatherApp.WebApi.Services
{
    public class WeatherApiClient : IWeatherApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string ApiKey;

        public WeatherApiClient()
        {
            ApiKey = ConfigurationManager.AppSettings["WeatherApiKey"];
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(ConfigurationManager.AppSettings["WeatherApiBaseAddress"]),
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        public async Task<WeatherResponse> GetWeatherAsync(string query)
        {
            try
            {
                var currentUrl = $"current.json?key={ApiKey}&q={query}";
                var forecastUrl = $"forecast.json?key={ApiKey}&q={query}&days=3";

                var currentTask = _httpClient.GetStringAsync(currentUrl);
                var forecastTask = _httpClient.GetStringAsync(forecastUrl);

                await Task.WhenAll(currentTask);

                var forecastJson = await forecastTask;
                var currentJson = await currentTask;
                

                return MergeResponses(currentJson, forecastJson);
            }
            catch (HttpRequestException ex)
            {
                throw new WeatherApiException($"HTTP error: {ex.Message}", ex);
            }
            catch (JsonException ex)
            {
                throw new WeatherApiException($"JSON parsing error: {ex.Message}", ex);
            }
        }

        private WeatherResponse MergeResponses(string currentJson, string forecastJson)
        {
            var current = JsonConvert.DeserializeObject<dynamic>(currentJson);
            var forecast = JsonConvert.DeserializeObject<dynamic>(forecastJson);

            var mergedJson = $@"{{
                ""location"": {current.location},
                ""current"": {current.current},
                ""forecast"": {forecast.forecast}
            }}";

            return JsonConvert.DeserializeObject<WeatherResponse>(mergedJson);
        }
    }
}