using MediatR;
using UserDevice.Application.DTOs;

namespace UserDevice.Application.Features.UserDevices.Queries.GetUserDevices
{
    public record GetUserDevicesQuery(Guid UserId) : IRequest<Result<IReadOnlyList<UserDeviceDto>>>;
}
