// HelpSphere.Application/DTOs/Auth/CreateClientRequest.cs
namespace HelpSphere.Application.DTOs.Auth;

public record CreateClientRequest(
    string FullName, string Email, string Username, string TemporaryPassword, string CompanyName);