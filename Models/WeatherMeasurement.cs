namespace IoT.Models
{    public class WeatherMeasurement
    {
        public int Id { get; set; }
        public int StationId { get; set; }
        public double Temperature { get; set; }
        public double Humidity { get; set; }
        public double Pressure { get; set; }
        public double Brightness { get; set; }
        public double UV { get; set; }
        public double WindSpeed { get; set; }
        public double WindDirection { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}