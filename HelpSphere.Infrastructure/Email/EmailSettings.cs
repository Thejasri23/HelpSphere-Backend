// HelpSphere.Infrastructure/Email/EmailSettings.cs
namespace HelpSphere.Infrastructure.Email;

public class EmailSettings
{
    public string SmtpHost { get; set; } = default!;
    public int SmtpPort { get; set; }
    public string Username { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string FromEmail { get; set; } = default!;
    public string FromName { get; set; } = "HelpSphere";
    public bool UseSsl { get; set; } = true;
}