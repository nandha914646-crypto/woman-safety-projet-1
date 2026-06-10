using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using woman_safety_projet.Data;
using woman_safety_projet.Models;
using woman_safety_projet.Models.ViewModels;

namespace woman_safety_projet.Controllers
{
    [Authorize(Roles = "User,Admin")]
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var contacts = await _context.EmergencyContacts.Where(c => c.UserId == userId).ToListAsync();
            var recentAlerts = await _context.SOSAlerts.Where(a => a.UserId == userId).OrderByDescending(a => a.AlertTime).Take(5).ToListAsync();
            var activeJourney = await _context.Journeys.FirstOrDefaultAsync(j => j.UserId == userId && j.Status == "Active");

            var viewModel = new UserDashboardViewModel
            {
                User = user,
                EmergencyContacts = contacts,
                RecentAlerts = recentAlerts,
                ActiveJourney = activeJourney
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Tracking()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var activeJourney = await _context.Journeys.FirstOrDefaultAsync(j => j.UserId == userId && j.Status == "Active");
            if (activeJourney == null)
            {
                TempData["ErrorMessage"] = "No active journey. Please start a journey first.";
                return RedirectToAction(nameof(Dashboard));
            }

            return View(activeJourney);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StartJourney(string fromLocation, string toLocation)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.SafetyStatus = "InJourney";
                _context.Entry(user).State = EntityState.Modified;
            }

            // End any existing active journeys just in case
            var existingJourneys = await _context.Journeys.Where(j => j.UserId == userId && j.Status == "Active").ToListAsync();
            foreach (var ej in existingJourneys)
            {
                ej.Status = "Completed";
                ej.EndTime = DateTime.Now;
            }

            var journey = new Journey
            {
                UserId = userId,
                FromLocation = fromLocation,
                ToLocation = toLocation,
                StartTime = DateTime.Now,
                Status = "Active",
                CurrentLatitude = user?.Latitude ?? 28.5921,
                CurrentLongitude = user?.Longitude ?? 77.0460,
                CurrentSpeed = 0,
                DistanceRemaining = "Calculating...",
                EstimatedArrival = "Calculating..."
            };

            _context.Journeys.Add(journey);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Tracking));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EndJourney(int id)
        {
            var journey = await _context.Journeys.FindAsync(id);
            if (journey != null)
            {
                journey.Status = "Completed";
                journey.EndTime = DateTime.Now;
                _context.Entry(journey).State = EntityState.Modified;

                var user = await _context.Users.FindAsync(journey.UserId);
                if (user != null)
                {
                    user.SafetyStatus = "Safe";
                    _context.Entry(user).State = EntityState.Modified;
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Journey completed safely.";
            }

            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> UpdateLocationAPI(int userId, double latitude, double longitude, double? speed = null)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            user.Latitude = latitude;
            user.Longitude = longitude;
            user.LastUpdated = DateTime.Now;
            _context.Entry(user).State = EntityState.Modified;

            // Update journey location if active
            var activeJourney = await _context.Journeys.FirstOrDefaultAsync(j => j.UserId == userId && j.Status == "Active");
            if (activeJourney != null)
            {
                activeJourney.CurrentLatitude = latitude;
                activeJourney.CurrentLongitude = longitude;
                if (speed.HasValue)
                {
                    activeJourney.CurrentSpeed = speed.Value;
                }
                _context.Entry(activeJourney).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Location updated successfully" });
        }
    }
}
