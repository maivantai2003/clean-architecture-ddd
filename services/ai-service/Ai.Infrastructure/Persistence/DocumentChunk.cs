namespace Ai.Infrastructure.Persistence;

public sealed class DocumentChunk
{
    public string Id { get; set; } = string.Empty;
    public Guid DocumentId { get; set; }
    public Guid KnowledgeBaseId { get; set; }
    public Guid OwnerId { get; set; }
    public Guid? TenantId { get; set; }
    public string Text { get; set; } = string.Empty;
    public string SourceName { get; set; } = string.Empty;
    public string EmbeddingJson { get; set; } = string.Empty;
}
