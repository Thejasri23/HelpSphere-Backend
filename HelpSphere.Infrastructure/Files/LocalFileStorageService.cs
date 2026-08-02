// HelpSphere.Infrastructure/Files/LocalFileStorageService.cs
using HelpSphere.Application.Interfaces.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace HelpSphere.Infrastructure.Files;

public class LocalFileStorageService(IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor) : IFileStorageService
{
    public async Task<(string StoragePath, string Url)> SaveAsync(
        Stream content, string fileName, string contentType, CancellationToken ct = default)
    {
        var uploadsRoot = Path.Combine(env.WebRootPath ?? env.ContentRootPath, "uploads");
        Directory.CreateDirectory(uploadsRoot);

        var safeFileName = $"{Guid.NewGuid():N}-{Path.GetFileName(fileName)}";
        var fullPath = Path.Combine(uploadsRoot, safeFileName);

        await using (var fileStream = File.Create(fullPath))
        {
            await content.CopyToAsync(fileStream, ct);
        }

        var request = httpContextAccessor.HttpContext?.Request;
        var baseUrl = request is not null ? $"{request.Scheme}://{request.Host}" : "";

        return (safeFileName, $"{baseUrl}/uploads/{safeFileName}");
    }

    public void Delete(string storagePath)
    {
        var fullPath = Path.Combine(env.WebRootPath ?? env.ContentRootPath, "uploads", storagePath);
        if (File.Exists(fullPath)) File.Delete(fullPath);
    }
}