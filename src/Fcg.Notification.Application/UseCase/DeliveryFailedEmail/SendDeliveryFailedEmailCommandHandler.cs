using Fcg.Core.Abstractions.Common.Exceptions;
using Fcg.Core.Abstractions.Resources;
using Fcg.Notification.Application.Common.Interfaces;
using Fcg.Notification.Application.Ports;
using Fcg.Notification.Domain.Entities;
using Fcg.Notification.Domain.Enum;
using Fcg.Notification.Domain.ValueObject;
using MediatR;

namespace Fcg.Notification.Application.UseCase.DeliveryFailedEmail
{
    public class SendDeliveryFailedEmailCommandHandler : IRequestHandler<SendDeliveryFailedEmailCommand>
    {
        private readonly IEmailService _emailService;
        private readonly IUserSnapshotRepository _userSnapshotRepository;

        public SendDeliveryFailedEmailCommandHandler(IEmailService emailService,
            IUserSnapshotRepository userSnapshotRepository)
        {
            _emailService = emailService;
            _userSnapshotRepository = userSnapshotRepository;
        }

        public async Task Handle(SendDeliveryFailedEmailCommand command, CancellationToken cancellationToken)
        {
            var userProfile = await _userSnapshotRepository.GetByUserIdAsync(command.UserId, cancellationToken);
            if (userProfile == null) throw new DomainException(DomainMessages.UserNotFound);

            var emailRecipient = EmailAddress.Create(userProfile.Email);

            var notification = new NotificationMessage(emailRecipient, NotificationType.OrderConfirmation);

            var (subject, body) = notification.GenerateDeliveryFailedContent(command.OrderId, userProfile.Name);

            await _emailService.SendEmailAsync(notification.Recipient, subject, body, cancellationToken);


        }
    }
}
