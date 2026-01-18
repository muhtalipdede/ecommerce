using Domain;

namespace Events.Orders;

public class OrderShippedEvent : DomainEvent
{
    public string OrderId { get; }
    public string CustomerId { get; }
    public string ShippingAddress { get; }
    public string Email { get; }

    public OrderShippedEvent(string orderId, string customerId, string shippingAddress, string email)
    {
        OrderId = orderId;
        CustomerId = customerId;
        ShippingAddress = shippingAddress;
        Email = email;
    }
}