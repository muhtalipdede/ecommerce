using Domain;

namespace Events.Orders;

public class OrderDeliveredEvent : DomainEvent
{
    public string OrderId { get; }
    public string CustomerId { get; }
    public string Email { get; }

    public OrderDeliveredEvent(string orderId, string customerId, string email)
    {
        OrderId = orderId;
        CustomerId = customerId;
        Email = email;
    }
}