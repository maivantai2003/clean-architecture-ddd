namespace Ai.Application.Abstractions.Knowledge
{
    public sealed record VectorRecord(
    string Id,
    Guid DocumentId,
    Guid KnowledgeBaseId,
    Guid OwnerId,
    Guid? TenantId,
    string Text,
    string SourceName,
    float[] Embedding);

    public sealed record VectorSearchRequest(
        float[] Embedding,
        Guid KnowledgeBaseId,
        Guid OwnerId,
        Guid? TenantId,
        int TopK);

    public sealed record VectorSearchResult(
        string Id,
        Guid DocumentId,
        string Text,
        double Score,
        string? SourceName);

    public interface IVectorStore
    {
        Task UpsertAsync(
            IReadOnlyList<VectorRecord> records,
            CancellationToken cancellationToken);

        Task<IReadOnlyList<VectorSearchResult>> SearchAsync(
            VectorSearchRequest request,
            CancellationToken cancellationToken);

        Task DeleteByDocumentAsync(
            Guid documentId,
            CancellationToken cancellationToken);
    }
}
