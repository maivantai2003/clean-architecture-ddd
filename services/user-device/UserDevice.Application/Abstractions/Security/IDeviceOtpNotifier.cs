namespace UserDevice.Application.Abstractions.Security
{
    public interface IDeviceOtpNotifier
    {
        Task SendAsync(
            Guid userId,
            string otp,
            CancellationToken cancellationToken);
    }
}
