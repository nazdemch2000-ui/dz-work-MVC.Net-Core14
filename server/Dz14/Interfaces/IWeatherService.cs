using Dz14.Models;
namespace Dz14.Interfaces
{
    public interface IWeatherService
    {
        public Task<WeatherResponse?> GetWeatherAsync(string city);

        public Task<List<WeatherResponse>> GetAllCitiesAsync();
    }
}
