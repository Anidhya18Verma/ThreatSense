using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ThreatSense.Models;
using ThreatSense.Services;

namespace ThreatSense.Controllers
{
    public class UrlScannerController : Controller
    {
        private readonly UrlScannerService _scanner;
        private readonly RiskService _riskService;
        private readonly UserManager<AppUser> _userManager;

        public UrlScannerController(UrlScannerService scanner, RiskService riskService, UserManager<AppUser> userManager)
        {
            _scanner = scanner;
            _riskService = riskService;
            _userManager = userManager;
        }

        public IActionResult Index() => View();

        [HttpPost]
        public IActionResult Index(string inputUrl)
        {
            var (verdict, reason) = _scanner.ScanUrl(inputUrl);

            ViewBag.Verdict = verdict;
            ViewBag.Reason = reason;
            ViewBag.InputUrl = inputUrl;

            var userId = _userManager.GetUserId(User);

            if (userId != null)
            {
                int score = verdict == "Safe" ? 2 : 15;
                _riskService.AddRiskEvent(userId, $"Scanned URL: {inputUrl}", score);
            }

            return View();
        }
    }
}
