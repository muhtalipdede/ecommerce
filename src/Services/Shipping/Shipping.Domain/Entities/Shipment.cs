using Domain;
using Events.Models;
using Events.Shipping;

namespace Shipping.Domain.Entities;

public class Shipment : AggregateRoot
{
    public string OrderId { get; private set; } = string.Empty;
    public string CustomerId { get; private set; } = string.Empty;
    public ShippingAddress Address { get; private set; } = null!;
    public ShipmentStatus Status { get; private set; }
    public string? Carrier { get; private set; }
    public string? TrackingNumber { get; private set; }
    public string? CarrierName { get; private set; }
    public decimal ShippingCost { get; private set; }
    public DateTime? ShippedAt { get; private set; }
    public DateTime? DeliveredAt { get; private set; }
    public DateTime EstimatedDeliveryDate { get; private set; }

    private Shipment() { } // For MongoDB

    public Shipment(string orderId, string customerId, ShippingAddress address, decimal shippingCost, DateTime estimatedDeliveryDate)
    {
        OrderId = orderId;
        CustomerId = customerId;
        Address = address;
        Status = ShipmentStatus.Pending;
        ShippingCost = shippingCost;
        EstimatedDeliveryDate = estimatedDeliveryDate;
        
        ShipmentCreatedEvent();
    }

    public void AssignCarrier(string carrierName, string trackingNumber)
    {
        if (Status != ShipmentStatus.Pending)
        {
            throw new InvalidOperationException($"Cannot assign carrier to shipment with status {Status}");
        }

        CarrierName = carrierName;
        TrackingNumber = trackingNumber;
        Status = ShipmentStatus.Assigned;
        SetUpdatedAt();
        
        ShipmentAssignedEvent();
    }

    public void MarkAsShipped()
    {
        if (Status != ShipmentStatus.Assigned)
        {
            throw new InvalidOperationException($"Cannot mark shipment as shipped with status {Status}");
        }

        Status = ShipmentStatus.Shipped;
        ShippedAt = DateTime.UtcNow;
        SetUpdatedAt();
        
        ShipmentShippedEvent();
    }

    public void MarkAsInTransit()
    {
        if (Status != ShipmentStatus.Shipped)
        {
            throw new InvalidOperationException($"Cannot mark shipment as in transit with status {Status}");
        }

        Status = ShipmentStatus.InTransit;
        SetUpdatedAt();
        
        ShipmentInTransitEvent();
    }

    public void MarkAsDelivered()
    {
        if (Status != ShipmentStatus.InTransit)
        {
            throw new InvalidOperationException($"Cannot mark shipment as delivered with status {Status}");
        }

        Status = ShipmentStatus.Delivered;
        DeliveredAt = DateTime.UtcNow;
        SetUpdatedAt();
        
        ShipmentDeliveredEvent();
    }

    public void MarkAsReturned(string reason)
    {
        if (Status != ShipmentStatus.Delivered && Status != ShipmentStatus.InTransit)
        {
            throw new InvalidOperationException($"Cannot mark shipment as returned with status {Status}");
        }

        Status = ShipmentStatus.Returned;
        SetUpdatedAt();
        
        ShipmentReturnedEvent(reason);
    }

    public void Cancel()
    {
        if (Status == ShipmentStatus.Delivered || Status == ShipmentStatus.Cancelled)
        {
            throw new InvalidOperationException($"Cannot cancel shipment with status {Status}");
        }

        Status = ShipmentStatus.Cancelled;
        SetUpdatedAt();
        
        ShipmentCancelledEvent();
    }

    public void ShipmentCreatedEvent()
    {
        AddDomainEvent(new ShipmentCreatedEvent(Id, OrderId, CustomerId, Address));
    }

    public void ShipmentAssignedEvent()
    {
        AddDomainEvent(new ShipmentAssignedEvent(Id, OrderId, CarrierName!, TrackingNumber!));
    }

    public void ShipmentShippedEvent()
    {
        AddDomainEvent(new ShipmentShippedEvent(Id, OrderId, TrackingNumber!, ShippedAt!.Value));
    }

    public void ShipmentInTransitEvent()
    {
        AddDomainEvent(new ShipmentInTransitEvent(Id, OrderId, TrackingNumber!, ""));
    }

    public void ShipmentDeliveredEvent()
    {
        AddDomainEvent(new ShipmentDeliveredEvent(Id, OrderId, DeliveredAt!.Value, ""));
    }

    public void ShipmentReturnedEvent(string reason)
    {
        AddDomainEvent(new ShipmentReturnedEvent(Id, OrderId, reason));
    }

    public void ShipmentCancelledEvent()
    {
        AddDomainEvent(new ShipmentCancelledEvent(Id, OrderId));
    }
}

public enum ShipmentStatus
{
    Pending,
    Assigned,
    Shipped,
    InTransit,
    Delivered,
    Returned,
    Cancelled
}