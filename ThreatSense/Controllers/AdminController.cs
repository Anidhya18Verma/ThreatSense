using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ThreatSense.Data;
using ThreatSense.Models;

namespace ThreatSense.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public AdminController(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var users = await _userManager.Users.ToListAsync();
            var userViewModels = new List<AdminUserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                int emailScanCount = await _context.EmailScanResults
                    .CountAsync(e => e.UserId == user.Id);

                int urlScanCount = await _context.UrlScanResults
                    .CountAsync(u => u.UserId == user.Id);

                int suspiciousCount = await _context.RiskEvents
                    .CountAsync(r => r.UserId == user.Id && r.Severity == "High");

                userViewModels.Add(new AdminUserViewModel
                {
                    UserId = user.Id,
                    Email = user.Email,
                    Roles = roles,
                    EmailsScanned = emailScanCount,
                    UrlsScanned = urlScanCount,
                    SuspiciousCount = suspiciousCount,
                    LastLogin = user.LastLogin ?? DateTime.Now
                });
            }

            var model = new AdminDashboardViewModel
            {
                Users = userViewModels,
                Stats = new DashboardStatsViewModel
                {
                    TotalUsers = userViewModels.Count,
                    TotalEmailsScanned = await _context.EmailScanResults.CountAsync(),
                    TotalUrlsScanned = await _context.UrlScanResults.CountAsync(),
                    TotalSuspicious = await _context.RiskEvents.CountAsync(r => r.Severity == "High")
                }
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ChangeRole(string userId, string role)
        {
            if (userId == null || role == null)
                return RedirectToAction("Dashboard");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return RedirectToAction("Dashboard");

            var currentRoles = await _userManager.GetRolesAsync(user);

            // Only remove non-admin roles to avoid soft-locking admin
            foreach (var currentRole in currentRoles)
            {
                if (currentRole != "Admin")
                    await _userManager.RemoveFromRoleAsync(user, currentRole);
            }

            if (!await _roleManager.RoleExistsAsync(role))
                await _roleManager.CreateAsync(new IdentityRole(role));

            await _userManager.AddToRoleAsync(user, role);

            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            if (userId == null)
                return RedirectToAction("Dashboard");

            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                var roles = await _userManager.GetRolesAsync(user);

                // Never allow deleting ADMIN account by mistake 😏
                if (!roles.Contains("Admin"))
                    await _userManager.DeleteAsync(user);
            }

            return RedirectToAction("Dashboard");
        }
    }
}
