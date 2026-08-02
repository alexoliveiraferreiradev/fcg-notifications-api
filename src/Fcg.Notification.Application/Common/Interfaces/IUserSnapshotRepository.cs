using Fcg.Notification.Application.ReadModels;

namespace Fcg.Notification.Application.Common.Interfaces
{
    public interface IUserSnapshotRepository
    {
        Task<UserSnapShot?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken); 
        void Add(UserSnapShot userSnapshot);
        void Update(UserSnapShot userSnapshot);
    }
}
