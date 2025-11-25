using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text.Json;
using ThreatSense.Data;
using ThreatSense.Models;
using ThreatSense.Services;

namespace ThreatSense.Controllers
{
    public class RiskDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly RiskScoreService _scoreService;

        public RiskDashboardController(ApplicationDbContext context, UserManager<AppUser> userManager, RiskScoreService scoreService)
        {
            _context = context;
            _userManager = userManager;
            _scoreService = scoreService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                // If not logged in, show an empty page or redirect to login
                return RedirectToAction("Login", "Account");
            }

            // Get last 30 events
            var eventsList = await _context.RiskEvents
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.Timestamp)
                .Take(30)
                .ToListAsync();

            // Calculate score via service (you can use your RiskService too)
            var score = await _scoreService.CalculateUserRiskAsync(userId);

            // Build breakdown counts by type heuristically from Description or other stored Type
            var breakdown = eventsList
                .GroupBy(e => {
                    var desc = (e.Description ?? "").ToLower();
                    if (desc.Contains("url") || desc.Contains("link")) return "Malicious URL";
                    if (desc.Contains("email") || desc.Contains("phish")) return "Phishing Email";
                    if (desc.Contains("breach")) return "Account Breach";
                    return "Other";
                })
                .Select(g => new { Label = g.Key, Count = g.Count() })
                .ToList();

            var labels = breakdown.Select(b => b.Label).ToArray();
            var counts = breakdown.Select(b => b.Count).ToArray();

            ViewBag.Score = score;
            ViewBag.ChartLabelsJson = JsonSerializer.Serialize(labels);
            ViewBag.ChartDataJson = JsonSerializer.Serialize(counts);

            return View(eventsList);
        }
    }
}
