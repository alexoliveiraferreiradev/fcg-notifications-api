using Fcg.Core.SharedContracts.MessageContracts;
using Fcg.Notification.Application.Common.Interfaces;
using Fcg.Notification.Application.Features.Commands;
using Fcg.Notification.Application.UseCase.WelcomeEmail;
using MassTransit;
using MediatR;

namespace Fcg.Notification.Infrastructure.Consumers
{
    public class UserCreatedEventConsumer : IConsumer<UserCreatedEvent>
    {
        private readonly ISendWelcomeEmailUseCase _sendWelcomeEmailUseCase;
        private readonly ISender _sender;

        public UserCreatedEventConsumer(ISendWelcomeEmailUseCase sendWelcomeEmailUseCase, ISender sender)
        {
            _sendWelcomeEmailUseCase = sendWelcomeEmailUseCase;
            _sender = sender;
        }

        public async Task Consume(ConsumeContext<UserCreatedEvent> context)
        {
            var message = context.Message;

            var command = new SendWelcomeEmailCommand(
                EventId: message.EventId,
                UserId: message.UserId,
                Email: message.Email,
                UserName: message.Name);

            var registerCommand = new RegisterUserCommand(message.UserId,message.Name,message.Email,message.CreatedAt);
            
            await _sender.Send(registerCommand);    

            await _sendWelcomeEmailUseCase.ExecuteAsync(command,context.CancellationToken);   
        }
    }
}
