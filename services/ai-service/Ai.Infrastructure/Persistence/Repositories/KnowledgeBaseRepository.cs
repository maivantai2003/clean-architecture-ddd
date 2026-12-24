using Ai.Application.Abstractions.Persistence;
using Ai.Domain.KnowledgeBases;
using Microsoft.EntityFrameworkCore;

namespace Ai.Infrastructure.Persistence.Repositories;

public sealed class KnowledgeBaseRepository(AIServiceDbContext dbContext)
    : IKnowledgeBaseRepository
{
    public Task<KnowledgeBase?> GetByIdAsync(
        Guid knowledgeBaseId,
        CancellationToken cancellationToken)
    {
        return dbContext.KnowledgeBases
            .SingleOrDefaultAsync(
                knowledgeBase => knowledgeBase.Id == knowledgeBaseId,
                cancellationToken);
    }

    public Task<KnowledgeBase?> GetByOwnerAsync(
        Guid knowledgeBaseId,
        Guid ownerId,
        Guid? tenantId,
        CancellationToken cancellationToken)
    {
        return dbContext.KnowledgeBases.SingleOrDefaultAsync(
            item => item.Id == knowledgeBaseId &&
                    item.OwnerId == ownerId &&
                    item.TenantId == tenantId,
            cancellationToken);
    }

    public async Task AddAsync(
        KnowledgeBase knowledgeBase,
        CancellationToken cancellationToken)
    {
        await dbContext.KnowledgeBases.AddAsync(
            knowledgeBase,
            cancellationToken);
    }
}
