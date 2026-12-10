using MediatR;
using UserDevice.Application.DTOs;

namespace UserDevice.Application.Features.DeviceOtps.Commands.CreateDeviceOpt
{
    public record CreateDeviceOtpCommand(Guid UserDeviceId) : IRequest<Result>;
}
