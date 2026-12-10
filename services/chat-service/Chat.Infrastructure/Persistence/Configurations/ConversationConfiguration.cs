using Chat.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chat.Infrastructure.Persistence.Configurations
{
    public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
    {
        public void Configure(EntityTypeBuilder<Conversation> builder)
        {
            builder.ToTable("conversations");
            builder.HasKey(c => c.ChatId);
            builder.Property(c => c.ChatId).ValueGeneratedNever();
            builder.Property(c => c.Type).HasConversion<string>().HasMaxLength(50).IsRequired();
            builder.Property(c => c.CreatedAt).IsRequired();
            var participantsComparer = new ValueComparer<List<Guid>>(
                (a, b) => a!.SequenceEqual(b!),
                v => v.Aggregate(0, (hash, g) => HashCode.Combine(hash, g.GetHashCode())),
                v => v.ToList());

            builder.Property(c => c.ParticipantIds).HasColumnName("participant_ids").IsRequired()
                   .Metadata.SetValueComparer(participantsComparer);
            builder.HasMany(c => c.Messages).WithOne().HasForeignKey(c=>c.ConversationId).OnDelete(DeleteBehavior.Cascade);
            builder.Navigation(c => c.Messages).UsePropertyAccessMode(PropertyAccessMode.Property);
        }
    }
}
