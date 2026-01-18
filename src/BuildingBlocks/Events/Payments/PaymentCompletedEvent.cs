using Domain;

namespace Events.Payments;

public class PaymentCompletedEvent : DomainEvent
{
    public string PaymentId { get; }
    public string OrderId { get; }
    public string CustomerId { get; }
    public decimal Amount { get; }
    public string TransactionId { get; }

    public PaymentCompletedEvent(string paymentId, string orderId, string customerId, decimal amount, string transactionId)
    {
        PaymentId = paymentId;
        OrderId = orderId;
        CustomerId = customerId;
        Amount = amount;
        TransactionId = transactionId;
    }
}