namespace HelpSphere.Application.DTOs.Users;

public record CurrentUserProfileDto(int Id, string FullName, string Email, string Role, string? AvatarUrl);