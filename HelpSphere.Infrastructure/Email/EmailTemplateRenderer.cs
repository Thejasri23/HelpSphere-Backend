// HelpSphere.Infrastructure/Email/EmailTemplateRenderer.cs
using System.Net;
using System.Text;
using System.Text.Json;

namespace HelpSphere.Infrastructure.Email;

public class EmailTemplateRenderer
{
    private readonly string _templatesRoot;

    public EmailTemplateRenderer(string? templatesRoot = null)
    {
        _templatesRoot = templatesRoot ?? Path.Combine(AppContext.BaseDirectory, "Email", "Templates");
    }

    public async Task<(string Subject, string HtmlBody)> RenderAsync(
        string templateName, object model, CancellationToken ct = default)
    {
        var path = Path.Combine(_templatesRoot, $"{templateName}.html");

        if (!File.Exists(path))
            throw new FileNotFoundException($"Email template '{templateName}' was not found at {path}.");

        var raw = await File.ReadAllTextAsync(path, ct);

        var json = JsonSerializer.Serialize(model);
        var dict = JsonSerializer.Deserialize<Dictionary<string, object>>(json) ?? [];

        var sb = new StringBuilder(raw);
        foreach (var (key, value) in dict)
        {
            var safeValue = WebUtility.HtmlEncode(value?.ToString() ?? string.Empty);
            sb.Replace($"{{{{{key}}}}}", safeValue);
        }

        var subjectLine = ExtractSubjectLine(sb.ToString());
        var body = StripSubjectLine(sb.ToString());

        return (subjectLine, body);
    }

    private static string ExtractSubjectLine(string html)
    {
        const string marker = "<!-- Subject: ";
        var start = html.IndexOf(marker, StringComparison.Ordinal);
        if (start < 0) return "HelpSphere Notification";

        var end = html.IndexOf("-->", start, StringComparison.Ordinal);
        return html.Substring(start + marker.Length, end - (start + marker.Length)).Trim();
    }

    private static string StripSubjectLine(string html)
    {
        const string marker = "<!-- Subject: ";
        var start = html.IndexOf(marker, StringComparison.Ordinal);
        if (start < 0) return html;

        var end = html.IndexOf("-->", start, StringComparison.Ordinal);
        return html.Remove(start, end + 3 - start);
    }
}