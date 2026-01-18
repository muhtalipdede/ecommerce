using Events.Orders;
using Orders.Application.DTOs.Requests;
using Orders.Application.DTOs.Responses;
using Orders.Application.Services.Interfaces;
using Orders.Domain.Entities;
using Orders.Domain.Repositories;

namespace Orders.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request)
    {
        var orderItems = request.Items.Select(item => new OrderItem(item.ProductId, item.ProductName, item.Quantity, item.Price)).ToList();

        var order = new Order(request.CustomerId, request.CustomerEmail, orderItems, request.ShippingAddress);
        await _orderRepository.CreateAsync(order);

        return MapToOrderResponse(order);
    }

    public async Task<OrderResponse> GetOrderAsync(string orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
        {
            throw new ArgumentException("Order not found", nameof(orderId));
        }

        return MapToOrderResponse(order);
    }

    public async Task<IEnumerable<OrderResponse>> GetCustomerOrdersAsync(string customerId)
    {
        var orders = await _orderRepository.GetByCustomerIdAsync(customerId);
        return orders.Select(MapToOrderResponse);
    }

    public async Task<OrderResponse> UpdateOrderStatusAsync(string orderId, UpdateOrderStatusRequest request)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
        {
            throw new ArgumentException("Order not found", nameof(orderId));
        }

        switch (request.Status.ToLower())
        {
            case "paymentconfirmed":
                order.ConfirmPayment();
                break;
            case "shipped":
                order.Ship();
                break;
            case "delivered":
                order.Deliver();
                break;
            case "cancelled":
                order.Cancel(request.Reason ?? "No reason provided");
                break;
            default:
                throw new ArgumentException($"Invalid status: {request.Status}");
        }

        await _orderRepository.UpdateAsync(order);
        return MapToOrderResponse(order);
    }

    public async Task<IEnumerable<OrderResponse>> GetOrdersByStatusAsync(string status)
    {
        if (!Enum.TryParse<OrderStatus>(status, true, out var orderStatus))
        {
            throw new ArgumentException($"Invalid status: {status}");
        }

        var orders = await _orderRepository.GetByStatusAsync(orderStatus);
        return orders.Select(MapToOrderResponse);
    }

    public async Task CancelOrderAsync(string orderId, string reason)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
        {
            throw new ArgumentException("Order not found", nameof(orderId));
        }

        order.Cancel(reason);
        await _orderRepository.UpdateAsync(order);
    }

    private static OrderResponse MapToOrderResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            CustomerEmail = order.CustomerEmail,
            Items = order.Items.Select(item => new OrderItemResponse
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                Price = item.Price
            }).ToList(),
            Status = order.Status.ToString(),
            TotalAmount = order.TotalAmount,
            ShippingAddress = order.ShippingAddress,
            CreatedAt = order.CreatedAt,
            ShippedAt = order.ShippedAt,
            DeliveredAt = order.DeliveredAt
        };
    }
}