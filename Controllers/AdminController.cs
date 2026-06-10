using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using woman_safety_projet.Data;
using woman_safety_projet.Models.ViewModels;

namespace woman_safety_projet.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var totalUsers = await _context.Users.CountAsync(u => u.Role == "User");
            var totalAlerts = await _context.SOSAlerts.CountAsync();
            var activeAlerts = await _context.SOSAlerts.CountAsync(a => a.Status == "Active");
            var resolvedAlerts = await _context.SOSAlerts.CountAsync(a => a.Status == "Resolved");

            // Mock Hotspot Danger Analytics (for heatmap canvas display)
            var hotspots = new List<HotspotDataPoint>
            {
                new HotspotDataPoint { LocationName = "Connaught Place Sector 4", Latitude = 28.6304, Longitude = 77.2177, DangerLevel = 8, AlertCount = 14 },
                new HotspotDataPoint { LocationName = "Dwarka Metro Crossing", Latitude = 28.5921, Longitude = 77.0460, DangerLevel = 5, AlertCount = 8 },
                new HotspotDataPoint { LocationName = "Saket District Court Area", Latitude = 28.5244, Longitude = 77.2066, DangerLevel = 9, AlertCount = 21 },
                new HotspotDataPoint { LocationName = "Karol Bagh Market St", Latitude = 28.6442, Longitude = 77.1892, DangerLevel = 7, AlertCount = 12 },
                new HotspotDataPoint { LocationName = "Noida Sec 62 Transit Hub", Latitude = 28.6273, Longitude = 77.3727, DangerLevel = 6, AlertCount = 9 }
            };

            // Historical Analytics monthly charts
            var now = DateTime.Now;
            var monthlyReports = new List<MonthlyReportPoint>
            {
                new MonthlyReportPoint { Month = now.AddMonths(-5).ToString("MMM yyyy"), TotalAlerts = 22, ResolvedAlerts = 22 },
                new MonthlyReportPoint { Month = now.AddMonths(-4).ToString("MMM yyyy"), TotalAlerts = 35, ResolvedAlerts = 34 },
                new MonthlyReportPoint { Month = now.AddMonths(-3).ToString("MMM yyyy"), TotalAlerts = 18, ResolvedAlerts = 18 },
                new MonthlyReportPoint { Month = now.AddMonths(-2).ToString("MMM yyyy"), TotalAlerts = 40, ResolvedAlerts = 39 },
                new MonthlyReportPoint { Month = now.AddMonths(-1).ToString("MMM yyyy"), TotalAlerts = 29, ResolvedAlerts = 29 },
                new MonthlyReportPoint { Month = now.ToString("MMM yyyy"), TotalAlerts = totalAlerts, ResolvedAlerts = resolvedAlerts }
            };

            var viewModel = new AdminDashboardViewModel
            {
                TotalUsers = totalUsers,
                TotalAlerts = totalAlerts,
                ActiveEmergencies = activeAlerts,
                ResolvedAlerts = resolvedAlerts,
                Hotspots = hotspots,
                MonthlyReport = monthlyReports
            };

            return View(viewModel);
        }
    }
}
