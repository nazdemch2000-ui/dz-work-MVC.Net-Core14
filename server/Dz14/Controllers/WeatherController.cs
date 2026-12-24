using Dz14.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace Dz14.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : Controller
    {
        private readonly IWeatherService _weatherService;

        public WeatherController(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }
        [HttpGet]
        
        public async Task<IActionResult> GetWeather(string city)
        {
            if(string.IsNullOrEmpty(city))
            {
                return BadRequest("City parameter is required.");
            }
            else
            {
                var weather = await _weatherService.GetWeatherAsync(city);
                if (weather == null)
                {
                    return NotFound();
                }
                return Ok(weather);
            }
           
        }
        [HttpGet]
        [Route("cities")]
        public async Task<IActionResult> GetAllCities()
        {
            var cities = await _weatherService.GetAllCitiesAsync();
            return Ok(cities);
        }
    }
}
