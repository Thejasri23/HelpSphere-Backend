// HelpSphere.Application/DTOs/Users/UserDto.cs
namespace HelpSphere.Application.DTOs.Users;

public record UserDto(int Id, string FullName, string Email, string Username, string Role, bool IsActive);