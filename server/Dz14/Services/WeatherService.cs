using Dz14.Interfaces;
using Dz14.Models;
namespace Dz14.Services
{
    public class WeatherService : IWeatherService
    {
        public readonly List<WeatherResponse> _weatherData = new List<WeatherResponse>
        {
            new WeatherResponse
            {
                City = "Kyiv",
                Temperature = 25.0f,
                Description = "Sunny",
                Humidity = 60,
                WindSpeed = 5.0f
            },
            new WeatherResponse
            {
                City = "Lviv",
                Temperature = 18.0f,
                Description = "Cloudy",
                Humidity = 70,
                WindSpeed = 10.0f
            },
            new WeatherResponse
            {
                City = "Odessa",
                Temperature = 30.0f,
                Description = "Rainy",
                Humidity = 80,
                WindSpeed = 15.0f
            },
            new WeatherResponse
            {
                City = "Kharkiv",
                Temperature = 22.0f,
                Description = "Partly cloudy",
                Humidity = 65,
                WindSpeed = 8.0f
            },
            new WeatherResponse
            {
                City = "Dnipro",
                Temperature = 27.0f,
                Description = "Clear",
                Humidity = 55,
                WindSpeed = 6.0f
            },
            new WeatherResponse
            {
                City = "Zaporizhzhia",
                Temperature = 28.0f,
                Description = "Windy",
                Humidity = 50,
                WindSpeed = 18.0f
            },
            new WeatherResponse
            {
                City = "Vinnytsia",
                Temperature = 19.0f,
                Description = "Foggy",
                Humidity = 85,
                WindSpeed = 4.0f
            },
            new WeatherResponse
            {
                City = "Ternopil",
                Temperature = 16.0f,
                Description = "Snow",
                Humidity = 90,
                WindSpeed = 12.0f
            }
        };

        public Task<WeatherResponse?> GetWeatherAsync(string city)
        {
            var weather = _weatherData.FirstOrDefault(
                w => string.Equals(w.City, city, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(weather);
        }
        public Task<List<WeatherResponse>> GetAllCitiesAsync()
        {
            var cities = _weatherData.Select(w => new WeatherResponse
            {
                City = w.City,
                
            }).ToList();
            return Task.FromResult(cities);
        }
    }
}
