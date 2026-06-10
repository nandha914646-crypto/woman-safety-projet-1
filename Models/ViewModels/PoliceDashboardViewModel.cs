using System.Collections.Generic;

namespace woman_safety_projet.Models.ViewModels
{
    public class PoliceDashboardViewModel
    {
        public List<SOSAlert> ActiveAlerts { get; set; } = new List<SOSAlert>();
        public List<PoliceStation> NearStations { get; set; } = new List<PoliceStation>();
        public int ActiveAlertsCount { get; set; }
        public int ResolvedAlertsCount { get; set; }
    }
}
