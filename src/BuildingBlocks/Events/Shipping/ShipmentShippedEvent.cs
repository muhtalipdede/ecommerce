using Domain;

namespace Events.Shipping;

public class ShipmentShippedEvent : DomainEvent
{
    public string ShipmentId { get; }
    public string OrderId { get; }
    public string TrackingNumber { get; }
    public DateTime ShippedDate { get; }

    public ShipmentShippedEvent(string shipmentId, string orderId, string trackingNumber, DateTime shippedDate)
    {
        ShipmentId = shipmentId;
        OrderId = orderId;
        TrackingNumber = trackingNumber;
        ShippedDate = shippedDate;
    }
}