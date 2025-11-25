using System.ComponentModel.DataAnnotations;

namespace ThreatSense.Models
{
    public class UserRiskProfile
    {
        [Key]
        public int Id { get; set; }

        public string UserId { get; set; }

        // Score between 0 - 100
        public int TotalRiskScore { get; set; }
    }
}
