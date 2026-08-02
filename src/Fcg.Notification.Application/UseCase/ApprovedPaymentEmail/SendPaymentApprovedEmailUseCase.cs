using Fcg.Core.Abstractions.Common.Exceptions;
using Fcg.Core.Abstractions.Interfaces;
using Fcg.Core.Abstractions.Resources;
using Fcg.Notification.Application.Common.Interfaces;
using Fcg.Notification.Application.Ports;
using Fcg.Notification.Domain.Entities;
using Fcg.Notification.Domain.Enum;
using Fcg.Notification.Domain.Repositories;
using Fcg.Notification.Domain.ValueObject;
using Microsoft.Extensions.Logging;

namespace Fcg.Notification.Application.UseCase.ApprovedPaymentEmail
{
    public class SendPaymentApprovedEmailUseCase : ISendPaymentApprovedEmailUseCase
    {
        private readonly IEmailService _emailService;
        private readonly IIdempotencyService _idempotencyService;
        private readonly IUserSnapshotRepository _userSnapshotRepository;
        private readonly ILogger<SendPaymentApprovedEmailUseCase> _logger;
        private readonly INotificationRepository _notificationRepository;
        private readonly IUnitOfWork _unitOfWork;

        public SendPaymentApprovedEmailUseCase(IEmailService emailService, IIdempotencyService idempotencyService,
             IUserSnapshotRepository userSnapshotRepository, ILogger<SendPaymentApprovedEmailUseCase> logger, INotificationRepository notificationRepository, IUnitOfWork unitOfWork)
        {
            _emailService = emailService;
            _idempotencyService = idempotencyService;
            _userSnapshotRepository = userSnapshotRepository;
            _logger = logger;
            _notificationRepository = notificationRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task ExecuteAsync(SendPaymentApprovedEmailCommand command, CancellationToken cancellationToken)
        {
            if (!await _idempotencyService.TryProcessAsync(command.EventId))
                return;

            try
            {
                var userProfile = await _userSnapshotRepository.GetByUserIdAsync(command.UsuarioId, cancellationToken);
                
                if(userProfile is null)
                {
                    _logger.LogWarning("[NotificationAPI] não foi encontrado para {UserId} ao processar pagamento aprovado do pedido {OrderId}", command.UsuarioId, command.OrderId);
                        throw new IntegrationEventProcessingException($"Usuário não encontrado {command.UsuarioId}.");
                }
                
                var emailRecipient = EmailAddress.Create(userProfile.Email);

                var notification = new NotificationMessage(emailRecipient, NotificationType.OrderConfirmation);
                
                _notificationRepository.Add(notification);  

                var (subject, body) = notification.GenerateOrderConfirmationContent(command.OrderId, userProfile.Name, command.CreatedAt);

                await _emailService.SendEmailAsync(notification.Recipient, subject, body, cancellationToken);

                notification.MarkAsSent();

                await _unitOfWork.CommitAsync();
            }
            catch
            {
                await _idempotencyService.ReleaseAsync(command.EventId);

                throw;
            }
        }
    }
}
