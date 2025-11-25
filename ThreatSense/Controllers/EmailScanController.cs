using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ThreatSense.Data;
using ThreatSense.Models;
using ThreatSense.Services;
using System;
using System.Threading.Tasks;

namespace ThreatSense.Controllers
{
    [Route("EmailScanner")]
    public class EmailScanController : Controller
    {
        private readonly EmailAnalyzerService _emailAnalyzer;
        private readonly RiskService _riskService;
        private readonly UserManager<AppUser> _userManager;
        private readonly ApplicationDbContext _db;

        public EmailScanController(
            EmailAnalyzerService analyzer,
            RiskService riskService,
            UserManager<AppUser> userManager,
            ApplicationDbContext db)
        {
            _emailAnalyzer = analyzer;
            _riskService = riskService;
            _userManager = userManager;
            _db = db;
        }

        // GET: /EmailScanner/CheckEmail
        [HttpGet("CheckEmail")]
        public IActionResult CheckEmail()
        {
            return View();
        }

        // POST: /EmailScanner/CheckEmail
        [HttpPost("CheckEmail")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckEmail(string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(body))
            {
                ViewBag.Verdict = "Error";
                ViewBag.Reason = "Both subject and body are required.";
                return View();
            }

            var (verdict, reason) = _emailAnalyzer.Analyze(subject, body);
            var userId = _userManager.GetUserId(User);

            int score = verdict == "Likely Phishing" ? 25 :
                        verdict == "Suspicious" ? 10 : 0;

            // Add risk event
            _riskService.AddRiskEvent(userId, $"Email Scan: {verdict}", score);

            // Save scan log into DB
            var log = new EmailScanResult
            {
                UserId = userId,
                Subject = subject,
                Verdict = verdict,
                Reason = reason,
                RiskScore = score,
                ScanDate = DateTime.Now
            };

            _db.EmailScanResults.Add(log);
            await _db.SaveChangesAsync();

            ViewBag.Verdict = verdict;
            ViewBag.Reason = reason;

            return View();
        }
    }
}
