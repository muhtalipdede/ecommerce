using EventBus.Kafka;
using Events.Shipping;
using Orders.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Orders.Infrastructure.EventConsumers;

public class ShipmentDeliveredEventConsumer : KafkaConsumerService<ShipmentDeliveredEvent>
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    
    public ShipmentDeliveredEventConsumer(IServiceScopeFactory serviceScopeFactory) : base("shipping.shipment.delivered")
    {
        _serviceScopeFactory = serviceScopeFactory;
    }
    
    protected override async Task HandleEventAsync(ShipmentDeliveredEvent @event)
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