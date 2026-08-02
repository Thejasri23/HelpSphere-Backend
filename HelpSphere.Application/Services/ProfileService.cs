// HelpSphere.Application/Services/ProfileService.cs

using HelpSphere.Application.Common.Exceptions;
using HelpSphere.Application.DTOs.Users;
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Application.Interfaces.Services;
using HelpSphere.Domain.Entities;

namespace HelpSphere.Application.Services;

public class ProfileService(
    IUserRepository userRepository,
    IAgentProfileRepository agentProfileRepository,
    IFileStorageService fileStorageService)
{
    private static int CalculateExperience(DateTime joinedOn)
    {
        var today = DateTime.Today;

        var years = today.Year - joinedOn.Year;

        if (joinedOn.Date > today.AddYears(-years))
            years--;

        return Math.Max(years, 0);
    }

    public async Task<CurrentUserProfileDto> GetCurrentProfileAsync(
        int userId,
        CancellationToken ct = default)
    {
        var user = await userRepository.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException(nameof(User), userId);

        return new CurrentUserProfileDto(
            user.Id,
            user.FullName,
            user.Email,
            user.Role.ToString(),
            user.AvatarUrl);
    }

    public async Task<CurrentUserProfileDto> SetAvatarAsync(
        int userId,
        Stream content,
        string fileName,
        string contentType,
        CancellationToken ct = default)
    {
        var user = await userRepository.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException(nameof(User), userId);

        var (_, url) = await fileStorageService.SaveAsync(
            content,
            fileName,
            contentType,
            ct);

        user.SetAvatarUrl(url);

        userRepository.Update(user);
        await userRepository.SaveChangesAsync(ct);

        return new CurrentUserProfileDto(
            user.Id,
            user.FullName,
            user.Email,
            user.Role.ToString(),
            user.AvatarUrl);
    }

    public async Task<AgentProfileDetailDto> GetAgentProfileAsync(int userId, CancellationToken ct = default)
    {
        var user = await userRepository.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException(nameof(User), userId);

        var agentProfile = await agentProfileRepository.GetByUserIdAsync(userId, ct);
        var now = DateTime.UtcNow;

        return new AgentProfileDetailDto(
            user.Id, 
            agentProfile?.AgentId ?? "—", 
            user.FullName, 
            user.Role.ToString(),
            agentProfile?.Department, 
            agentProfile?.CalculateYearsOfExperience(now) ?? 0, 
            user.AvatarUrl,
            user.Email, 
            user.IsActive, 
            agentProfile?.JoinedDate ?? user.CreatedAt);
    }
}