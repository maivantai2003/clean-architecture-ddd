using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserDevice.Application.DTOs;
using UserDevice.Domain.Enums;

namespace UserDevice.Application.Features.UserDevices.Commands.RegisterDevice
{
    public record RegisterDeviceCommand(
        Guid UserId,
        string DeviceId,
        string DeviceName,
        DeviceType DeviceType,
        string? OperatingSystem,
        string? Browser,
        string? Location,
        string? IpAddress,
        string? FirebaseToken
    ) : IRequest<Result<Guid>>;
}
