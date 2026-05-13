using EventHub.API.Hubs;
using EventHub.BLL.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace EventHub.API.Services
{
    public class SignalRNotifier : IRealtimeNotifier
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public SignalRNotifier(IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public Task SendAsync(string userId, object payload, CancellationToken cancellationToken = default) =>
            _hubContext.Clients
                .Group($"user-{userId}")
                .SendAsync("ReceiveNotification", payload, cancellationToken);
    }
}