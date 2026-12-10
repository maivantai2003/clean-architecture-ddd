using MediatR;
using UserDevice.Application.DTOs;

namespace UserDevice.Application.Features.DeviceOtps.Commands.VerifyDeviceOtp
{
    public record VerifyDeviceOtpCommand(Guid UserDeviceId,string Code) : IRequest<Result>;
}
