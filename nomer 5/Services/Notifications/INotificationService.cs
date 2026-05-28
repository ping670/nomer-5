namespace nomer_5.Services.Notifications;

public interface INotificationService
{
    Task PublishAsync(string eventName, object payload, CancellationToken cancellationToken = default);
}
