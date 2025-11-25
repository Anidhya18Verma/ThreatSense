namespace ThreatSense.Models
{
    public class DashboardStatsViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalEmailsScanned { get; set; }
        public int TotalUrlsScanned { get; set; }
        public int TotalSuspicious { get; set; }
    }
}
