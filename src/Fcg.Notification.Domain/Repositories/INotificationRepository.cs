using Fcg.Notification.Domain.Entities;

namespace Fcg.Notification.Domain.Repositories
{
    public interface INotificationRepository
    {
        void Add(NotificationMessage notificationMessage);
        Task<NotificationMessage?> GetByIdAsync(Guid id, CancellationToken cancellationToken);  
    }
}
