using MediatR;
using UserDevice.Application.DTOs;

namespace UserDevice.Application.Features.UserDevices.Commands.RevokeDevice
{
    public record RevokeDeviceCommand(Guid UserId,Guid DeviceId) : IRequest<Result>;
}
