using EventHub.BLL.Services.Interfaces;
using EventHub.DAL.Repositories.Interfaces;
using EventHub.Domain.Entities;

namespace EventHub.BLL.Services.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRealtimeNotifier _notifier;

        public NotificationService(IUnitOfWork unitOfWork, IRealtimeNotifier notifier)
        {
            _unitOfWork = unitOfWork;
            _notifier   = notifier;
        }

        public Task<IEnumerable<Notification>> GetByUserAsync(string userId, CancellationToken cancellationToken = default) =>
            _unitOfWork.Notifications.GetByUserAsync(userId);

        public async Task<Notification> SendAsync(Notification notification, CancellationToken cancellationToken = default)
        {
            await _unitOfWork.Notifications.AddAsync(notification);
            await _unitOfWork.SaveChangesAsync();
            return notification;
        }

        public async Task MarkAsReadAsync(string id, CancellationToken cancellationToken = default)
        {
            var notification = await _unitOfWork.Notifications.GetByIdAsync(id);
            if (notification == null)
                throw new KeyNotFoundException("Notification not found.");

            notification.IsRead = true;
            _unitOfWork.Notifications.Update(notification);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task MarkAllAsReadAsync(string userId, CancellationToken cancellationToken = default)
        {
            var notifications = await _unitOfWork.Notifications.GetByUserAsync(userId);
            foreach (var n in notifications.Where(n => !n.IsRead))
            {
                n.IsRead = true;
                _unitOfWork.Notifications.Update(n);
            }
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(string id, CancellationToken cancellationToken = default)
        {
            var notification = await _unitOfWork.Notifications.GetByIdAsync(id);
            if (notification == null)
                throw new KeyNotFoundException("Notification not found.");

            _unitOfWork.Notifications.Remove(notification);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task SendRealTimeAsync(string userId, string title, string message, CancellationToken cancellationToken = default)
        {
            var notification = new Notification
            {
                Id      = Guid.NewGuid().ToString(),
                UserId  = userId,
                Title   = title,
                Message = message,
                IsRead  = false
            };

            await _unitOfWork.Notifications.AddAsync(notification);
            await _unitOfWork.SaveChangesAsync();

            await _notifier.SendAsync(userId, new
            {
                notification.Id,
                notification.Title,
                notification.Message,
                notification.IsRead,
                CreatedAt = DateTime.UtcNow
            }, cancellationToken);
        }
    }
}