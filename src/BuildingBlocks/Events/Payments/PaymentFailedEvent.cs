using Domain;

namespace Events.Payments;

public class PaymentFailedEvent : DomainEvent
{
    public string PaymentId { get; }
    public string OrderId { get; }
    public string CustomerId { get; }
    public decimal Amount { get; }
    public string Reason { get; }

    public PaymentFailedEvent(string paymentId, string orderId, string customerId, decimal amount, string reason)
    {
        PaymentId = paymentId;
        OrderId = orderId;
        CustomerId = customerId;
        Amount = amount;
        Reason = reason;
    }
}