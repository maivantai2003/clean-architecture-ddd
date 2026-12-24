using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace UserDevice.Infrastructure.Persistence;

public sealed class UserDeviceDbContextFactory
    : IDesignTimeDbContextFactory<UserDeviceDbContext>
{
    public UserDeviceDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable(
            "ConnectionStrings__DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                "Set ConnectionStrings__DefaultConnection before running Entity Framework tools.");

        var options = new DbContextOptionsBuilder<UserDeviceDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new UserDeviceDbContext(options);
    }
}
