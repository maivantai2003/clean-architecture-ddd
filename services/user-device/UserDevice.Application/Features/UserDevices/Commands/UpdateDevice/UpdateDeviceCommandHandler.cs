using MediatR;
using UserDevice.Application.Abstractions.Persistence;
using UserDevice.Application.DTOs;

namespace UserDevice.Application.Features.UserDevices.Commands.UpdateDevice
{
    public class UpdateDeviceCommandHandler
    : IRequestHandler<UpdateDeviceCommand, Result>
    {
        private readonly IUserDeviceRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public UpdateDeviceCommandHandler(
            IUserDeviceRepository repository,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }

        public async Task<Result> Handle(
            UpdateDeviceCommand request,
            CancellationToken cancellationToken)
        {
            var device = await _repository.GetByUserAndDeviceIdAsync(
                request.UserId,
                request.DeviceId,
                cancellationToken);

            if (device is null)
                return Result.Failure("Device not found.");

            device.UpdateLoginInfo(
                request.FirebaseToken,
                request.Location,
                request.IpAddress,
                _timeProvider.GetUtcNow().UtcDateTime);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
