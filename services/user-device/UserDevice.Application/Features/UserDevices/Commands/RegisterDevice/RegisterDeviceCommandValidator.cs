using FluentValidation;
using UserDevice.Domain.Enums;

namespace UserDevice.Application.Features.UserDevices.Commands.RegisterDevice
{
    public sealed class RegisterDeviceCommandValidator : AbstractValidator<RegisterDeviceCommand>
    {
        public RegisterDeviceCommandValidator()
        {
            RuleFor(command => command.UserId)
                .NotEmpty();

            RuleFor(command => command.DeviceId)
                .Must(value => !string.IsNullOrWhiteSpace(value))
                .WithMessage("Device ID is required.")
                .MaximumLength(200);

            RuleFor(command => command.DeviceName)
                .Must(value => !string.IsNullOrWhiteSpace(value))
                .WithMessage("Device name is required.")
                .MaximumLength(150);

            RuleFor(command => command.DeviceType)
                .Must(deviceType => Enum.IsDefined(deviceType) && deviceType != DeviceType.Unknown)
                .WithMessage("A valid device type is required.");

            RuleFor(command => command.OperatingSystem)
                .MaximumLength(100);

            RuleFor(command => command.Browser)
                .MaximumLength(100);

            RuleFor(command => command.Location)
                .MaximumLength(255);

            RuleFor(command => command.IpAddress)
                .MaximumLength(45);

            RuleFor(command => command.FirebaseToken)
                .MaximumLength(500);
        }
    }
}
