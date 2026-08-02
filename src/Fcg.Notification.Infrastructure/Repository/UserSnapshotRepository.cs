using Fcg.Notification.Application.Common.Interfaces;
using Fcg.Notification.Application.ReadModels;
using Fcg.Notification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Fcg.Notification.Infrastructure.Repository
{
    internal class UserSnapshotRepository : IUserSnapshotRepository
    {
        private readonly NotificationDbContext _context;

        public UserSnapshotRepository(NotificationDbContext context)
        {
            _context = context;
        }

        public void Add(UserSnapShot userSnapshot)
        {
            _context.UserSnapshots.Add(userSnapshot);
        }

        public async Task<UserSnapShot?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            return await _context.UserSnapshots
                 .FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);
        }

        public void Update(UserSnapShot userSnapshot)
        {
            _context.Update(userSnapshot);
        }
    }
}
