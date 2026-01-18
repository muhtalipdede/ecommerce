using Orders.Application.DTOs.Requests;
using Orders.Application.DTOs.Responses;

namespace Orders.Application.Services.Interfaces;

public interface IOrderService
{
    Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request);
    Task<OrderResponse> GetOrderAsync(string orderId);
    Task<IEnumerable<OrderResponse>> GetCustomerOrdersAsync(string customerId);
    Task<OrderResponse> UpdateOrderStatusAsync(string orderId, UpdateOrderStatusRequest request);
    Task<IEnumerable<OrderResponse>> GetOrdersByStatusAsync(string status);
    Task CancelOrderAsync(string orderId, string reason);
}