namespace Identity.Application.Services.Interfaces;

public interface ITokenService
{
    string GenerateToken(string userId, string email);
}