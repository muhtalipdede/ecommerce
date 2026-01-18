using Domain;
using Events.Orders;

namespace Orders.Domain.Entities;

public class Order : AggregateRoot
{
    public string CustomerId { get; private set; } = string.Empty;
    public string CustomerEmail { get; private set; } = string.Empty;
    public List<OrderItem> Items { get; private set; } = new();
    public OrderStatus Status { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string? ShippingAddress { get; private set; }
    public DateTime? ShippedAt { get; private set; }
    public DateTime? DeliveredAt { get; private set; }

    private Order() { } // For MongoDB

    public Order(string customerId, string customerEmail, List<OrderItem> items, string shippingAddress)
    {
        CustomerId = customerId;
        CustomerEmail = customerEmail;
        Items = items;
        ShippingAddress = shippingAddress;
        Status = OrderStatus.Pending;
        TotalAmount = items.Sum(x => x.Price * x.Quantity);
        
        OrderCreatedEvent();
    }

    public void ConfirmPayment()
    {
        if (Status == OrderStatus.Pending)
        {
            Status = OrderStatus.PaymentConfirmed;
            SetUpdatedAt();
            OrderPaymentConfirmedEvent();
        }
    }

    public void Ship()
    {
        if (Status == OrderStatus.PaymentConfirmed)
        {
            Status = OrderStatus.Shipped;
            ShippedAt = DateTime.UtcNow;
            SetUpdatedAt();
            OrderShippedEvent();
        }
    }

    public void Deliver()
    {
        if (Status == OrderStatus.Shipped)
        {
            Status = OrderStatus.Delivered;
            DeliveredAt = DateTime.UtcNow;
            SetUpdatedAt();
            OrderDeliveredEvent();
        }
    }

    public void Cancel(string reason)
    {
        if (Status == OrderStatus.Pending || Status == OrderStatus.PaymentConfirmed)
        {
            Status = OrderStatus.Cancelled;
            SetUpdatedAt();
            OrderCancelledEvent(reason);
        }
    }

    public void OrderCreatedEvent()
    {
        AddDomainEvent(new OrderCreatedEvent(Id, CustomerId, Items.Select(x => new OrderItemDto(x.ProductId, x.ProductName, x.Quantity, x.Price)).ToList(), TotalAmount, CustomerEmail));
    }

    public void OrderPaymentConfirmedEvent()
    {
        AddDomainEvent(new OrderPaymentConfirmedEvent(Id, CustomerId, TotalAmount, CustomerEmail));
    }

    public void OrderShippedEvent()
    {
        AddDomainEvent(new OrderShippedEvent(Id, CustomerId, ShippingAddress!, CustomerEmail));
    }

    public void OrderDeliveredEvent()
    {
        AddDomainEvent(new OrderDeliveredEvent(Id, CustomerId, CustomerEmail));
    }

    public void OrderCancelledEvent(string reason)
    {
        AddDomainEvent(new OrderCancelledEvent(Id, CustomerId, reason, Items.Select(x => new OrderItemDto(x.ProductId, x.ProductName, x.Quantity, x.Price)).ToList()));
    }
}

public class OrderItem
{
    public string ProductId { get; private set; } = string.Empty;
    public string ProductName { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal Price { get; private set; }

    private OrderItem() { } // For MongoDB

    public OrderItem(string productId, string productName, int quantity, decimal price)
    {
        ProductId = productId;
        ProductName = productName;
        Quantity = quantity;
        Price = price;
    }
}

public enum OrderStatus
{
    Pending,
    PaymentConfirmed,
    Shipped,
    Delivered,
    Cancelled
}
