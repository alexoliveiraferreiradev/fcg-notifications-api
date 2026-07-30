using Fcg.Notification.Domain.ValueObject;

namespace Fcg.Notification.Application.ReadModels
{
    public class UserSnapShot
    {
        public Guid UserId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public DateTime LastSyncedAt { get; private set; }

        public static UserSnapShot Register(Guid userId, string name, string email, DateTime occurredAt)
            => new() { UserId = userId,Name = name, Email = email, LastSyncedAt = occurredAt };

        public void ApplyChanges(string newName, DateTime occurredAt)
        {
            if (occurredAt < LastSyncedAt) return;
            Name = newName;
            LastSyncedAt = occurredAt;  
        }

    }
}
