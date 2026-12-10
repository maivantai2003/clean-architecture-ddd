using UserDevice.Domain.Entities;

namespace UserDevice.Application.Abstractions.Persistence
{
    public interface IDeviceOtpRepository
    {
        Task<DeviceOtp?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

        Task<DeviceOtp?> GetLatestByDeviceIdAsync(
            Guid userDeviceId,
            CancellationToken cancellationToken = default);

        Task AddAsync(
            DeviceOtp otp,
            CancellationToken cancellationToken = default);
        void Update(DeviceOtp otp);
    }
}
