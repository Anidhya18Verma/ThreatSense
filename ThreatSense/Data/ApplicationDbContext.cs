using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ThreatSense.Models;
namespace ThreatSense.Data { public class ApplicationDbContext : IdentityDbContext<AppUser> { public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<RiskEvent> RiskEvents { get; set; }
        public DbSet<UserRiskProfile> UserRiskProfiles { get; set; } 
        public DbSet<UrlScanResult> UrlScanResults { get; set; } 
        public DbSet<EmailScanResult> EmailScanResults { get; set; }
        public DbSet<MissionTask> MissionTasks { get; set; }
    }
}