using Domain;

namespace EventBus.Abstractions;

public interface IDomainEventDispatcher
{
    Task DispatchEventsAsync(string topic, AggregateRoot aggregate);
}