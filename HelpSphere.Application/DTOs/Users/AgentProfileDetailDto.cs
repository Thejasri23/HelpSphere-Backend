namespace HelpSphere.Application.DTOs.Users;

public record AgentProfileDetailDto(
    int UserId, 
    string AgentId, 
    string FullName, 
    string Role,
    string? Department, 
    int YearsOfExperience, 
    string? AvatarUrl,
    string Email, 
    bool IsActive, 
    DateTime JoinedOn);