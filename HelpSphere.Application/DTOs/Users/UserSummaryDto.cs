using System.Security.Cryptography.X509Certificates;

namespace HelpSphere.Application.DTOs.Users;

public record UserSummaryDto(int Id, string FullName, string Role, string? Department = null, string? Email = null, string? AvatarUrl = null);