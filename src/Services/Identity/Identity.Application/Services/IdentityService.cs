using Identity.Application.DTOs.Requests;
using Identity.Application.DTOs.Responses;
using Identity.Application.Services.Interfaces;
using Identity.Domain.Entities;
using Identity.Domain.Repositories;

namespace Identity.Application.Services;

public class IdentityService : IIdentityService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;

    public IdentityService(IUserRepository userRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);

        if (user == null)
        {
            throw new UnauthorizedAccessException("Invalid credentials");
        }

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid credentials");
        }

        var token = _tokenService.GenerateToken(user.Id, user.Email);
        var expiresAt = DateTime.UtcNow.AddHours(24);
        await _userRepository.LoginAsync(user);

        return new LoginResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = UserResponse.MapToUserResponse(user)
        };
    }

    public async Task<UserResponse> RegisterAsync(RegisterRequest request)
    {
        if (await _userRepository.ExistsByEmailAsync(request.Email))
        {
            throw new InvalidOperationException("User with this email already exists");
        }

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = new User(request.Email, passwordHash, request.FirstName, request.LastName, request.Phone);
        await _userRepository.CreateAsync(user);
        return UserResponse.MapToUserResponse(user);
    }

    public async Task<UserResponse> GetUserAsync(string userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            throw new ArgumentException("User not found", nameof(userId));
        }

        return UserResponse.MapToUserResponse(user);
    }
}