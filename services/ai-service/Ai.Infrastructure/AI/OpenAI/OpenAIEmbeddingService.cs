using Ai.Application.Abstractions.AI;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json;

namespace Ai.Infrastructure.AI.OpenAI
{
    public sealed class OpenAIEmbeddingService : IEmbeddingService
    {
        private readonly HttpClient _httpClient;
        private readonly OpenAIOptions _options;

        public OpenAIEmbeddingService(
            HttpClient httpClient,
            IOptions<OpenAIOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;
        }

        public async Task<IReadOnlyList<float[]>> CreateEmbeddingsAsync(
            IReadOnlyList<string> texts,
            CancellationToken cancellationToken)
        {
            if (texts.Count == 0)
                return Array.Empty<float[]>();

            if (texts.Any(string.IsNullOrWhiteSpace))
                throw new ArgumentException(
                    "Danh sách không được chứa văn bản rỗng.",
                    nameof(texts));

            var payload = new
            {
                model = _options.EmbeddingModel,
                input = texts
            };

            using var response = await _httpClient.PostAsJsonAsync(
                "embeddings",
                payload,
                cancellationToken);

            var body = await response.Content.ReadAsStringAsync(
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Embedding request failed with status " +
                    $"{(int)response.StatusCode}: {body}",
                    null,
                    response.StatusCode);
            }

            using var document = JsonDocument.Parse(body);

            var data = document.RootElement
                .GetProperty("data")
                .EnumerateArray()
                .Select(item => new
                {
                    Index = item.GetProperty("index").GetInt32(),
                    Vector = item.GetProperty("embedding")
                        .EnumerateArray()
                        .Select(x => x.GetSingle())
                        .ToArray()
                })
                .OrderBy(x => x.Index)
                .ToList();

            if (data.Count != texts.Count)
            {
                throw new InvalidOperationException(
                    "Số lượng embedding không khớp đầu vào.");
            }

            return data.Select(x => x.Vector).ToList();
        }
    }
}
