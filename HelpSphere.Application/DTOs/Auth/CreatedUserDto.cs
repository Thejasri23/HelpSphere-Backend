// HelpSphere.Application/DTOs/Auth/CreatedUserDto.cs
namespace HelpSphere.Application.DTOs.Auth;

public record CreatedUserDto(int UserId, string FullName, string Username, string Role, string? AgentId);