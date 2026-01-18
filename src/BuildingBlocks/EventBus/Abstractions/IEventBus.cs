namespace EventBus.Abstractions;

public interface IEventBus
{
    Task PublishAsync<T>(string topic, T @event) where T : class;
}