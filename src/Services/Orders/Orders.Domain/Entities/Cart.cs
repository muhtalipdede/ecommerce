using Domain;

namespace Orders.Domain.Entities;

public class Cart : AggregateRoot
{
    public string UserId { get; private set; } = string.Empty;
    public List<CartItem> Items { get; private set; } = new();
    public decimal TotalAmount { get; private set; }
    public int TotalItems { get; private set; }
    public CartStatus Status { get; private set; }
    public DateTime? ExpiryDate { get; private set; }

    private Cart() { } // For MongoDB

    public Cart(string userId)
    {
        UserId = userId;
        Items = new List<CartItem>();
        TotalAmount = 0;
        TotalItems = 0;
        Status = CartStatus.Active;
        ExpiryDate = DateTime.UtcNow.AddDays(30); // Cart expires in 30 days
        
        // Add domain event
        AddCartCreatedEvent();
    }

    public void AddItem(CartItem item)
    {
        var existingItem = Items.FirstOrDefault(i => i.ProductId == item.ProductId);
        
        if (existingItem != null)
        {
            existingItem.UpdateQuantity(existingItem.Quantity + item.Quantity);
        }
        else
        {
            Items.Add(item);
        }
        
        RecalculateTotals();
        SetUpdatedAt();
        
        // Add domain event
        AddCartItemAddedEvent(item);
    }

    public void RemoveItem(string itemId)
    {
        var item = Items.FirstOrDefault(i => i.Id == itemId);
        if (item != null)
        {
            Items.Remove(item);
            RecalculateTotals();
            SetUpdatedAt();
            
            // Add domain event
            AddCartItemRemovedEvent(item);
        }
    }

    public void UpdateItemQuantity(string itemId, int quantity)
    {
        var item = Items.FirstOrDefault(i => i.Id == itemId);
        if (item != null)
        {
            if (quantity <= 0)
            {
                RemoveItem(itemId);
            }
            else
            {
                item.UpdateQuantity(quantity);
                RecalculateTotals();
                SetUpdatedAt();
                
                // Add domain event
                AddCartItemUpdatedEvent(item);
            }
        }
    }

    public void ClearCart()
    {
        Items.Clear();
        RecalculateTotals();
        SetUpdatedAt();
        
        // Add domain event
        AddCartClearedEvent();
    }

    public void SetStatus(CartStatus status)
    {
        Status = status;
        SetUpdatedAt();
    }

    public void ExtendExpiry(int days)
    {
        ExpiryDate = DateTime.UtcNow.AddDays(days);
        SetUpdatedAt();
    }

    public bool IsExpired()
    {
        return ExpiryDate.HasValue && DateTime.UtcNow > ExpiryDate.Value;
    }

    public bool IsEmpty()
    {
        return Items.Count == 0;
    }

    private void RecalculateTotals()
    {
        TotalItems = Items.Sum(i => i.Quantity);
        TotalAmount = Items.Sum(i => i.GetSubTotal());
    }

    private void AddCartCreatedEvent()
    {
        // Will be implemented when CartCreatedEvent is created
        // AddDomainEvent(new CartCreatedEvent(Id, UserId));
    }

    private void AddCartItemAddedEvent(CartItem item)
    {
        // Will be implemented when CartItemAddedEvent is created
        // AddDomainEvent(new CartItemAddedEvent(Id, UserId, item.ProductId, item.Quantity));
    }

    private void AddCartItemRemovedEvent(CartItem item)
    {
        // Will be implemented when CartItemRemovedEvent is created
        // AddDomainEvent(new CartItemRemovedEvent(Id, UserId, item.ProductId));
    }

    private void AddCartItemUpdatedEvent(CartItem item)
    {
        // Will be implemented when CartItemUpdatedEvent is created
        // AddDomainEvent(new CartItemUpdatedEvent(Id, UserId, item.ProductId, item.Quantity));
    }

    private void AddCartClearedEvent()
    {
        // Will be implemented when CartClearedEvent is created
        // AddDomainEvent(new CartClearedEvent(Id, UserId));
    }
}

public class CartItem
{
    public string Id { get; private set; } = string.Empty;
    public string ProductId { get; private set; } = string.Empty;
    public string ProductName { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int Quantity { get; private set; }
    public Dictionary<string, string>? SelectedVariants { get; private set; }

    private CartItem() { } // For MongoDB

    public CartItem(string productId, string productName, decimal price, int quantity, Dictionary<string, string>? selectedVariants = null)
    {
        Id = Guid.NewGuid().ToString();
        ProductId = productId;
        ProductName = productName;
        Price = price;
        Quantity = quantity;
        SelectedVariants = selectedVariants;
    }

    public void UpdateQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));
        
        Quantity = quantity;
    }

    public void UpdatePrice(decimal price)
    {
        if (price < 0)
            throw new ArgumentException("Price cannot be negative", nameof(price));
        
        Price = price;
    }

    public decimal GetSubTotal()
    {
        return Price * Quantity;
    }
}

public enum CartStatus
{
    Active,
    Abandoned,
    CheckedOut,
    Expired
}