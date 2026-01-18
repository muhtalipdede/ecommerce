using Payments.Domain.Entities;

namespace Payments.Application.DTOs;

public record CreatePaymentRequest(
    string OrderId,
    string CustomerId,
    decimal Amount,
    string Currency,
    PaymentMethod Method
);

public record UpdatePaymentStatusRequest(
    string PaymentId,
    PaymentStatus Status
);

public record PaymentResponse(
    string Id,
    string OrderId,
    string CustomerId,
    decimal Amount,
    string Currency,
    PaymentMethod Method,
    PaymentStatus Status,
    DateTime CreatedAt,
    DateTime? ProcessedAt,
    string? TransactionId,
    string? FailureReason
);