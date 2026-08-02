namespace HelpSphere.Application.DTOs.Auth;

public record CreateAgentRequest(
    string FullName, string Email, string Username, string TemporaryPassword,
    string Department, DateTime? JoinedDate = null);