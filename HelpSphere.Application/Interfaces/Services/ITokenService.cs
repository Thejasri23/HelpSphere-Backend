// HelpSphere.Application/Interfaces/Services/ITokenService.cs
using HelpSphere.Domain.Entities;

namespace HelpSphere.Application.Interfaces.Services;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    string HashRefreshToken(string refreshToken);
}