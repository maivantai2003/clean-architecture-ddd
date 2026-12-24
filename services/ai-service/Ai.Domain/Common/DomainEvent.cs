namespace Ai.Domain.Common
{
    public class DomainEvent
    {
        public DateTimeOffset OccurredOn { get; }

        protected DomainEvent(DateTimeOffset? occurredOn = null)
        {
            OccurredOn = occurredOn ?? DateTimeOffset.UtcNow;
        }
    }
}
