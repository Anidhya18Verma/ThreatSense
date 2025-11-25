using ThreatSense.Data;
using System.Linq;
using System.Threading.Tasks;

namespace ThreatSense.Services
{
    public class RiskScoreService
    {
        private readonly ApplicationDbContext _db;

        public RiskScoreService(ApplicationDbContext db)
        {
            _db = db;
        }

        // Simple calculation: sum recent RiskScoreChange values and cap at 100
        public async Task<int> CalculateUserRiskAsync(string userId)
        {
            var events = _db.RiskEvents.Where(e => e.UserId == userId).ToList();
            if (!events.Any()) return 0;

            int score = events.Sum(e => e.Score);
            if (score < 0) score = 0;
            if (score > 100) score = 100;
            return score;
        }
    }
}
