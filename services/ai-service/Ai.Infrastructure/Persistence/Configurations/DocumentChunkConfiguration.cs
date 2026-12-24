using Ai.Domain.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ai.Infrastructure.Persistence.Configurations;

public sealed class DocumentChunkConfiguration : IEntityTypeConfiguration<DocumentChunk>
{
    public void Configure(EntityTypeBuilder<DocumentChunk> builder)
    {
        builder.ToTable("DocumentChunks");
        builder.HasKey(chunk => chunk.Id);

        builder.Property(chunk => chunk.Id).HasMaxLength(80);
        builder.Property(chunk => chunk.Text).HasMaxLength(8_000).IsRequired();
        builder.Property(chunk => chunk.SourceName).HasMaxLength(255).IsRequired();
        builder.Property(chunk => chunk.EmbeddingJson).IsRequired();

        builder.HasIndex(chunk => new
        {
            chunk.KnowledgeBaseId,
            chunk.OwnerId,
            chunk.TenantId
        });

        builder.HasOne<Document>()
            .WithMany()
            .HasForeignKey(chunk => chunk.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
