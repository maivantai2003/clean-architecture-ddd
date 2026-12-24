using System.Text.Json;
using Ai.Application.Abstractions.Knowledge;
using Ai.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Ai.Infrastructure.Knowledge;

public sealed class SqlVectorStore(AIServiceDbContext dbContext) : IVectorStore
{
    private const int MaxCandidates = 5_000;

    public async Task UpsertAsync(
        IReadOnlyList<VectorRecord> records,
        CancellationToken cancellationToken)
    {
        foreach (var batch in records.Chunk(1_000))
        {
            var ids = batch.Select(record => record.Id).ToArray();
            var existing = await dbContext.Set<DocumentChunk>()
                .Where(chunk => ids.Contains(chunk.Id))
                .ToListAsync(cancellationToken);

            dbContext.RemoveRange(existing);
            await dbContext.AddRangeAsync(
                batch.Select(record => new DocumentChunk
                {
                    Id = record.Id,
                    DocumentId = record.DocumentId,
                    KnowledgeBaseId = record.KnowledgeBaseId,
                    OwnerId = record.OwnerId,
                    TenantId = record.TenantId,
                    Text = record.Text,
                    SourceName = record.SourceName,
                    EmbeddingJson = JsonSerializer.Serialize(record.Embedding)
                }),
                cancellationToken);
        }
    }

    public async Task<IReadOnlyList<VectorSearchResult>> SearchAsync(
        VectorSearchRequest request,
        CancellationToken cancellationToken)
    {
        var candidates = await dbContext.Set<DocumentChunk>()
            .AsNoTracking()
            .Where(chunk =>
                chunk.KnowledgeBaseId == request.KnowledgeBaseId &&
                chunk.OwnerId == request.OwnerId &&
                chunk.TenantId == request.TenantId)
            .Take(MaxCandidates + 1)
            .ToListAsync(cancellationToken);
        if (candidates.Count > MaxCandidates)
        {
            throw new InvalidOperationException(
                $"Knowledge base search currently supports at most {MaxCandidates} chunks.");
        }

        return candidates
            .Select(chunk => new VectorSearchResult(
                chunk.Id,
                chunk.DocumentId,
                chunk.Text,
                CosineSimilarity(
                    request.Embedding,
                    JsonSerializer.Deserialize<float[]>(chunk.EmbeddingJson)
                    ?? []),
                chunk.SourceName))
            .Where(result => result.Score > 0)
            .OrderByDescending(result => result.Score)
            .Take(request.TopK)
            .ToList();
    }

    public async Task DeleteByDocumentAsync(
        Guid documentId,
        CancellationToken cancellationToken)
    {
        var chunks = await dbContext.Set<DocumentChunk>()
            .Where(chunk => chunk.DocumentId == documentId)
            .ToListAsync(cancellationToken);
        dbContext.RemoveRange(chunks);
    }

    private static double CosineSimilarity(
        IReadOnlyList<float> left,
        IReadOnlyList<float> right)
    {
        if (left.Count == 0 || left.Count != right.Count)
        {
            return 0;
        }

        double dot = 0;
        double leftMagnitude = 0;
        double rightMagnitude = 0;
        for (var index = 0; index < left.Count; index++)
        {
            dot += left[index] * right[index];
            leftMagnitude += left[index] * left[index];
            rightMagnitude += right[index] * right[index];
        }

        return leftMagnitude == 0 || rightMagnitude == 0
            ? 0
            : dot / (Math.Sqrt(leftMagnitude) * Math.Sqrt(rightMagnitude));
    }
}
