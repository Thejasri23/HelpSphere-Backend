// HelpSphere.Application/Interfaces/Services/INotificationService.cs
namespace HelpSphere.Application.Interfaces.Services;

public interface INotificationService
{
    Task NotifyUserAsync(int userId, string eventName, object payload, CancellationToken ct = default);
    Task NotifyRoleAsync(string role, string eventName, object payload, CancellationToken ct = default);
}