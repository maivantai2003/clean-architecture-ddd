using Ai.Application.Abstractions.AI;
using Ai.Infrastructure.AI.OpenAI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;

namespace Ai.Infrastructure.Config
{
    public static class InfrastructureExtensions
    {
        public static IServiceCollection AddInfrastructureConfig(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddHttpClient<IChatCompletionService,
                OpenAIChatCompletionService>((provider, client) =>
                {
                    var configuration =
                        provider.GetRequiredService<IConfiguration>();

                    var options = configuration
                        .GetSection("OpenAI")
                        .Get<OpenAIOptions>()
                        ?? throw new InvalidOperationException(
                            "Thiếu cấu hình OpenAI.");

                    var apiKey = configuration["OpenAI:ApiKey"]
                        ?? throw new InvalidOperationException(
                            "Thiếu OpenAI API key.");

                    client.BaseAddress = new Uri(options.BaseUrl);
                    client.Timeout = TimeSpan.FromSeconds(90);

                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", apiKey);
                });
            services.AddHttpClient<IEmbeddingService,
                OpenAIEmbeddingService>((provider, client) =>
                {
                    var configuration =
                        provider.GetRequiredService<IConfiguration>();

                    var options = configuration
                        .GetSection("OpenAI")
                        .Get<OpenAIOptions>()
                        ?? throw new InvalidOperationException(
                            "Thiếu cấu hình OpenAI.");

                    var apiKey = configuration["OpenAI:ApiKey"]
                        ?? throw new InvalidOperationException(
                            "Thiếu OpenAI API key.");

                    client.BaseAddress = new Uri(options.BaseUrl);
                    client.Timeout = TimeSpan.FromSeconds(60);

                    client.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue(
                            "Bearer", apiKey);
                });
            return services;
        }
    }
}
