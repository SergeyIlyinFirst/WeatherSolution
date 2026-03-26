using System.Web.Http;
using WeatherApp.WebApi.App_Start;

namespace WeatherApp.WebApi
{
    public partial class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            GlobalConfiguration.Configure(WebApiConfig.Register);
            AutofacConfig.Configure();
        }
    }
}