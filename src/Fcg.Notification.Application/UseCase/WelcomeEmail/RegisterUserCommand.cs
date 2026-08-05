using Fcg.Notification.Application.Common.Interfaces;
using MediatR;

namespace Fcg.Notification.Application.UseCase.WelcomeEmail
{
    public record RegisterUserCommand(Guid EventId, Guid UserId, string UserName, string Email, DateTime occurredAt) : IRequest, IIdempotentCommand;
}
