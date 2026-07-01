// HelpSphere.Application/Interfaces/Services/IEmailService.cs
namespace HelpSphere.Application.Interfaces.Services;

public interface IEmailService
{
    Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken ct = default);
    Task SendTemplateAsync(string toEmail, string templateName, object model, CancellationToken ct = default);
}