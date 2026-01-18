using Domain;

namespace Events.Orders;

public class OrderPaymentConfirmedEvent : DomainEvent
{
    public string OrderId { get; }
    public string CustomerId { get; }
    public decimal Amount { get; }
    public string Email { get; }

    public OrderPaymentConfirmedEvent(string orderId, string customerId, decimal amount, string email)
    {
        OrderId = orderId;
        CustomerId = customerId;
        Amount = amount;
        Email = email;
    }
}