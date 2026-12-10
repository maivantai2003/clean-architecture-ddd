using MediatR;
using UserDevice.Application.DTOs;

namespace UserDevice.Application.Features.UserDevices.Commands.UpdateDevice
{
    public record UpdateDeviceCommand(Guid UserId,string DeviceId,
    string? Location,string? IpAddress,string? FirebaseToken) : IRequest<Result>;
}
