using Microsoft.EntityFrameworkCore;
using UserDevice.Domain.Entities;
using UserDevice.Domain.Enums;
using UserDevice.Infrastructure.Persistence;
using UserDeviceEntity = UserDevice.Domain.Entities.UserDevice;

namespace UserDevice.Tests;

public sealed class UnitOfWorkTests
{
    [Fact]
    public async Task SaveChangesPersistsTrackedDevice()
    {
        var options = new DbContextOptionsBuilder<UserDeviceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var context = new UserDeviceDbContext(options);
        using var unitOfWork = new UnitOfWork(context);
        var device = UserDeviceEntity.Create(
            Guid.NewGuid(),
            "device-1",
            "Test device",
            DeviceType.Mobile,
            null,
            null,
            null,
            null,
            null,
            DateTime.UtcNow);

        context.UserDevices.Add(device);

        var savedCount = await unitOfWork.SaveChangesAsync();

        Assert.Equal(1, savedCount);
        Assert.Equal(device.Id, await context.UserDevices.Select(x => x.Id).SingleAsync());
    }
}
