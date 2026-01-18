using Domain;

namespace Events.Shipping;

public class ShipmentInTransitEvent : DomainEvent
{
    public string ShipmentId { get; }
    public string OrderId { get; }
    public string TrackingNumber { get; }
    public string Email { get; }

    public ShipmentInTransitEvent(string shipmentId, string orderId, string trackingNumber, string email)
    {
        ShipmentId = shipmentId;
        OrderId = orderId;
        TrackingNumber = trackingNumber;
        Email = email;
    }
}