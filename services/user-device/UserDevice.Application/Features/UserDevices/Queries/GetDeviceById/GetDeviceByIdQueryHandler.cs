using MediatR;
using UserDevice.Application.Abstractions.Persistence;
using UserDevice.Application.DTOs;

namespace UserDevice.Application.Features.UserDevices.Queries.GetDeviceById
{
    public class GetDeviceByIdQueryHandler: IRequestHandler<GetDeviceByIdQuery,Result<UserDeviceDto>>
    {
        private readonly IUserDeviceRepository _repository;

        public GetDeviceByIdQueryHandler(
            IUserDeviceRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<UserDeviceDto>> Handle(
            GetDeviceByIdQuery request,
            CancellationToken cancellationToken)
        {
            var device = await _repository.GetByIdAsync(
                request.DeviceId,
                cancellationToken);

            if (device is null || device.UserId != request.UserId)
                return Result<UserDeviceDto>.Failure("Device not found.");

            var result = new UserDeviceDto(
                device.Id,
                device.UserId,
                device.DeviceId,
                device.DeviceName,
                device.DeviceType,
                device.OperatingSystem,
                device.Browser,
                device.Location,
                device.IpAddress,
                device.IsTrusted,
                device.Status,
                device.LastLoginAt,
                device.CreatedAt
            );

            return Result<UserDeviceDto>.Success(result);
        }
    }
}
