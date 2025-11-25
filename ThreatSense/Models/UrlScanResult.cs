using System;
using System.ComponentModel.DataAnnotations;

namespace ThreatSense.Models
{
    public class UrlScanResult
    {
        [Key]
        public int Id { get; set; }

        public string UserId { get; set; }

        [Required]
        public string Url { get; set; }

        public bool IsMalicious { get; set; }
        public string Verdict { get; set; }
        public string Reason { get; set; }

        public DateTime ScanDate { get; set; } = DateTime.UtcNow;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    }
}
