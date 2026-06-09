using IoT.Data;
using IoT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IoT.Controllers
{
    [ApiController]
    [Route("api/weather")]
    public class WeatherController : ControllerBase
    {
        private readonly AppDbContext _db;

        public WeatherController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> Post(
            [FromBody] WeatherMeasurement measurement)
        {
            if (measurement == null) return BadRequest();

            measurement.Timestamp = DateTime.UtcNow;

            _db.WeatherMeasurements.Add(measurement);

            var station = await _db.WeatherStations
                .FirstOrDefaultAsync(
                    s => s.Id == measurement.StationId
                );

            if (station != null)
            {
                station.LastSeen = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync();

            return Ok();
        }

        [HttpPost("station/{name}")]

        public async Task<IActionResult> CreateStation(string name, [FromBody] string location)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Name required.");
            if(string.IsNullOrWhiteSpace(location))
                location = "Unknown";
            var station = new WeatherStation
            {
                Name = name,
                Location = location,
                LastSeen = DateTime.UtcNow
            };
            _db.WeatherStations.Add(station);
            await _db.SaveChangesAsync();
            return Ok(station);
        }


        [HttpGet("latest")]
        public async Task<IActionResult> GetLatest()
        {
            var latest = await _db.WeatherMeasurements
                .OrderByDescending(x => x.Timestamp)
                .Take(1)
                .ToListAsync();

            return Ok(latest);
        }

        [HttpGet("station/{id}")]
        public async Task<IActionResult> GetByStation(int id)
        {
            var result = await _db.WeatherMeasurements
                .Where(x => x.StationId == id)
                .OrderBy(x => x.Timestamp)
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("stations")]
        public async Task<IActionResult> GetStations()
        {
            var stations = await _db.WeatherStations
                .OrderBy(s => s.Name)
                .Select(s => new StationDashboardDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Location = s.Location,
                    LastSeen = s.LastSeen,
                    IsActive = s.LastSeen > DateTime.UtcNow.AddMinutes(-50)
                })
                .ToListAsync();
            return Ok(stations);
        }
    }
}