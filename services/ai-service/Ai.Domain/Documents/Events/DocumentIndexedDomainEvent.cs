using Ai.Domain.Common;

namespace Ai.Domain.Documents.Events;

public sealed class DocumentIndexedDomainEvent : DomainEvent
{
    public Guid DocumentId { get; }
    public Guid KnowledgeBaseId { get; }

    public DocumentIndexedDomainEvent(
        Guid documentId,
        Guid knowledgeBaseId,
        DateTimeOffset occurredOn) : base(occurredOn)
    {
        DocumentId = documentId;
        KnowledgeBaseId = knowledgeBaseId;
    }
}
