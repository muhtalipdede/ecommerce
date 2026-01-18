using Domain;

namespace Events.Shipping;

public class ShipmentAssignedEvent : DomainEvent
{
    public string ShipmentId { get; }
    public string OrderId { get; }
    public string CarrierName { get; }
    public string TrackingNumber { get; }

    public ShipmentAssignedEvent(string shipmentId, string orderId, string carrierName, string trackingNumber)
    {
        ShipmentId = shipmentId;
        OrderId = orderId;
        CarrierName = carrierName;
        TrackingNumber = trackingNumber;
    }
}