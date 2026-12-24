using Ai.Domain.Conversations;
namespace Ai.Application.Abstractions.Persistence
{
    public interface IConversationRepository
    {
        Task<Conversation?> GetByIdAsync(
            Guid conversationId,
            CancellationToken cancellationToken);

        Task<IReadOnlyList<Conversation>> GetByUserAsync(
            Guid userId,
            Guid? tenantId,
            int skip,
            int take,
            CancellationToken cancellationToken);

        Task AddAsync(
            Conversation conversation,
            CancellationToken cancellationToken);
    }
}
