using MediatR;
using UserDevice.Application.DTOs;

namespace UserDevice.Application.Features.UserDevices.Queries.GetDeviceById
{
    public record GetDeviceByIdQuery(Guid UserId,Guid DeviceId) : IRequest<Result<UserDeviceDto>>;
}
