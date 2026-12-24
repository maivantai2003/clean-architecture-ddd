using Ai.Application.Abstractions.Persistence;
using Ai.Domain.Messages;
using Microsoft.EntityFrameworkCore;

namespace Ai.Infrastructure.Persistence.Repositories;

public sealed class ChatMessageRepository(AIServiceDbContext _dbContext): IChatMessageRepository
{
    public async Task AddAsync(
        ChatMessage message,
        CancellationToken cancellationToken)
    {
        await _dbContext.ChatMessages.AddAsync(
            message,
            cancellationToken);
    }

    public async Task<IReadOnlyList<ChatMessage>> GetRecentAsync(
        Guid conversationId,
        int limit,
        CancellationToken cancellationToken)
    {
        if (limit <= 0)
            throw new ArgumentOutOfRangeException(nameof(limit));

        var messages = await _dbContext.ChatMessages
            .AsNoTracking()
            .Where(x => x.ConversationId == conversationId)
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Take(limit)
            .ToListAsync(cancellationToken);

        messages.Reverse();

        return messages;
    }

    public async Task<IReadOnlyList<ChatMessage>> GetPageAsync(
        Guid conversationId,
        int skip,
        int take,
        CancellationToken cancellationToken)
    {
        return await _dbContext.ChatMessages
            .AsNoTracking()
            .Where(x => x.ConversationId == conversationId)
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }
}
