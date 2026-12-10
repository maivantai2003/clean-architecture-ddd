namespace UserDevice.Application.Abstractions.Persistence
{
    public interface IUserDeviceRepository
    {
        Task<UserDevice.Domain.Entities.UserDevice?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

        Task<UserDevice.Domain.Entities.UserDevice?> GetByUserAndDeviceIdAsync(
            Guid userId,
            string deviceId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<UserDevice.Domain.Entities.UserDevice>> GetByUserIdAsync(
            Guid userId,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(
            Guid userId,
            string deviceId,
            CancellationToken cancellationToken = default);

        Task AddAsync(
            UserDevice.Domain.Entities.UserDevice device,
            CancellationToken cancellationToken = default);

        void Update(UserDevice.Domain.Entities.UserDevice device);
    }
}
