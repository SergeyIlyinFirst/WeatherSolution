using System;

namespace WeatherApp.Common.Exceptions
{
    public class WeatherApiException : Exception
    {
        public int StatusCode { get; set; }

        public WeatherApiException(string message) : base(message) { }

        public WeatherApiException(string message, int statusCode) : base(message)
        {
            StatusCode = statusCode;
        }

        public WeatherApiException(string message, Exception innerException) : base(message, innerException) { }
    }
}