namespace IoT.Models
{
    public class WeatherStation
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Location { get; set; } = "";

        public DateTime LastSeen { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}