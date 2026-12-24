using Ai.Application.Abstractions.AI;
using Ai.Application.Abstractions.Documents;
using Ai.Application.Abstractions.Knowledge;
using Ai.Application.Abstractions.Persistence;
using Ai.Application.Abstractions.Storage;
using Ai.Infrastructure.AI.OpenAI;
using Ai.Infrastructure.DocumentProcessing;
using Ai.Infrastructure.Knowledge;
using Ai.Infrastructure.Persistence;
using Ai.Infrastructure.Persistence.Repositories;
using Ai.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;

namespace Ai.Infrastructure.Config
{
    public static class InfrastructureExtensions
    {
        public static IServiceCollection AddInfrastructureConfig(this IServiceCollection services,IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("AiService");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "ConnectionStrings:AiService is required.");
            }

            services.AddDbContext<AIServiceDbContext>(options =>
                options.UseSqlServer(connectionString));
            services.AddScoped<IConversationRepository, ConversationRepository>();
            services.AddScoped<IChatMessageRepository, ChatMessageRepository>();
            services.AddScoped<IKnowledgeBaseRepository, KnowledgeBaseRepository>();
            services.AddScoped<IDocumentRepository, DocumentRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IVectorStore, SqlVectorStore>();
            services.AddScoped<IKnowledgeSearchService, KnowledgeSearchService>();
            services.AddScoped<IDocumentTextExtractor, PdfTextExtractor>();
            services.AddScoped<ITextChunker, TextChunker>();
            services.Configure<CloudinaryOptions>(
                configuration.GetSection("Cloudinary"));
            services.AddHttpClient<IFileStorage, CloudinaryFileStorage>(client =>
            {
                client.Timeout = TimeSpan.FromMinutes(2);
            });

            services.AddOptions<OpenAIOptions>()
                .Bind(configuration.GetSection("OpenAI"))
                .Validate(options =>
                    Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out _) &&
                    !string.IsNullOrWhiteSpace(options.ApiKey) &&
                    !string.IsNullOrWhiteSpace(options.ChatModel) &&
                    !string.IsNullOrWhiteSpace(options.EmbeddingModel),
                    "OpenAI BaseUrl, ApiKey, ChatModel and EmbeddingModel are required.")
                .ValidateOnStart();

            services.AddHttpClient<IChatCompletionService,
                OpenAIChatCompletionService>((provider, client) =>
                {
                    var options = provider.GetRequiredService<
                        Microsoft.Extensions.Options.IOptions<OpenAIOptions>>().Value;
                    client.BaseAddress = new Uri(options.BaseUrl);
                    client.Timeout = TimeSpan.FromSeconds(90);
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", options.ApiKey);
                });
            services.AddHttpClient<IEmbeddingService,
                OpenAIEmbeddingService>((provider, client) =>
                {
                    var options = provider.GetRequiredService<
                        Microsoft.Extensions.Options.IOptions<OpenAIOptions>>().Value;
                    client.BaseAddress = new Uri(options.BaseUrl);
                    client.Timeout = TimeSpan.FromSeconds(60);
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", options.ApiKey);
                });
            return services;
        }
    }
}
