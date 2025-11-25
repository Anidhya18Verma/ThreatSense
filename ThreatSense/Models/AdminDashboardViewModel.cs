using System.Collections.Generic;

namespace ThreatSense.Models
{
    public class AdminDashboardViewModel
    {
        public List<AdminUserViewModel> Users { get; set; }
        public DashboardStatsViewModel Stats { get; set; }
    }
}
