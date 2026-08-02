using Fcg.Core.Abstractions.Common.Exceptions;
using Fcg.Notification.Application.Common.Interfaces;
using Fcg.Notification.Application.Ports;
using Fcg.Notification.Domain.Enum;
using Fcg.Notification.Domain.ValueObject;
using Microsoft.Extensions.Logging;

namespace Fcg.Notification.Application.UseCase.RejectPaymentEmail
{
    public class SendPaymentRejectUseCase : ISendPaymentRejectUseCase
    {
        private readonly IEmailService _emailService;
        private readonly IIdempotencyService _idempotencyService;
        private readonly IUserProfileIntegrationService _userIntegrationService;
        private readonly IUserSnapshotRepository _userSnapshotRepository;
        private readonly ILogger<SendPaymentRejectUseCase> _logger;

        public SendPaymentRejectUseCase(IEmailService emailService, IIdempotencyService idempotencyService,
            IUserProfileIntegrationService userIntegrationService, IUserSnapshotRepository userSnapshotRepository, ILogger<SendPaymentRejectUseCase> logger)
        {
            _emailService = emailService;
            _idempotencyService = idempotencyService;
            _userIntegrationService = userIntegrationService;
            _userSnapshotRepository = userSnapshotRepository;
            _logger = logger;
        }

        public async Task ExecuteAsync(SendPaymentRejectCommand command, CancellationToken cancellationToken)
        {   
            if (!await _idempotencyService.TryProcessAsync(command.EventId))
                return;

            try
            {
                var userProfile = await _userSnapshotRepository.GetByUserIdAsync(command.UserId, cancellationToken);
                if(userProfile is null)
                {
                    _logger.LogWarning("[NotificationAPI] não foi encontrado para {UserId} ao processar pagamento rejeitado do pedido {OrderId}", command.UserId, command.OrderId);
                        throw new IntegrationEventProcessingException($"Usuário não encontrado {command.UserId}.");
                }
                
                var emailRecipient = EmailAddress.Create(userProfile.Email);


                var notification = new Domain.Entities.NotificationMessage(emailRecipient, NotificationType.OrderConfirmation);

                var (subject, body) = notification.GeneratePaymentRejectionContent(command.OrderId, userProfile.Name, command.Reason);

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
