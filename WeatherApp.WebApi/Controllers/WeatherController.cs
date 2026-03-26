using System;
using System.Threading.Tasks;
using System.Web.Http;
using WeatherApp.Common.Contracts;

namespace WeatherApp.WebApi.Controllers
{
    [RoutePrefix("api/weather")]
    public class WeatherController : ApiController
    {
        private readonly IWeatherApiClient _apiClient;

        public WeatherController(IWeatherApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        [Route("{query}")]
        public async Task<IHttpActionResult> Get(string query)
        {
            try
            {
                var result = await _apiClient.GetWeatherAsync(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("moscow")]
        public async Task<IHttpActionResult> GetMoscow()
        {
            return await Get("Москва");
        }
    }
}