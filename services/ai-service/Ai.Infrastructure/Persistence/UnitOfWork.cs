using Ai.Application.Abstractions.Persistence;

namespace Ai.Infrastructure.Persistence;

public sealed class UnitOfWork(AIServiceDbContext context) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
