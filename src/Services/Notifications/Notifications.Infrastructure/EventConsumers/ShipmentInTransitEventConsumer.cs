using EventBus.Kafka;
using Events.Shipping;
using Notifications.Infrastructure.Services;

namespace Notifications.Infrastructure.EventConsumers;

public class ShipmentInTransitEventConsumer : KafkaConsumerService<ShipmentInTransitEvent>
{
    private readonly INotificationSender _notificationSender;
    
    public ShipmentInTransitEventConsumer(INotificationSender notificationSender) : base("shipping.shipment.intransit")
    {
        _notificationSender = notificationSender;
    }
    
    protected override async Task HandleEventAsync(ShipmentInTransitEvent @event)
    {
        await _notificationSender.SendEmailAsync(@event.Email, "Package In Transit", 
            $"Your package for order #{@event.OrderId} is now in transit.");
    }
}