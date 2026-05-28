using Microsoft.AspNetCore.SignalR;
using nomer_5.SignalR;

namespace nomer_5.Services.Notifications;

public sealed class SignalRNotificationService(IHubContext<ClinicHub> hubContext) : INotificationService
{
    public Task PublishAsync(string eventName, object payload, CancellationToken cancellationToken = default) =>
        hubContext.Clients.All.SendAsync(eventName, payload, cancellationToken);
}
