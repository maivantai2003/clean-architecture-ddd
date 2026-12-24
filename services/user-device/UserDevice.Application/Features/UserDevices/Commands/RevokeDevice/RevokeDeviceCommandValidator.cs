using FluentValidation;

namespace UserDevice.Application.Features.UserDevices.Commands.RevokeDevice;

public sealed class RevokeDeviceCommandValidator : AbstractValidator<RevokeDeviceCommand>
{
    public RevokeDeviceCommandValidator()
    {
        RuleFor(command => command.UserId)
            .NotEmpty();

        RuleFor(command => command.DeviceId)
            .NotEmpty();
    }
}
