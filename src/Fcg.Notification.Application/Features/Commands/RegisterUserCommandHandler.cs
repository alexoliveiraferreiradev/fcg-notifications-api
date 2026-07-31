using Fcg.Core.Abstractions.Interfaces;
using Fcg.Notification.Application.Common.Interfaces;
using Fcg.Notification.Application.ReadModels;
using MediatR;

namespace Fcg.Notification.Application.Features.Commands
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand>
    {
        private readonly IUserSnapshotRepository _userSnapshotRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RegisterUserCommandHandler(IUserSnapshotRepository userSnapshotRepository, IUnitOfWork unitOfWork)
        {
            _userSnapshotRepository = userSnapshotRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var userSnapshot = new UserSnapShot(request.UserId, request.UserName,
                request.Email, request.occurredAt);
            _userSnapshotRepository.Add(userSnapshot);
            await _unitOfWork.CommitAsync();
        }
    }
}
