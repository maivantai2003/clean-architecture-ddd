using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai.Infrastructure.AI.OpenAI
{
    public sealed class OpenAIOptions
    {
        public string BaseUrl { get; set; } =
            "https://api.openai.com/v1/";

        public string ChatModel { get; set; } = string.Empty;

        public string EmbeddingModel { get; set; } = string.Empty;
    }
}
