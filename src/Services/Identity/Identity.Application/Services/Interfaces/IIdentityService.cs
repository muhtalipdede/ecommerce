using Identity.Application.DTOs.Requests;
using Identity.Application.DTOs.Responses;

namespace Identity.Application.Services.Interfaces;

public interface IIdentityService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<UserResponse> RegisterAsync(RegisterRequest request);
    Task<UserResponse> GetUserAsync(string userId);
}