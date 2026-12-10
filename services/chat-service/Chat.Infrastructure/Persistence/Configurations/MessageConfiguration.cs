using Chat.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chat.Infrastructure.Persistence.Configurations
{
    public class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
            builder.ToTable("messages");
            builder.HasKey(m => m.MessageId);
            builder.Property(m=>m.MessageId).ValueGeneratedNever();
            builder.Property(m => m.SenderId).IsRequired();
            builder.Property(m => m.Content).IsRequired().HasMaxLength(4000);
            builder.Property(m => m.IsBot).IsRequired();
            builder.Property(m => m.SentAt).IsRequired();
            builder.Property<Guid>("ConversationId").IsRequired();
            builder.HasIndex("ConversationId", nameof(Message.SentAt));
        }
    }
}
