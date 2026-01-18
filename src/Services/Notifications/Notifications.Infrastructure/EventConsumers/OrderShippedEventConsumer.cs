using EventBus.Kafka;
using Events.Orders;
using Notifications.Infrastructure.Services;

namespace Notifications.Infrastructure.EventConsumers;

public class OrderShippedEventConsumer : KafkaConsumerService<OrderShippedEvent>
{
    private readonly INotificationSender _notificationSender;
    
    public OrderShippedEventConsumer(INotificationSender notificationSender) : base("orders.order.shipped")
    {
        _notificationSender = notificationSender;
    }
    
    protected override async Task HandleEventAsync(OrderShippedEvent @event)
    {
        await _notificationSender.SendEmailAsync(@event.Email, "Order Shipped", 
            $"Your order #{@event.OrderId} has been shipped to: {@event.ShippingAddress}");
    }
}