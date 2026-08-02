using Fcg.Notification.Domain.Entities;

namespace Fcg.Notification.Application.Common.Interfaces
{
    public interface IUserSnapshotRepository
    {
        Task<UserSnapshot?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken); 
        void Add(UserSnapshot userSnapshot);
        void Update(UserSnapshot userSnapshot);
    }
}
