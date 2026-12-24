using Ai.Application.Abstractions.AI;
using Ai.Application.Abstractions.Knowledge;

namespace Ai.Infrastructure.Knowledge
{
    public sealed class KnowledgeSearchService
    : IKnowledgeSearchService
    {
        private readonly IEmbeddingService _embeddingService;
        private readonly IVectorStore _vectorStore;

        public KnowledgeSearchService(
            IEmbeddingService embeddingService,
            IVectorStore vectorStore)
        {
            _embeddingService = embeddingService;
            _vectorStore = vectorStore;
        }

        public async Task<IReadOnlyList<RetrievedChunk>> SearchAsync(
            KnowledgeSearchRequest request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Query))
                return Array.Empty<RetrievedChunk>();

            if (request.TopK is < 1 or > 20)
                throw new ArgumentOutOfRangeException(
                    nameof(request.TopK));

            var embeddings =
                await _embeddingService.CreateEmbeddingsAsync(
                    [request.Query],
                    cancellationToken);
            if (embeddings.Count != 1)
            {
                throw new InvalidOperationException(
                    "Embedding provider returned an unexpected result count.");
            }

            var results = await _vectorStore.SearchAsync(
                new VectorSearchRequest(
                    embeddings[0],
                    KnowledgeBaseId: request.KnowledgeBaseId,
                    OwnerId: request.UserId,
                    TenantId: request.TenantId,
                    TopK: request.TopK),
                cancellationToken);

            return results
                .Select(x => new RetrievedChunk(
                    x.DocumentId,
                    x.Text,
                    x.Score,
                    x.SourceName))
                .ToList();
        }
    }
}
