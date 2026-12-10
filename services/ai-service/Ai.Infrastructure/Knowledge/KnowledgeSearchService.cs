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

            var results = await _vectorStore.SearchAsync(
                new VectorSearchRequest(
                    embeddings[0],
                    KnowledgeBaseId: null,
                    TenantId: request.TenantId,
                    TopK: request.TopK),
                cancellationToken);

            // Ví dụ này minh họa mapping kết quả.
            // Trong production phải áp dụng ACL của từng document
            // trong chính truy vấn tìm kiếm hoặc trước khi trả kết quả.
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
