using Microsoft.EntityFrameworkCore;
using UserDevice.Application.Abstractions.Persistence;
using UserDevice.Domain.Entities;

namespace UserDevice.Infrastructure.Persistence.Repositories
{
    internal class DeviceOtpRepository : IDeviceOtpRepository
    {
        private readonly UserDeviceDbContext _context;

        public DeviceOtpRepository(UserDeviceDbContext context)
        {
            _context = context;
        }

        public async Task<DeviceOtp?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
        {
            return await _context.DeviceOtps
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);
        }

        public async Task<DeviceOtp?> GetLatestByDeviceIdAsync(
            Guid userDeviceId,
            CancellationToken cancellationToken = default)
        {
            return await _context.DeviceOtps
                .Where(x => x.UserDeviceId == userDeviceId)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task AddAsync(
            DeviceOtp otp,
            CancellationToken cancellationToken = default)
        {
            await _context.DeviceOtps.AddAsync(
                otp,
                cancellationToken);
        }

        public void Update(DeviceOtp otp)
        {
            _context.DeviceOtps.Update(otp);
        }
    }
}
