using Fcg.Notification.Application.Common.Interfaces;
using MediatR;

namespace Fcg.Notification.Application.UseCase.WelcomeEmail
{
    public record SendWelcomeEmailCommand(Guid EventId, Guid UserId, string Email, string UserName) : IRequest<Unit>, IIdempotentCommand;
}
