using Ai.Application.Abstractions.AI;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json;

namespace Ai.Infrastructure.AI.OpenAI
{
    public sealed class OpenAIChatCompletionService
    : IChatCompletionService
    {
        private readonly HttpClient _httpClient;
        private readonly OpenAIOptions _options;

        public OpenAIChatCompletionService(
            HttpClient httpClient,
            IOptions<OpenAIOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;
        }

        public async Task<ChatCompletionResponse> CompleteAsync(
            ChatCompletionRequest request,
            CancellationToken cancellationToken)
        {
            var messages = new List<object>();

            if (!string.IsNullOrWhiteSpace(request.Instructions))
            {
                messages.Add(new
                {
                    role = "system",
                    content = request.Instructions
                });
            }

            messages.AddRange(request.Messages.Select(message => (object)new
            {
                role = message.Role,
                content = message.Content
            }));

            var payload = new
            {
                model = _options.ChatModel,
                messages,
                temperature = 0.2
            };

            using var response = await _httpClient.PostAsJsonAsync(
                "chat/completions",
                payload,
                cancellationToken);

            var body = await response.Content.ReadAsStringAsync(
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"OpenAI request failed with status " +
                    $"{(int)response.StatusCode}: {body}",
                    null,
                    response.StatusCode);
            }

            using var document = JsonDocument.Parse(body);

            var root = document.RootElement;

            var content = root
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            if (string.IsNullOrWhiteSpace(content))
            {
                throw new InvalidOperationException(
                    "OpenAI trả về nội dung rỗng.");
            }

            var model = root.TryGetProperty("model", out var modelElement)
                ? modelElement.GetString()
                : null;

            int? inputTokens = null;
            int? outputTokens = null;

            if (root.TryGetProperty("usage", out var usage))
            {
                if (usage.TryGetProperty(
                        "prompt_tokens", out var promptTokens))
                    inputTokens = promptTokens.GetInt32();

                if (usage.TryGetProperty(
                        "completion_tokens", out var completionTokens))
                    outputTokens = completionTokens.GetInt32();
            }

            return new ChatCompletionResponse(
                content,
                model,
                inputTokens,
                outputTokens);
        }
    }
}
