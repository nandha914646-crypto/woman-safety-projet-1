using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace woman_safety_projet.Hubs
{
    public class AlertHub : Hub
    {
        // Broadcasts an SOS alert to all connected users (particularly Police and Admin dashboards)
        public async Task SendSOSAlert(string alertId, string userName, string phone, double latitude, double longitude, string time)
        {
            await Clients.All.SendAsync("ReceiveSOSAlert", alertId, userName, phone, latitude, longitude, time);
        }

        // Resolves an SOS alert in real-time
        public async Task ResolveSOSAlert(string alertId, string resolvedBy)
        {
            await Clients.All.SendAsync("ReceiveResolveAlert", alertId, resolvedBy);
        }

        // Updates user coordinates on the map during active tracking
        public async Task UpdateTrackingLocation(string userId, double latitude, double longitude, double speed, string distanceRemaining, string eta)
        {
            await Clients.All.SendAsync("ReceiveTrackingUpdate", userId, latitude, longitude, speed, distanceRemaining, eta);
        }
    }
}
