using MediatR;
using UserDevice.Application.Abstractions.Persistence;
using UserDevice.Application.DTOs;

namespace UserDevice.Application.Features.UserDevices.Queries.GetUserDevices
{
    public class GetUserDevicesQueryHandler : IRequestHandler<GetUserDevicesQuery, Result<IReadOnlyList<UserDeviceDto>>>
    {
        private readonly IUserDeviceRepository _repository;

        public GetUserDevicesQueryHandler(
            IUserDeviceRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<IReadOnlyList<UserDeviceDto>>> Handle(
            GetUserDevicesQuery request,
            CancellationToken cancellationToken)
        {
            var devices = await _repository.GetByUserIdAsync(
                request.UserId,
                cancellationToken);

            var result = devices.Select(x => new UserDeviceDto(
                x.Id,
                x.UserId,
                x.DeviceId,
                x.DeviceName,
                x.DeviceType,
                x.OperatingSystem,
                x.Browser,
                x.Location,
                x.IpAddress,
                x.IsTrusted,
                x.Status,
                x.LastLoginAt,
                x.CreatedAt
            )).ToList();

            return Result<IReadOnlyList<UserDeviceDto>>.Success(result);
        }
    }
}
