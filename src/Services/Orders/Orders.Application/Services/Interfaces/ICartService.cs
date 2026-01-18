using Orders.Application.DTOs.Requests;
using Orders.Application.DTOs.Responses;

namespace Orders.Application.Services.Interfaces;

public interface ICartService
{
    Task<IEnumerable<CartResponse>> GetCartAsync();
    Task<CartResponse> AddItemToCartAsync(AddItemToCartRequest request);
}