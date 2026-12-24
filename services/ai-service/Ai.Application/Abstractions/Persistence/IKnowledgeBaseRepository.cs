using Ai.Domain.KnowledgeBases;
namespace Ai.Application.Abstractions.Persistence
{
    public interface IKnowledgeBaseRepository
    {
        Task<KnowledgeBase?> GetByIdAsync(
            Guid knowledgeBaseId,
            CancellationToken cancellationToken);

        Task<KnowledgeBase?> GetByOwnerAsync(
            Guid knowledgeBaseId,
            Guid ownerId,
            Guid? tenantId,
            CancellationToken cancellationToken);

        Task AddAsync(
            KnowledgeBase knowledgeBase,
            CancellationToken cancellationToken);
    }
}
