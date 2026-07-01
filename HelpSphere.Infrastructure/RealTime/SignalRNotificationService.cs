// HelpSphere.Infrastructure/RealTime/SignalRNotificationService.cs
using HelpSphere.Application.Interfaces.Services;
using Microsoft.AspNetCore.SignalR;

namespace HelpSphere.Infrastructure.RealTime;

public class SignalRNotificationService(IHubContext<NotificationHub> hubContext) : INotificationService
{
    public Task NotifyUserAsync(int userId, string eventName, object payload, CancellationToken ct = default) =>
        hubContext.Clients.Group($"user:{userId}").SendAsync(eventName, payload, ct);

    public Task NotifyRoleAsync(string role, string eventName, object payload, CancellationToken ct = default) =>
        hubContext.Clients.Group($"role:{role}").SendAsync(eventName, payload, ct);
}