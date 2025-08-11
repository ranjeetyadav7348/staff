using System;
using System.Security.Claims;
using System.Threading.Tasks;
using LocationTrackingModule.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace LocationTrackingModule.Hubs
{
    public class LocationHub : Hub
    {
        private ILocationRepository _locationRepository;
        public LocationHub(ILocationRepository locationRepository)
        {
            _locationRepository = locationRepository;
        }

        public string TackerName(int UserId)
        {
            return "tracker" + UserId.ToString();
        }

        [Authorize]
        public async Task JoinTracker(int UserId)
        {
            var trackerName = TackerName(UserId);
            await Groups.AddToGroupAsync(Context.ConnectionId, trackerName);
            await Clients.Group(trackerName).SendAsync("JoinedTracker", UserId);
        }

        [Authorize]
        public async Task UpdateLocation(Location location)
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            location.UserId = userId;
            var trackerName = TackerName(userId);
            location = _locationRepository.Create(location);
            await Clients.OthersInGroup(trackerName).SendAsync("UpdatedLocation", location);
        }



        override
        public async Task OnConnectedAsync()
        {
            var claimsIdentity = Context.User.Identity as ClaimsIdentity;
            var userId = Int32.Parse(claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            await Clients.Caller.SendAsync("Connected", "Connected to location tracking hub.");
            //return base.OnConnectedAsync();
        }

        public Task OnDisconnectedAsync(bool stopCalled)
        {
            return base.OnDisconnectedAsync(new System.Exception());
        }
    }
}
