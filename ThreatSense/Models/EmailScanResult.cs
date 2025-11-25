using System;
using System.ComponentModel.DataAnnotations;

namespace ThreatSense.Models
{
    public class EmailScanResult
    {
        [Key]
        public int Id { get; set; }

        public int RiskScore { get; set; }

        public string UserId { get; set; }

        public string Subject { get; set; }
        public string Body { get; set; } = "";

        public string Verdict { get; set; }
        public string Reason { get; set; }
        public string Severity { get; set; } = "Low";


        public DateTime ScanDate { get; set; } = DateTime.UtcNow;
    }
}
