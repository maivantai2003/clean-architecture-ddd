using MediatR;
using UserDevice.Application.Abstractions.Persistence;
using UserDevice.Application.DTOs;

namespace UserDevice.Application.Features.UserDevices.Commands.RegisterDevice
{
    public class RegisterDeviceCommandHandler(IUserDeviceRepository _deviceRepository, IUnitOfWork _unitOfWork
        ,TimeProvider _timeProvider) : IRequestHandler<RegisterDeviceCommand, Result<Guid>>
    {
        public async Task<Result<Guid>> Handle(RegisterDeviceCommand request,
        CancellationToken cancellationToken)
        {
            var existingDevice =await _deviceRepository.GetByUserAndDeviceIdAsync(request.UserId,
                    request.DeviceId,
                    cancellationToken);

            if (existingDevice is not null)
                return Result<Guid>.Failure("Device already exists.");

            var now = _timeProvider.GetUtcNow().UtcDateTime;

            var device = UserDevice.Domain.Entities.UserDevice.Create(
                request.UserId,
                request.DeviceId,
                request.DeviceName,
                request.DeviceType,
                request.OperatingSystem,
                request.Browser,
                request.Location,
                request.IpAddress,
                request.FirebaseToken,
                now);

            await _deviceRepository.AddAsync(
                device,
                cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(device.Id);
        }
    }
}
