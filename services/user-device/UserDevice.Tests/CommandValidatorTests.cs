using UserDevice.Application.Features.DeviceOtps.Commands.VerifyDeviceOtp;
using UserDevice.Application.Features.UserDevices.Commands.UpdateDevice;

namespace UserDevice.Tests;

public sealed class CommandValidatorTests
{
    [Fact]
    public void UpdateValidatorRejectsValuesLongerThanDatabaseColumns()
    {
        var validator = new UpdateDeviceCommandValidator();
        var command = new UpdateDeviceCommand(
            Guid.NewGuid(),
            "device-1",
            new string('l', 256),
            new string('1', 46),
            new string('t', 501));

        var result = validator.Validate(command);

        Assert.Equal(3, result.Errors.Count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("12345")]
    [InlineData("12345x")]
    public void VerifyOtpValidatorRejectsMalformedCodes(string code)
    {
        var validator = new VerifyDeviceOtpCommandValidator();

        var result = validator.Validate(
            new VerifyDeviceOtpCommand(Guid.NewGuid(), code));

        Assert.False(result.IsValid);
    }
}
