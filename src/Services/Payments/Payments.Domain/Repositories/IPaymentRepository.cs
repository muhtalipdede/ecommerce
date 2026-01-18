using Payments.Domain.Entities;

namespace Payments.Domain.Repositories;

public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(string id);
    Task<Payment?> GetByOrderIdAsync(string orderId);
    Task<IEnumerable<Payment>> GetByCustomerIdAsync(string customerId);
    Task<IEnumerable<Payment>> GetByStatusAsync(PaymentStatus status);
    Task CreateAsync(Payment payment);
    Task UpdateAsync(Payment payment);
    Task DeleteAsync(string id);
}