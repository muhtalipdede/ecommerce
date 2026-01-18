using EventBus.Kafka;
using Events.Orders;
using Shipping.Domain.Entities;
using Shipping.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Shipping.Infrastructure.EventConsumers;

public class OrderPaymentConfirmedEventConsumer : KafkaConsumerService<OrderPaymentConfirmedEvent>
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    
    public OrderPaymentConfirmedEventConsumer(IServiceScopeFactory serviceScopeFactory) : base("orders.order.paymentconfirmed")
    {
        _serviceScopeFactory = serviceScopeFactory;
    }
    
    protected override async Task HandleEventAsync(OrderPaymentConfirmedEvent @event)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        var shipmentRepository = scope.ServiceProvider.GetRequiredService<IShipmentRepository>();
        
        // Create shipment for the paid order
        var shipment = new Shipment(
            @event.OrderId,
            @event.CustomerId,
            new Events.Models.ShippingAddress(),
            0,
            DateTime.UtcNow
        );
        
        await shipmentRepository.CreateAsync(shipment);
    }
}