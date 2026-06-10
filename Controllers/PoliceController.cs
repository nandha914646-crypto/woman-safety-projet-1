using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using woman_safety_projet.Data;
using woman_safety_projet.Models.ViewModels;

namespace woman_safety_projet.Controllers
{
    [Authorize(Roles = "Police,Admin")]
    public class PoliceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PoliceController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var activeAlerts = await _context.SOSAlerts
                .Where(a => a.Status == "Active")
                .OrderByDescending(a => a.AlertTime)
                .ToListAsync();

            var stations = await _context.PoliceStations.ToListAsync();

            var activeCount = await _context.SOSAlerts.CountAsync(a => a.Status == "Active");
            var resolvedCount = await _context.SOSAlerts.CountAsync(a => a.Status == "Resolved");

            var viewModel = new PoliceDashboardViewModel
            {
                ActiveAlerts = activeAlerts,
                NearStations = stations,
                ActiveAlertsCount = activeCount,
                ResolvedAlertsCount = resolvedCount
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResolveAlert(int alertId)
        {
            var alert = await _context.SOSAlerts.FindAsync(alertId);
            if (alert != null)
            {
                var officerName = User.Identity?.Name ?? "Officer Rajesh Kumar";
                alert.Status = "Resolved";
                alert.ResolvedBy = officerName;
                alert.ResolvedTime = DateTime.Now;

                _context.Entry(alert).State = EntityState.Modified;

                // Also reset the user safety status if they were marked in emergency
                var user = await _context.Users.FindAsync(alert.UserId);
                if (user != null)
                {
                    user.SafetyStatus = "Safe";
                    _context.Entry(user).State = EntityState.Modified;
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Alert #{alertId} resolved by {officerName}.";
            }

            return RedirectToAction(nameof(Dashboard));
        }

        [HttpGet]
        public async Task<IActionResult> GetActiveAlertsJSON()
        {
            var alerts = await _context.SOSAlerts
                .Where(a => a.Status == "Active")
                .Select(a => new
                {
                    a.Id,
                    a.FullName,
                    a.Phone,
                    a.Latitude,
                    a.Longitude,
                    AlertTime = a.AlertTime.ToString("yyyy-MM-dd HH:mm:ss")
                })
                .ToListAsync();

            return Json(alerts);
        }
    }
}
