using FluentValidation;

namespace UserDevice.Application.Features.DeviceOtps.Commands.CreateDeviceOpt;

public sealed class CreateDeviceOtpCommandValidator : AbstractValidator<CreateDeviceOtpCommand>
{
    public CreateDeviceOtpCommandValidator()
    {
        RuleFor(command => command.UserDeviceId)
            .NotEmpty();
    }
}
