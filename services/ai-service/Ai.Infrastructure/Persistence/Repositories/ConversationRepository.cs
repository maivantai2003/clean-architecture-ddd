using Ai.Application.Abstractions.Persistence;
using Ai.Domain.Conversations;
using Microsoft.EntityFrameworkCore;

namespace Ai.Infrastructure.Persistence.Repositories;

public sealed class ConversationRepository(AIServiceDbContext _dbContext): IConversationRepository
{
    public Task<Conversation?> GetByIdAsync(Guid conversationId,CancellationToken cancellationToken)
    {
        return _dbContext.Conversations.FirstOrDefaultAsync(x => x.Id == conversationId,cancellationToken);
    }

    public async Task<IReadOnlyList<Conversation>> GetByUserAsync(
        Guid userId,
        Guid? tenantId,
        int skip,
        int take,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Conversations
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.TenantId == tenantId)
            .OrderByDescending(x => x.UpdatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Conversation conversation,CancellationToken cancellationToken)
    {
        await _dbContext.Conversations.AddAsync(conversation,cancellationToken);
    }
}
