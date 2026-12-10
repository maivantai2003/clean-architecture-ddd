using MediatR;
using UserDevice.Application.Abstractions.Persistence;
using UserDevice.Application.DTOs;

namespace UserDevice.Application.Features.UserDevices.Commands.RevokeDevice
{
    public class RevokeDeviceCommandHandler
    : IRequestHandler<RevokeDeviceCommand, Result>
    {
        private readonly IUserDeviceRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public RevokeDeviceCommandHandler(
            IUserDeviceRepository repository,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }

        public async Task<Result> Handle(
            RevokeDeviceCommand request,
            CancellationToken cancellationToken)
        {
            var device = await _repository.GetByIdAsync(
                request.DeviceId,
                cancellationToken);

            if (device is null || device.UserId != request.UserId)
                return Result.Failure("Device not found.");

            device.Revoke(
                _timeProvider.GetUtcNow().UtcDateTime);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
