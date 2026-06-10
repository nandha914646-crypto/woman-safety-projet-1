using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using woman_safety_projet.Data;
using woman_safety_projet.Hubs;
using woman_safety_projet.Models;

namespace woman_safety_projet.Controllers
{
    [Authorize]
    public class EmergencyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<AlertHub> _hubContext;

        public EmergencyController(ApplicationDbContext context, IHubContext<AlertHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TriggerSOS(double latitude, double longitude)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return Json(new { success = false, message = "User session not found" });
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return Json(new { success = false, message = "User database record not found" });
            }

            // Update user status
            user.SafetyStatus = "Emergency";
            user.Latitude = latitude;
            user.Longitude = longitude;
            user.LastUpdated = DateTime.Now;
            _context.Entry(user).State = EntityState.Modified;

            // Log the SOS Alert
            var alert = new SOSAlert
            {
                UserId = userId,
                FullName = user.FullName,
                Phone = user.Phone,
                Latitude = latitude,
                Longitude = longitude,
                AlertTime = DateTime.Now,
                Status = "Active"
            };

            _context.SOSAlerts.Add(alert);
            await _context.SaveChangesAsync();

            // Broadcast real-time SignalR notification to police and admins
            await _hubContext.Clients.All.SendAsync(
                "ReceiveSOSAlert",
                alert.Id.ToString(),
                alert.FullName,
                alert.Phone,
                alert.Latitude,
                alert.Longitude,
                alert.AlertTime.ToString("hh:mm tt, dd MMM yyyy")
            );

            // Fetch family emergency contacts to simulate alerts
            var familyContacts = await _context.EmergencyContacts.Where(c => c.UserId == userId).ToListAsync();
            var contactsNotified = familyContacts.Select(c => c.Name + " (" + c.Phone + ")").ToList();

            // Find nearest police station mock distance
            var nearestStation = await _context.PoliceStations
                .OrderBy(s => Math.Pow(s.Latitude - latitude, 2) + Math.Pow(s.Longitude - longitude, 2))
                .FirstOrDefaultAsync();

            return Json(new
            {
                success = true,
                message = "Emergency Alert Sent Successfully!",
                alertId = alert.Id,
                alertTime = alert.AlertTime.ToString("hh:mm tt, dd MMM yyyy"),
                contactsAlerted = contactsNotified,
                notifiedStation = nearestStation?.Name ?? "Central Police HQ",
                controlRoomNotified = "National Safety Command Center Hub"
            });
        }
    }
}
