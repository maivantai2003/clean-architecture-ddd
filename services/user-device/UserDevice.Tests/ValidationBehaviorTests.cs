using FluentValidation;
using MediatR;
using UserDevice.Application.Abstractions.Behavior;
using UserDevice.Application.DTOs;
using UserDevice.Application.Features.UserDevices.Commands.RegisterDevice;
using UserDevice.Domain.Enums;

namespace UserDevice.Tests;

public sealed class ValidationBehaviorTests
{
    [Fact]
    public async Task InvalidRegisterCommandDoesNotCallHandler()
    {
        var validator = new RegisterDeviceCommandValidator();
        var behavior = new ValidationBehavior<RegisterDeviceCommand, Result<Guid>>(
            new[] { validator });
        var handlerCalled = false;
        RequestHandlerDelegate<Result<Guid>> next = _ =>
        {
            handlerCalled = true;
            return Task.FromResult(Result<Guid>.Success(Guid.NewGuid()));
        };
        var command = new RegisterDeviceCommand(
            Guid.Empty,
            "  ",
            " ",
            DeviceType.Unknown,
            null,
            null,
            null,
            null,
            null);

        await Assert.ThrowsAsync<ValidationException>(
            () => behavior.Handle(command, next, CancellationToken.None));

        Assert.False(handlerCalled);
    }

    [Fact]
    public void RegisterValidatorRejectsFieldsThatExceedStorageLimits()
    {
        var validator = new RegisterDeviceCommandValidator();
        var command = new RegisterDeviceCommand(
            Guid.NewGuid(),
            new string('d', 201),
            new string('n', 151),
            DeviceType.Mobile,
            null,
            null,
            null,
            null,
            null);

        var result = validator.Validate(command);

        Assert.Contains(result.Errors, error => error.PropertyName == nameof(command.DeviceId));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(command.DeviceName));
    }
}
