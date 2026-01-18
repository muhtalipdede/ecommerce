using Domain;

namespace Events.Orders;

public class OrderCreatedEvent : DomainEvent
{
    public string OrderId { get; }
    public string UserId { get; }
    public List<OrderItemDto> Items { get; }
    public decimal TotalAmount { get; }
    public string Email { get; }

    public OrderCreatedEvent(string orderId, string userId, List<OrderItemDto> items, decimal totalAmount, string email)
    {
        OrderId = orderId;
        UserId = userId;
        Items = items;
        TotalAmount = totalAmount;
        Email = email;
    }
}

public class OrderItemDto
{
    public string ProductId { get; }
    public string ProductName { get; }
    public int Quantity { get; }
    public decimal Price { get; }
    
    public OrderItemDto(string productId, string productName, int quantity, decimal price)
    {
        ProductId = productId;
        ProductName = productName;
        Quantity = quantity;
        Price = price;
    }
}