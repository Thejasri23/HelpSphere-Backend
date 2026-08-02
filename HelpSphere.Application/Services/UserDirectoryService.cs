using HelpSphere.Application.DTOs.Users;
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Domain.Entities;
using HelpSphere.Domain.Enums;

namespace HelpSphere.Application.Services;

public class UserDirectoryService(IUserRepository userRepository, IAgentProfileRepository agentProfileRepository)
{
    public async Task<List<UserSummaryDto>> GetChatDirectoryAsync(int currentUserId, UserRole currentUserRole, CancellationToken ct = default)
    {
        List<User> candidates;

        if (currentUserRole == UserRole.Customer)
        {
            // Customers can only start conversations with Administrators.
            candidates = await userRepository.GetByRoleAsync(UserRole.Administrator, ct);
        }
        else
        {
            var staff = await userRepository.GetByRoleAsync(UserRole.Staff, ct);
            var admins = await userRepository.GetByRoleAsync(UserRole.Administrator, ct);
            candidates = staff.Concat(admins).ToList();
        }

        candidates = candidates.Where(u => u.Id != currentUserId && u.IsActive).ToList();
        return await ToSummariesAsync(candidates, ct);
    }

    public async Task<List<UserSummaryDto>> GetAssignableAgentsAsync(int currentUserId, CancellationToken ct = default)
    {
        var staff = await userRepository.GetByRoleAsync(UserRole.Staff, ct);
        var admins = await userRepository.GetByRoleAsync(UserRole.Administrator, ct);
        var candidates = staff.Concat(admins).Where(u => u.IsActive).ToList();

        return await ToSummariesAsync(candidates, ct);
    }

    private async Task<List<UserSummaryDto>> ToSummariesAsync(List<User> users, CancellationToken ct)
    {
        var agentProfiles = await agentProfileRepository.GetAllAsync(ct);
        var departmentsByUserId = agentProfiles.ToDictionary(a => a.UserId, a => a.Department);

        return users
            .OrderBy(u => u.FullName)
            .Select(u => new UserSummaryDto(
                u.Id, u.FullName, u.Role.ToString(),
                departmentsByUserId.GetValueOrDefault(u.Id)))
            .ToList();
    }

}