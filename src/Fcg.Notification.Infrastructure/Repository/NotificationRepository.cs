using Fcg.Notification.Domain.Entities;
using Fcg.Notification.Domain.Repositories;
using Fcg.Notification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Fcg.Notification.Infrastructure.Repository
{
    internal class NotificationRepository : INotificationRepository
    {
        private readonly NotificationDbContext _context;

        public NotificationRepository(NotificationDbContext context)
        {
            _context = context;
        }

        public void Add(NotificationMessage notificationMessage)
        {
            _context.Notifications.Add(notificationMessage);
        }

        public async Task<NotificationMessage?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == id, cancellationToken);
        }
    }
}
