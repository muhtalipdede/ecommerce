using Payments.Application.DTOs;

namespace Payments.Application.Services;

public interface IPaymentService
{
    Task<PaymentResponse> CreatePaymentAsync(CreatePaymentRequest request);
    Task<PaymentResponse?> GetPaymentByIdAsync(string id);
    Task<PaymentResponse?> GetPaymentByOrderIdAsync(string orderId);
    Task<IEnumerable<PaymentResponse>> GetPaymentsByCustomerIdAsync(string customerId);
    Task<PaymentResponse> ProcessPaymentAsync(string paymentId);
    Task<PaymentResponse> RefundPaymentAsync(string paymentId);
    Task<PaymentResponse> FailPaymentAsync(string paymentId, string reason);
}