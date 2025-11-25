using System;
using System.ComponentModel.DataAnnotations;

namespace ThreatSense.Models
{
    public class MissionTask
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; } = false;
        public DateTime AssignedDate { get; set; } = DateTime.UtcNow;
    }
}
