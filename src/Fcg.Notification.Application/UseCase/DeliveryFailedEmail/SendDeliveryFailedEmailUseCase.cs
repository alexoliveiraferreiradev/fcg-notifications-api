using Fcg.Core.Abstractions.Common.Exceptions;
using Fcg.Core.Abstractions.Resources;
using Fcg.Notification.Application.Common.Interfaces;
using Fcg.Notification.Application.Ports;
using Fcg.Notification.Domain.Entities;
using Fcg.Notification.Domain.Enum;
using Fcg.Notification.Domain.ValueObject;

namespace Fcg.Notification.Application.UseCase.DeliveryFailedEmail
{
    public class SendDeliveryFailedEmailUseCase : ISendDeliveryFailedEmailUseCase
    {
        private readonly IEmailService _emailService;
        private readonly IIdempotencyService _idempotencyService;
        private readonly IUserSnapshotRepository _userSnapshotRepository;

        public SendDeliveryFailedEmailUseCase(IEmailService emailService, IIdempotencyService idempotencyService,
            IUserSnapshotRepository userSnapshotRepository)
        {
            _emailService = emailService;
            _idempotencyService = idempotencyService;            
            _userSnapshotRepository = userSnapshotRepository;
        }

        public async Task ExecuteAsync(SendDeliveryFailedEmailCommand command, CancellationToken cancellationToken)
        {
            if (!await _idempotencyService.TryProcessAsync(command.EventId))
                return;

            try
            {
                var userProfile = await _userSnapshotRepository.GetByUserIdAsync(command.UserId, cancellationToken);
                if (userProfile == null)  throw new DomainException(DomainMessages.UserNotFound);
                
                var emailRecipient = EmailAddress.Create(userProfile.Email);

                var notification = new NotificationMessage(emailRecipient, NotificationType.OrderConfirmation);

                var (subject, body) = notification.GenerateDeliveryFailedContent(command.OrderId, userProfile.Name);

                await _emailService.SendEmailAsync(notification.Recipient, subject, body, cancellationToken);

            }
            catch
            {
                await _idempotencyService.ReleaseAsync(command.EventId);

                throw;
            }
        }
    }
}
