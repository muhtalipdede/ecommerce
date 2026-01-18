using Domain;
using EventBus.Abstractions;

namespace EventBus.Kafka;

public class KafkaDomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IEventBus _eventBus;

    public KafkaDomainEventDispatcher(IEventBus eventBus)
    {
        _eventBus = eventBus;
    }

    public async Task DispatchEventsAsync(string topic, AggregateRoot aggregate)
    {
        var domainEvents = aggregate.GetDomainEvents();
        
        if (domainEvents.Count == 0) 
            return;

        foreach (var domainEvent in domainEvents)
        {
            try
            {
                await _eventBus.PublishAsync(topic, domainEvent);
            }
            catch
            {
                Console.WriteLine($"Failed to publish domain event {domainEvent.GetType().Name} to topic {topic}");
            }
        }

        aggregate.ClearDomainEvents();
    }
}