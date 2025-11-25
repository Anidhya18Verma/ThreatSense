using System;
using System.ComponentModel.DataAnnotations;

namespace ThreatSense.Models
{
    public class RiskEvent
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        public string Description { get; set; }

        // Score impact on user's risk meter
        public int Score { get; set; } = 0;

        // Severity classification of threat
        [Required]
        public string Severity { get; set; } = "Low";
        // Allowed values → "Low", "Medium", "High"

        // Type of event like URL Scan, Email Scan, Login, etc.
        [Required]
        public string EventType { get; set; } = "Scan";

        // Auto timestamp
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}
