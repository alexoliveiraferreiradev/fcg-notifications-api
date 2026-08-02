namespace Fcg.Notification.Application.Common.Interfaces
{
    public interface IIdempotentCommand
    {
        Guid EventId { get; }
    }
}
