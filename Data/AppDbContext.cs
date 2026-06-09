using Microsoft.EntityFrameworkCore;
using IoT.Models;

namespace IoT.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<WeatherStation> WeatherStations { get; set; }

        public DbSet<WeatherMeasurement> WeatherMeasurements { get; set; }
    }
}