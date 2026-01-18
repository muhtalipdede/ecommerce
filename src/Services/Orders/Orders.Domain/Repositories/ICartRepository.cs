using Orders.Domain.Entities;

namespace Orders.Domain.Repositories;

public interface ICartRepository
{
    Task<IEnumerable<Cart>> GetCartAsync();
}