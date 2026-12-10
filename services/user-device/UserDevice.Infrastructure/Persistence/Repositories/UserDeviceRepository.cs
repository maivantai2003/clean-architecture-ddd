using Microsoft.EntityFrameworkCore;
using UserDevice.Application.Abstractions.Persistence;

namespace UserDevice.Infrastructure.Persistence.Repositories
{
    public class UserDeviceRepository : IUserDeviceRepository
    {
        private readonly UserDeviceDbContext _dbContext;
        public UserDeviceRepository(UserDeviceDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Domain.Entities.UserDevice?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
        {
            return await _dbContext.UserDevices
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);
        }

        public async Task<Domain.Entities.UserDevice?> GetByUserAndDeviceIdAsync(
            Guid userId,
            string deviceId,
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.UserDevices
                .FirstOrDefaultAsync(
                    x => x.UserId == userId &&
                         x.DeviceId == deviceId,
                    cancellationToken);
        }

        public async Task<IReadOnlyList<Domain.Entities.UserDevice>> GetByUserIdAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.UserDevices
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.LastLoginAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> ExistsAsync(
            Guid userId,
            string deviceId,
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.UserDevices
                .AnyAsync(
                    x => x.UserId == userId &&
                         x.DeviceId == deviceId,
                    cancellationToken);
        }

        public async Task AddAsync(
            Domain.Entities.UserDevice device,
            CancellationToken cancellationToken = default)
        {
            await _dbContext.UserDevices.AddAsync(
                device,
                cancellationToken);
        }

        public void Update(Domain.Entities.UserDevice device)
        {
            _dbContext.UserDevices.Update(device);
        }
    }
}
