using ExceptionHandling.Domain;
using Microsoft.AspNetCore.Mvc;

namespace ExceptionHandling.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly IWeatherService _weatherService;

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(
            IWeatherService weatherService,
            ILogger<WeatherForecastController> logger)
        {
            _weatherService = weatherService;
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public ActionResult <IEnumerable<WeatherForecast>> Get(string cityName)
        {            
                return _weatherService.Get(cityName).ToArray();
        }
    }
}
