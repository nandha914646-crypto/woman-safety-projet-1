using System.Collections.Generic;

namespace woman_safety_projet.Models.ViewModels
{
    public class UserDashboardViewModel
    {
        public User User { get; set; } = new User();
        public List<EmergencyContact> EmergencyContacts { get; set; } = new List<EmergencyContact>();
        public List<SOSAlert> RecentAlerts { get; set; } = new List<SOSAlert>();
        public Journey? ActiveJourney { get; set; }
    }
}
