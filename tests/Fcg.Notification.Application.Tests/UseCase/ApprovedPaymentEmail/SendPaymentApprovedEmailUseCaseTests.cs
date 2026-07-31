using Fcg.Core.Abstractions.Interfaces;
using Fcg.Notification.Application.Common.Interfaces;
using Fcg.Notification.Application.Ports;
using Fcg.Notification.Application.ReadModels;
using Fcg.Notification.Application.UseCase.ApprovedPaymentEmail;
using Fcg.Notification.Domain.Repositories;
using Fcg.Notification.Domain.ValueObject;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace Fcg.Notification.Application.Tests.UseCase.ApprovedPaymentEmail
{
    public class SendPaymentApprovedEmailUseCaseTests
    {
        private readonly Mock<IEmailService> _emailServiceMock;
        private readonly Mock<IIdempotencyService> _idempotencyServiceMock;
        private readonly Mock<IUserSnapshotRepository> _userSnaphotMock;
        private readonly SendPaymentApprovedEmailUseCase _useCase;
        private readonly Mock<ILogger<SendPaymentApprovedEmailUseCase>> _logger;
        private readonly Mock<INotificationRepository> _notificationRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private EmailAddress ObtemEmailValido() =>  EmailAddress.Create("alex@email.com");
        public SendPaymentApprovedEmailUseCaseTests()
        {
            _emailServiceMock = new Mock<IEmailService>();
            _idempotencyServiceMock = new Mock<IIdempotencyService>();
            _userSnaphotMock = new Mock<IUserSnapshotRepository>();
            _logger = new Mock<ILogger<SendPaymentApprovedEmailUseCase>>();
            _notificationRepositoryMock = new Mock<INotificationRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();  

            _useCase = new SendPaymentApprovedEmailUseCase(
                _emailServiceMock.Object,
                _idempotencyServiceMock.Object,
                _userSnaphotMock.Object,
                _logger.Object,
                _notificationRepositoryMock.Object,
                _unitOfWorkMock.Object
            );
        }

        [Fact]
        public async Task ExecuteAsync_NaoDeveEnviarEmail_QuandoJaProcessado()
        {
            // Arrange
            var command = new SendPaymentApprovedEmailCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),  DateTime.UtcNow);
            _idempotencyServiceMock.Setup(s => s.TryProcessAsync(command.EventId)).ReturnsAsync(false);

            // Act
            await _useCase.ExecuteAsync(command, CancellationToken.None);

            // Assert
            _emailServiceMock.Verify(e => e.SendEmailAsync(It.IsAny<EmailAddress>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
            _idempotencyServiceMock.Verify(s => s.TryProcessAsync(command.EventId), Times.Once);
            _idempotencyServiceMock.Verify(s => s.ReleaseAsync(command.EventId), Times.Never);
        }

        [Fact]
        public async Task ExecuteAsync_DeveEnviarEmailEMarcarComoProcessado_QuandoCaminhoFeliz()
        {
            // Arrange
            var command = new SendPaymentApprovedEmailCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow);
            _idempotencyServiceMock.Setup(s => s.TryProcessAsync(command.EventId)).ReturnsAsync(true);
            var emailValido = ObtemEmailValido().Address;
            
            var userProfile = new UserSnapShot(command.UsuarioId, "Alex", emailValido);
            _userSnaphotMock
                .Setup(s => s.GetByUserIdAsync(command.UsuarioId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(userProfile);

            // Act
            await _useCase.ExecuteAsync(command, CancellationToken.None);

            // Assert
            _emailServiceMock.Verify(e => e.SendEmailAsync(
                It.Is<EmailAddress>(addr => addr.Address == emailValido), 
                It.Is<string>(s => s.Contains(command.OrderId.ToString())), 
                It.IsAny<string>(), 
                It.IsAny<CancellationToken>()), Times.Once);
                
            _idempotencyServiceMock.Verify(s => s.TryProcessAsync(command.EventId), Times.Once);
            _idempotencyServiceMock.Verify(s => s.ReleaseAsync(command.EventId), Times.Never);
            _userSnaphotMock.Verify(s => s.GetByUserIdAsync(command.UsuarioId, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_DeveLancarExcecao_QuandoFalharNoEnvio()
        {
            // Arrange
            var command = new SendPaymentApprovedEmailCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),  DateTime.UtcNow);
            _idempotencyServiceMock.Setup(s => s.TryProcessAsync(command.EventId)).ReturnsAsync(true);
            var emailValido = ObtemEmailValido().Address;

            var userProfile = new UserSnapShot(command.UsuarioId, "Alex", emailValido);
            _userSnaphotMock
                .Setup(s => s.GetByUserIdAsync(command.UsuarioId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(userProfile);
            
            _emailServiceMock.Setup(e => e.SendEmailAsync(It.IsAny<EmailAddress>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("SMTP Timeout"));

            // Act
            Func<Task> act = async () => await _useCase.ExecuteAsync(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>().WithMessage("SMTP Timeout");
            _idempotencyServiceMock.Verify(s => s.TryProcessAsync(command.EventId), Times.Once);
            _idempotencyServiceMock.Verify(s => s.ReleaseAsync(command.EventId), Times.Once);
            _userSnaphotMock.Verify(s => s.GetByUserIdAsync(command.UsuarioId, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
