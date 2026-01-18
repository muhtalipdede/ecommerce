using EventBus.Kafka;
using Events.Shipping;
using Orders.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Orders.Infrastructure.EventConsumers;

public class ShipmentCreatedEventConsumer : KafkaConsumerService<ShipmentCreatedEvent>
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    
    public ShipmentCreatedEventConsumer(IServiceScopeFactory serviceScopeFactory) : base("shipping.shipment.created")
    {
        _serviceScopeFactory = serviceScopeFactory;
    }
    
    protected override async Task HandleEventAsync(ShipmentCreatedEvent @event)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        var orderRepository = scope.ServiceProvider.GetRequiredService<IOrderRepository>();
        
        var order = await orderRepository.GetByIdAsync(@event.OrderId);
        if (order != null)
        {
            await orderRepository.UpdateAsync(order);
        }
    }
}