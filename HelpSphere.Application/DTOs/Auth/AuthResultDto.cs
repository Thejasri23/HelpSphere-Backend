// HelpSphere.Application/DTOs/Auth/AuthResultDto.cs
namespace HelpSphere.Application.DTOs.Auth;

public record AuthResultDto(
    int UserId, string FullName, string Email, string Role,
    string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAt, bool MustChangePassword);