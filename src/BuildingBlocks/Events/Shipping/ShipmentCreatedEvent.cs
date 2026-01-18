using Domain;
using Events.Models;

namespace Events.Shipping;

public class ShipmentCreatedEvent : DomainEvent
{
    public string ShipmentId { get; }
    public string OrderId { get; }
    public string CustomerId { get; }
    public ShippingAddress Address { get; }

    public ShipmentCreatedEvent(string shipmentId, string orderId, string customerId, ShippingAddress address)
    {
        ShipmentId = shipmentId;
        OrderId = orderId;
        CustomerId = customerId;
        Address = address;
    }
}