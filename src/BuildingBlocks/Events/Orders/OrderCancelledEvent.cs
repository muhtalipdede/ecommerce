using Domain;

namespace Events.Orders;

public class OrderCancelledEvent : DomainEvent
{
    public string OrderId { get; }
    public string CustomerId { get; }
    public string Reason { get; }
    public List<OrderItemDto> Items { get; }

    public OrderCancelledEvent(string orderId, string customerId, string reason, List<OrderItemDto> items)
    {
        OrderId = orderId;
        CustomerId = customerId;
        Reason = reason;
        Items = items;
    }
}