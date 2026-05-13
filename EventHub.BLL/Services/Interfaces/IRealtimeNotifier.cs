namespace EventHub.BLL.Services.Interfaces
{
    public interface IRealtimeNotifier
    {
        Task SendAsync(string userId, object payload, CancellationToken cancellationToken = default);
    }
}