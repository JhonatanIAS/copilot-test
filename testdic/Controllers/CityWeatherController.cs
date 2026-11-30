using Microsoft.AspNetCore.Mvc;
using testdic.Business;

namespace testdic.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CityWeatherController : ControllerBase
    {
        private readonly ICityWeatherBusiness _business;

        public CityWeatherController(ICityWeatherBusiness business)
        {
            _business = business;
        }

        [HttpGet("{city}", Name = "GetCityWeather")]
        public IActionResult Get(string city)
        {
            return Ok(new { City = city, TemperatureC = _business.GetRandomTemperature() });
        }
    }
}
