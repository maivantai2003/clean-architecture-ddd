using Ai.Domain.Common;

namespace Ai.Domain.Conversations.Events
{
    public sealed class ConversationCreatedDomainEvent : DomainEvent
    {
        public Guid ConversationId { get; }
        public Guid UserId { get; }

        public ConversationCreatedDomainEvent(
            Guid conversationId,
            Guid userId,
            DateTimeOffset occurredOn) : base(occurredOn)
        {
            ConversationId = conversationId;
            UserId = userId;
        }
    }
}
