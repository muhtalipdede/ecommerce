using Domain;

namespace Events.Shipping;

public class ShipmentCancelledEvent : DomainEvent
{
    public string ShipmentId { get; }
    public string OrderId { get; }

    public ShipmentCancelledEvent(string shipmentId, string orderId)
    {
        ShipmentId = shipmentId;
        OrderId = orderId;
    }
}