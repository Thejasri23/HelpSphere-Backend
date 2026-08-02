using HelpSphere.Application.Common.Exceptions;
using HelpSphere.Application.DTOs.Users;
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Application.Interfaces.Services;
using HelpSphere.Domain.Entities;
using HelpSphere.Domain.Enums;

namespace HelpSphere.Application.Services;

public class AgentAdminService(
    IUserRepository userRepository,
    IAgentProfileRepository agentProfileRepository,
    IPasswordHasher passwordHasher)
{
    public async Task<List<AgentListItemDto>> GetAllAsync(CancellationToken ct = default)
    {
        var staff = await userRepository.GetByRoleAsync(UserRole.Staff, ct);
        var profiles = await agentProfileRepository.GetAllAsync(ct);
        var profilesByUserId = profiles.ToDictionary(p => p.UserId);
        var now = DateTime.UtcNow;

        return staff
            .OrderBy(u => u.FullName)
            .Select(u =>
            {
                profilesByUserId.TryGetValue(u.Id, out var profile);
                return new AgentListItemDto(
                    u.Id, u.FullName, u.Email, profile?.AgentId ?? "—",
                    profile?.JoinedDate ?? u.CreatedAt, u.IsActive, profile?.Department,
                    profile?.CalculateYearsOfExperience(now) ?? 0, u.AvatarUrl);
            })
            .ToList();
    }

    public async Task<AgentListItemDto> UpdateAsync(int userId, UpdateAgentProfileRequest request, CancellationToken ct = default)
    {
        var user = await userRepository.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException(nameof(User), userId);
        var profile = await agentProfileRepository.GetByUserIdAsync(userId, ct)
            ?? throw new NotFoundException(nameof(AgentProfile), userId);

        profile.UpdateDetails(request.Department, request.JoinedDate);
        agentProfileRepository.Update(profile);
        await agentProfileRepository.SaveChangesAsync(ct);

        return new AgentListItemDto(
            user.Id, user.FullName, user.Email, profile.AgentId,
            profile.JoinedDate, user.IsActive, profile.Department,
            profile.CalculateYearsOfExperience(DateTime.UtcNow), user.AvatarUrl);
    }

    public async Task ResetPasswordAsync(int userId, string newPassword, CancellationToken ct = default)
    {
        var user = await userRepository.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException(nameof(User), userId);

        user.AdminResetPassword(passwordHasher.Hash(newPassword));
        userRepository.Update(user);
        await userRepository.SaveChangesAsync(ct);
    }

    public async Task ToggleStatusAsync(int userId, CancellationToken ct = default)
    {
        var user = await userRepository.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException(nameof(User), userId);

        if (user.IsActive) user.Deactivate(); else user.Activate();

        userRepository.Update(user);
        await userRepository.SaveChangesAsync(ct);
    }
}