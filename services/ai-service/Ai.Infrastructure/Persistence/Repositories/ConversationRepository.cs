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

    public async Task AddAsync(Conversation conversation,CancellationToken cancellationToken)
    {
        await _dbContext.Conversations.AddAsync(conversation,cancellationToken);
    }
}
