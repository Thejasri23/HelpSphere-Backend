// HelpSphere.Application/DTOs/Auth/ChangePasswordRequest.cs
namespace HelpSphere.Application.DTOs.Auth;

public record ChangePasswordRequest(int UserId, string CurrentPassword, string NewPassword);