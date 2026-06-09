namespace IoT.Models
{
    public class StationDashboardDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Location { get; set; } = "";

        public DateTime LastSeen { get; set; }

        public bool IsActive { get; set; }
    }
}