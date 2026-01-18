using EventBus.Kafka;
using Events.Orders;
using Notifications.Infrastructure.Services;

namespace Notifications.Infrastructure.EventConsumers;

public class OrderCreatedEventConsumer : KafkaConsumerService<OrderCreatedEvent>
{
    private readonly INotificationSender _notificationSender;
    
    public OrderCreatedEventConsumer(INotificationSender notificationSender) : base("orders.order.created")
    {
        _notificationSender = notificationSender;
    }
    
    protected override async Task HandleEventAsync(OrderCreatedEvent @event)
    {
        await _notificationSender.SendEmailAsync(@event.Email, "Order Confirmation", 
            $"Your order {@event.OrderId} has been successfully created. Total amount: ${@event.TotalAmount:F2}");
    }
}