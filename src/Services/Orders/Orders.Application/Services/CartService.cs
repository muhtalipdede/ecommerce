using Orders.Application.DTOs.Requests;
using Orders.Application.DTOs.Responses;
using Orders.Application.Services.Interfaces;
using Orders.Domain.Repositories;

namespace Orders.Application.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;

    public CartService(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task<IEnumerable<CartResponse>> GetCartAsync()
    {
        var cartData = await _cartRepository.GetCartAsync();

        var cartResponses = cartData.Select(item => new CartResponse
        {
        });

        return cartResponses;
    }

    public async Task<CartResponse> AddItemToCartAsync(AddItemToCartRequest request)
    {
        return new CartResponse();
    }
}