using UserDevice.Application.Abstractions.Security;

namespace UserDevice.Infrastructure.Persistence.Security;

internal sealed class UnconfiguredDeviceOtpNotifier : IDeviceOtpNotifier
{
    public Task SendAsync(
        Guid userId,
        string otp,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        throw new InvalidOperationException(
            "No device OTP delivery provider is configured.");
    }
}
