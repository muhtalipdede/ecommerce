using EventBus.Kafka;
using Events.Shipping;
using Notifications.Infrastructure.Services;

namespace Notifications.Infrastructure.EventConsumers;

public class ShipmentDeliveredEventConsumer : KafkaConsumerService<ShipmentDeliveredEvent>
{
    private readonly INotificationSender _notificationSender;
    
    public ShipmentDeliveredEventConsumer(INotificationSender notificationSender) : base("shipping.shipment.delivered")
    {
        _notificationSender = notificationSender;
    }
    
    protected override async Task HandleEventAsync(ShipmentDeliveredEvent @event)
    {
        await _notificationSender.SendEmailAsync(@event.Email, "Package Delivered", 
            $"Your package for order #{@event.OrderId} has been delivered.");
    }
}