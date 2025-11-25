using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ThreatSense.Data;
using ThreatSense.Models;

namespace ThreatSense.Services
{
    public class RiskService
    {
        private readonly ApplicationDbContext _context;

        public RiskService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Add a risk event
        public void AddRiskEvent(string userId, string description, int scoreChange, string severity = "Low")
        {
            var profile = _context.UserRiskProfiles.FirstOrDefault(u => u.UserId == userId);

            if (profile == null)
            {
                profile = new UserRiskProfile
                {
                    UserId = userId,
                    TotalRiskScore = 0
                };
                _context.UserRiskProfiles.Add(profile);
            }

            profile.TotalRiskScore += scoreChange;

            _context.RiskEvents.Add(new RiskEvent
            {
                UserId = userId,
                Description = description,
                Score = scoreChange,          // updated
                EventType = severity,         // updated
                Timestamp = DateTime.Now      // ensure DateTime
            });


            _context.SaveChanges();
        }

        // Get all risk events for a specific user
        public async Task<List<RiskEvent>> GetUserRiskEventsAsync(string userId)
        {
            return await _context.RiskEvents
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.Timestamp)
                .ToListAsync();
        }

        // Get all risk events (for admin)
        public async Task<List<RiskEvent>> GetAllRiskEventsAsync()
        {
            return await _context.RiskEvents
                .OrderByDescending(r => r.Timestamp)
                .ToListAsync();
        }

        // Optional: get high-risk events
        public async Task<List<RiskEvent>> GetHighRiskEventsAsync()
        {
            return await _context.RiskEvents
                .Where(r => r.Severity == "High")
                .OrderByDescending(r => r.Timestamp)
                .ToListAsync();
        }
    }
}
