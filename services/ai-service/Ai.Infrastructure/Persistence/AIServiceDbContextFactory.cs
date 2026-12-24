using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Ai.Infrastructure.Persistence;

public sealed class AIServiceDbContextFactory
    : IDesignTimeDbContextFactory<AIServiceDbContext>
{
    public AIServiceDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__AiService");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Set ConnectionStrings__AiService before creating or applying AI service migrations.");
        }

        var options = new DbContextOptionsBuilder<AIServiceDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new AIServiceDbContext(options);
    }
}
