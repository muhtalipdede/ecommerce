namespace Domain;

public abstract class DomainEvent : IDomainEvent
{
    public string Id { get; private set; } = Guid.NewGuid().ToString();
    public DateTime OccurredOn { get; private set; } = DateTime.UtcNow;
    public virtual string EventType => GetType().Name;
}