using Domain;

namespace Events.Shipping;

public class ShipmentDeliveredEvent : DomainEvent
{
    public string ShipmentId { get; }
    public string OrderId { get; }
    public DateTime DeliveredDate { get; }
    public string Email { get; }

    public ShipmentDeliveredEvent(string shipmentId, string orderId, DateTime deliveredDate, string email)
    {
        ShipmentId = shipmentId;
        OrderId = orderId;
        DeliveredDate = deliveredDate;
        Email = email;
    }
}