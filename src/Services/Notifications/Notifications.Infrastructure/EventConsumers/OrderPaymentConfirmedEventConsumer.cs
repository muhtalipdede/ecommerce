using EventBus.Kafka;
using Events.Orders;
using Notifications.Infrastructure.Services;

namespace Notifications.Infrastructure.EventConsumers;

public class OrderPaymentConfirmedEventConsumer : KafkaConsumerService<OrderPaymentConfirmedEvent>
{
    private readonly INotificationSender _notificationSender;
    
    public OrderPaymentConfirmedEventConsumer(INotificationSender notificationSender) : base("orders.order.paymentconfirmed")
    {
        _notificationSender = notificationSender;
    }
    
    protected override async Task HandleEventAsync(OrderPaymentConfirmedEvent @event)
    {
        await _notificationSender.SendEmailAsync(@event.Email, "Payment Confirmed", 
            $"Payment for order #{@event.OrderId} has been confirmed.");
    }
}