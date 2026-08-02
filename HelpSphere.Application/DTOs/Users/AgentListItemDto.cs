namespace HelpSphere.Application.DTOs.Users;

public record AgentListItemDto(
    int Id, string FullName, string Email, string AgentId,
    DateTime JoinedOn, bool IsActive, string? Department, int YearsOfExperience, string? AvatarUrl);