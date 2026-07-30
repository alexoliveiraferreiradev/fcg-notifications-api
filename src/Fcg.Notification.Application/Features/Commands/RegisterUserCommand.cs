using MediatR;

namespace Fcg.Notification.Application.Features.Commands
{
    internal record RegisterUserCommand(Guid UserId, string UserName, string Email, DateTime occurredAt): IRequest;
}
