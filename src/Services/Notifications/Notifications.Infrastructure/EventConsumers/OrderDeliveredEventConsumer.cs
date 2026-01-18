using EventBus.Kafka;
using Events.Orders;
using Notifications.Infrastructure.Services;

namespace Notifications.Infrastructure.EventConsumers;

public class OrderDeliveredEventConsumer : KafkaConsumerService<OrderDeliveredEvent>
{
    private readonly INotificationSender _notificationSender;
    
    public OrderDeliveredEventConsumer(INotificationSender notificationSender) : base("orders.order.delivered")
    {
        _notificationSender = notificationSender;
    }
    
    protected override async Task HandleEventAsync(OrderDeliveredEvent @event)
    {
        await _notificationSender.SendEmailAsync(@event.Email, "Order Delivered", 
            $"Your order #{@event.OrderId} has been delivered.");
    }
}