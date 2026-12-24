using Ai.Domain.KnowledgeBases;
using Ai.Domain.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ai.Infrastructure.Persistence.Configurations;

public sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("Documents");

        builder.HasKey(x => x.Id);
        builder.Ignore(x => x.DomainEvents);

        builder.Property(x => x.KnowledgeBaseId).IsRequired();
        builder.Property(x => x.UploadedBy).IsRequired();

        builder.Property(x => x.FileName)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.ContentType)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.StorageKey)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(x => x.FileSizeBytes).IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.FailureCode)
            .HasMaxLength(100);

        builder.Property(x => x.RetryCount).IsRequired();
        builder.Property(x => x.UploadedAt).IsRequired();
        builder.Property(x => x.UpdatedAt).IsRequired();

        builder.HasIndex(x => new
        {
            x.KnowledgeBaseId,
            x.Status
        });

        builder.HasOne<KnowledgeBase>()
            .WithMany()
            .HasForeignKey(x => x.KnowledgeBaseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
