// HelpSphere.Infrastructure/Email/MailKitEmailService.cs
using HelpSphere.Application.Interfaces.Services;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace HelpSphere.Infrastructure.Email;

public class MailKitEmailService(
    IOptions<EmailSettings> settingsOptions,
    EmailTemplateRenderer templateRenderer,
    ILogger<MailKitEmailService> logger) : IEmailService
{
    private readonly EmailSettings _settings = settingsOptions.Value;

    public async Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken ct = default)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromEmail));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;
        message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

        using var client = new SmtpClient();

        try
        {
            await client.ConnectAsync(_settings.SmtpHost, _settings.SmtpPort,
                _settings.UseSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls, ct);
            await client.AuthenticateAsync(_settings.Username, _settings.Password, ct);
            await client.SendAsync(message, ct);
        }
        finally
        {
            if (client.IsConnected)
                await client.DisconnectAsync(true, ct);
        }
    }

    public async Task SendTemplateAsync(string toEmail, string templateName, object model, CancellationToken ct = default)
    {
        try
        {
            var (subject, htmlBody) = await templateRenderer.RenderAsync(templateName, model, ct);
            await SendAsync(toEmail, subject, htmlBody, ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send email template '{TemplateName}' to {Email}", templateName, toEmail);
        }
    }
}