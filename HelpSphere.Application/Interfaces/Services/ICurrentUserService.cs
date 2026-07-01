// HelpSphere.Application/Interfaces/Services/ICurrentUserService.cs
namespace HelpSphere.Application.Interfaces.Services;

public interface ICurrentUserService
{
    int? UserId { get; }
    string? Role { get; }
    bool IsAuthenticated { get; }
}