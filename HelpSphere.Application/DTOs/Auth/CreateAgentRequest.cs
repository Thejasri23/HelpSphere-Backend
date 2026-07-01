// HelpSphere.Application/DTOs/Auth/CreateAgentRequest.cs
namespace HelpSphere.Application.DTOs.Auth;

public record CreateAgentRequest(
    string FullName, string Email, string Username, string TemporaryPassword, string Department);