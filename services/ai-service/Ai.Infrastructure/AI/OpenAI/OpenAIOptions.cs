namespace Ai.Infrastructure.AI.OpenAI
{
    public sealed class OpenAIOptions
    {
        public string BaseUrl { get; set; } =
            "https://api.openai.com/v1/";

        public string ApiKey { get; set; } = string.Empty;

        public string ChatModel { get; set; } = "gpt-4o-mini";

        public string EmbeddingModel { get; set; } = "text-embedding-3-small";
    }
}
