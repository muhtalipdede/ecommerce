namespace Domain;

public interface IDomainEvent
{
    string Id { get; }
    DateTime OccurredOn { get; }
    string EventType { get; }
}