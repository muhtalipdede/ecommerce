using Shipping.Domain.Entities;

namespace Shipping.Domain.Repositories;

public interface IShipmentRepository
{
    Task<Shipment?> GetByIdAsync(string id);
    Task<Shipment?> GetByOrderIdAsync(string orderId);
    Task<IEnumerable<Shipment>> GetByCustomerIdAsync(string customerId);
    Task<IEnumerable<Shipment>> GetByStatusAsync(ShipmentStatus status);
    Task<IEnumerable<Shipment>> GetByCarrierAsync(string carrierName);
    Task CreateAsync(Shipment shipment);
    Task UpdateAsync(Shipment shipment);
    Task DeleteAsync(string id);
}