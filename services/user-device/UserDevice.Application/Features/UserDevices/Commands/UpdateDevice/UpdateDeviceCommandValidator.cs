using FluentValidation;

namespace UserDevice.Application.Features.UserDevices.Commands.UpdateDevice;

public sealed class UpdateDeviceCommandValidator : AbstractValidator<UpdateDeviceCommand>
{
    public UpdateDeviceCommandValidator()
    {
        RuleFor(command => command.UserId)
            .NotEmpty();

        RuleFor(command => command.DeviceId)
            .Must(value => !string.IsNullOrWhiteSpace(value))
            .WithMessage("Device ID is required.")
            .MaximumLength(200);

        RuleFor(command => command.Location)
            .MaximumLength(255);

        RuleFor(command => command.IpAddress)
            .MaximumLength(45);

        RuleFor(command => command.FirebaseToken)
            .MaximumLength(500);
    }
}
