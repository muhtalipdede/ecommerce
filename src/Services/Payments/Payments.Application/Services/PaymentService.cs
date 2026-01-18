using Payments.Application.DTOs;
using Payments.Application.Services;
using Payments.Domain.Entities;
using Payments.Domain.Repositories;

namespace Payments.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _repository;

    public PaymentService(IPaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<PaymentResponse> CreatePaymentAsync(CreatePaymentRequest request)
    {
        var payment = new Payment(
            request.OrderId,
            request.CustomerId,
            request.Amount,
            request.Method,
            request.Currency
        );

        await _repository.CreateAsync(payment);

        return MapToResponse(payment);
    }

    public async Task<PaymentResponse?> GetPaymentByIdAsync(string id)
    {
        var payment = await _repository.GetByIdAsync(id);
        return payment != null ? MapToResponse(payment) : null;
    }

    public async Task<PaymentResponse?> GetPaymentByOrderIdAsync(string orderId)
    {
        var payment = await _repository.GetByOrderIdAsync(orderId);
        return payment != null ? MapToResponse(payment) : null;
    }

    public async Task<IEnumerable<PaymentResponse>> GetPaymentsByCustomerIdAsync(string customerId)
    {
        var payments = await _repository.GetByCustomerIdAsync(customerId);
        return payments.Select(MapToResponse);
    }

    public async Task<PaymentResponse> ProcessPaymentAsync(string paymentId)
    {
        var payment = await _repository.GetByIdAsync(paymentId);
        if (payment == null)
        {
            throw new ArgumentException("Payment not found", nameof(paymentId));
        }

        var transactionId = Guid.NewGuid().ToString();
        payment.ProcessPayment(transactionId);
        await _repository.UpdateAsync(payment);

        return MapToResponse(payment);
    }

    public async Task<PaymentResponse> RefundPaymentAsync(string paymentId)
    {
        var payment = await _repository.GetByIdAsync(paymentId);
        if (payment == null)
        {
            throw new ArgumentException("Payment not found", nameof(paymentId));
        }

        payment.RefundPayment("Manual refund requested");
        await _repository.UpdateAsync(payment);

        return MapToResponse(payment);
    }

    public async Task<PaymentResponse> FailPaymentAsync(string paymentId, string reason)
    {
        var payment = await _repository.GetByIdAsync(paymentId);
        if (payment == null)
        {
            throw new ArgumentException("Payment not found", nameof(paymentId));
        }

        payment.FailPayment(reason);
        await _repository.UpdateAsync(payment);

        return MapToResponse(payment);
    }

    private static PaymentResponse MapToResponse(Payment payment)
    {
        return new PaymentResponse(
            payment.Id,
            payment.OrderId,
            payment.CustomerId,
            payment.Amount,
            payment.Currency,
            payment.Method,
            payment.Status,
            payment.CreatedAt,
            payment.ProcessedAt,
            payment.TransactionId,
            payment.FailureReason
        );
    }
}