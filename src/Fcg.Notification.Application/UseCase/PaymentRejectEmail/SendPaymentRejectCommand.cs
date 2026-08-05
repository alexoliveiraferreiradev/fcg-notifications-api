using Fcg.Notification.Application.Common.Interfaces;
using MediatR;

namespace Fcg.Notification.Application.UseCase.PaymentRejectEmail
{
    public record SendPaymentRejectCommand(Guid EventId, Guid OrderId, Guid UserId, string Reason) : IRequest,IIdempotentCommand;
}
