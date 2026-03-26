using System.Threading.Tasks;
using WeatherApp.Common.Models;

namespace WeatherApp.Common.Contracts
{
    public interface IWeatherApiClient
    {
        Task<WeatherResponse> GetWeatherAsync(string query);
    }
}