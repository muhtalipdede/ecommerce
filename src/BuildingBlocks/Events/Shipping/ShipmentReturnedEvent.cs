using Domain;

namespace Events.Shipping;

public class ShipmentReturnedEvent : DomainEvent
{
    public string ShipmentId { get; }
    public string OrderId { get; }
    public string ReturnReason { get; }

    public ShipmentReturnedEvent(string shipmentId, string orderId, string returnReason)
    {
        ShipmentId = shipmentId;
        OrderId = orderId;
        ReturnReason = returnReason;
    }
}