using System.Web.Http;

namespace WeatherApp.WebApi.Controllers
{
    [RoutePrefix("")]
    public class HomeController : ApiController
    {
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetWelcome()
        {
            return Json(new 
            { 
                message = "Добро пожаловать в Weather API!",
                version = "1.0",
                endpoints = new[]
                {
                    "/api/weather/moscow",
                    "/api/weather/{city}"
                }
            });
        }
    }
}