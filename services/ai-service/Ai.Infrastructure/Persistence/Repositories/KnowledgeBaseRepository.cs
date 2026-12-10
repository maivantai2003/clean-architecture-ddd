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
}
