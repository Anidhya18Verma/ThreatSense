using Microsoft.AspNetCore.Identity;
using System;

namespace ThreatSense.Models
{
    public class AppUser : IdentityUser
    {
        public DateTime? LastLogin { get; set; } = DateTime.Now;
    }
}
