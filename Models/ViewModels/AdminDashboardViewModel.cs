using System.Collections.Generic;

namespace woman_safety_projet.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalAlerts { get; set; }
        public int ActiveEmergencies { get; set; }
        public int ResolvedAlerts { get; set; }
        public List<HotspotDataPoint> Hotspots { get; set; } = new List<HotspotDataPoint>();
        public List<MonthlyReportPoint> MonthlyReport { get; set; } = new List<MonthlyReportPoint>();
    }

    public class HotspotDataPoint
    {
        public string LocationName { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public int DangerLevel { get; set; } // 1-10 scale
        public int AlertCount { get; set; }
    }

    public class MonthlyReportPoint
    {
        public string Month { get; set; } = string.Empty;
        public int TotalAlerts { get; set; }
        public int ResolvedAlerts { get; set; }
    }
}
