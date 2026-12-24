using FluentValidation;

namespace UserDevice.Application.Features.DeviceOtps.Commands.VerifyDeviceOtp;

public sealed class VerifyDeviceOtpCommandValidator : AbstractValidator<VerifyDeviceOtpCommand>
{
    public VerifyDeviceOtpCommandValidator()
    {
        RuleFor(command => command.UserDeviceId)
            .NotEmpty();

        RuleFor(command => command.Code)
            .NotEmpty()
            .Length(6)
            .Matches("^[0-9]{6}$")
            .WithMessage("OTP must contain exactly six digits.");
    }
}
