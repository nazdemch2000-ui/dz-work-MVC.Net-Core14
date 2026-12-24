namespace Dz14.Models
{
    public class WeatherResponse
    {
        public required string City { get; set; }

        public float Temperature { get; set; }

        public string Description { get; set; } = string.Empty;

        public int Humidity { get; set; }

        public float WindSpeed { get; set; }




    }
}
