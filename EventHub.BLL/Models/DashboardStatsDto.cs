namespace EventHub.Domain.DTOs
{
    public class DashboardStatsDto
    {
        public int TotalUsers        { get; set; }
        public int TotalOrganizers   { get; set; }
        public int TotalEvents       { get; set; }
        public int PendingEvents     { get; set; }
    }
}