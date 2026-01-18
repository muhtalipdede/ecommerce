using Domain;
using Events.Payments;

namespace Payments.Domain.Entities;

public class Payment : AggregateRoot
{
    public string OrderId { get; private set; } = string.Empty;
    public string CustomerId { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "USD";
    public PaymentStatus Status { get; private set; }
    public PaymentMethod Method { get; private set; }
    public string? TransactionId { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTime? ProcessedAt { get; private set; }

    private Payment() { } // For MongoDB

    public Payment(string orderId, string customerId, decimal amount, PaymentMethod method, string currency = "USD")
    {
        OrderId = orderId;
        CustomerId = customerId;
        Amount = amount;
        Method = method;
        Currency = currency;
        Status = PaymentStatus.Pending;
        
        PaymentInitiatedEvent();
    }

    public Payment(string orderId, decimal amount, string currency, string customerEmail, string paymentMethod)
    {
        OrderId = orderId;
        CustomerId = customerEmail; // Using email as customer identifier
        Amount = amount;
        Currency = currency;
        Method = Enum.Parse<PaymentMethod>(paymentMethod, true);
        Status = PaymentStatus.Pending;
    }

    public void ProcessPayment(string transactionId)
    {
        if (Status == PaymentStatus.Pending)
        {
            Status = PaymentStatus.Completed;
            TransactionId = transactionId;
            ProcessedAt = DateTime.UtcNow;
            SetUpdatedAt();
            
            PaymentCompletedEvent();
        }
    }

    public void FailPayment(string reason)
    {
        if (Status == PaymentStatus.Pending)
        {
            Status = PaymentStatus.Failed;
            FailureReason = reason;
            SetUpdatedAt();
            
            PaymentFailedEvent(reason);
        }
    }

    public void RefundPayment(string reason)
    {
        if (Status == PaymentStatus.Completed)
        {
            Status = PaymentStatus.Refunded;
            FailureReason = reason;
            SetUpdatedAt();
            
            PaymentRefundedEvent(reason);
        }
    }

    public void PaymentInitiatedEvent()
    {
        AddDomainEvent(new PaymentInitiatedEvent(Id, OrderId, CustomerId, Amount, Method.ToString()));
    }

    public void PaymentCompletedEvent()
    {
        AddDomainEvent(new PaymentCompletedEvent(Id, OrderId, CustomerId, Amount, TransactionId!));
    }

    public void PaymentFailedEvent(string reason)
    {
        AddDomainEvent(new PaymentFailedEvent(Id, OrderId, CustomerId, Amount, reason));
    }

    public void PaymentRefundedEvent(string reason)
    {
        AddDomainEvent(new PaymentRefundedEvent(Id, OrderId, CustomerId, Amount, reason));
    }
}

public enum PaymentStatus
{
    Pending,
    Completed,
    Failed,
    Refunded
}

public enum PaymentMethod
{
    CreditCard,
    PayPal,
    BankTransfer,
    Cryptocurrency
}
