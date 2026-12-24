using Ai.Domain.Conversations;
using Ai.Domain.Common;
using Ai.Domain.Documents;
using Ai.Domain.KnowledgeBases;
using Ai.Domain.Messages;
using Microsoft.EntityFrameworkCore;

namespace Ai.Infrastructure.Persistence;

public sealed class AIServiceDbContext(DbContextOptions<AIServiceDbContext> options)
    : DbContext(options)
{
    public DbSet<Conversation> Conversations => Set<Conversation>();

    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

    public DbSet<KnowledgeBase> KnowledgeBases => Set<KnowledgeBase>();

    public DbSet<Document> Documents => Set<Document>();
    public DbSet<DocumentChunk> DocumentChunks => Set<DocumentChunk>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Ignore<DomainEvent>();
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AIServiceDbContext).Assembly);
    }
}
