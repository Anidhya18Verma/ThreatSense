using System;

namespace ThreatSense.Models
{
    public class AdminUserViewModel
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public int EmailsScanned { get; set; }
        public int UrlsScanned { get; set; }
        public int SuspiciousCount { get; set; }
        public IList<string> Roles { get; set; }
        public DateTime? LastLogin { get; set; }
    }
}
