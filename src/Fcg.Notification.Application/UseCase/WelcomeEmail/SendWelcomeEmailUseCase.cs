using Fcg.Core.Abstractions.Interfaces;
using Fcg.Notification.Application.Common.Interfaces;
using Fcg.Notification.Application.Ports;
using Fcg.Notification.Domain.Entities;
using Fcg.Notification.Domain.Enum;
using Fcg.Notification.Domain.Repositories;
using Fcg.Notification.Domain.ValueObject;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Fcg.Notification.Application.UseCase.WelcomeEmail
{
    public class SendWelcomeEmailUseCase : ISendWelcomeEmailUseCase
    {
        private readonly IEmailService _emailService;
        private readonly IIdempotencyService _idempotencyService;
        private readonly INotificationRepository _notificationRepository;
        private readonly IUnitOfWork _unitOfWork;
        public SendWelcomeEmailUseCase(IEmailService emailService, IIdempotencyService idempotencyService,
            INotificationRepository notificationRepository, IUnitOfWork unitOfWork)
        {
            _emailService = emailService;
            _idempotencyService = idempotencyService;
            _notificationRepository = notificationRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task ExecuteAsync(SendWelcomeEmailCommand command, CancellationToken cancellationToken)
        {
            if (!await _idempotencyService.TryProcessAsync(command.EventId))
                return;

            try
            {
                var emailRecipient = EmailAddress.Create(command.Email);

                var notification = new NotificationMessage(emailRecipient, NotificationType.Welcome);

                _notificationRepository.Add(notification);  

                var (subject, body) = notification.GenerateWelcomeContent(command.UserName);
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

