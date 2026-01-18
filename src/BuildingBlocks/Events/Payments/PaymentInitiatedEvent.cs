using Domain;

namespace Events.Payments;

public class PaymentInitiatedEvent : DomainEvent
{
    public string PaymentId { get; }
    public string OrderId { get; }
    public string CustomerId { get; }
    public decimal Amount { get; }
    public string Method { get; }

    public PaymentInitiatedEvent(string paymentId, string orderId, string customerId, decimal amount, string method)
    {
        PaymentId = paymentId;
        OrderId = orderId;
        CustomerId = customerId;
        Amount = amount;
        Method = method;
    }
}