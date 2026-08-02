// HelpSphere.Api/Controllers/FilesController.cs
using HelpSphere.Application.DTOs.Files;
using HelpSphere.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpSphere.Api.Controllers;

[ApiController]
[Route("api/files")]
[Authorize]
public class FilesController(IFileStorageService fileStorageService) : ControllerBase
{
    private const long MaxSizeBytes = 10 * 1024 * 1024; // 10 MB
    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/png", "image/jpeg", "image/gif", "image/webp",
        "application/pdf", "text/plain",
        "application/msword",
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        "application/zip", "application/x-zip-compressed"
    };

    [HttpPost("upload")]
    [RequestSizeLimit(MaxSizeBytes)]
    public async Task<ActionResult<FileUploadResultDto>> Upload(IFormFile file, CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            return BadRequest("No file was provided.");

        if (file.Length > MaxSizeBytes)
            return BadRequest("File exceeds the 10 MB limit.");

        if (!AllowedContentTypes.Contains(file.ContentType))
            return BadRequest($"File type '{file.ContentType}' is not allowed.");

        await using var stream = file.OpenReadStream();
        var (storagePath, url) = await fileStorageService.SaveAsync(stream, file.FileName, file.ContentType, ct);

        return Ok(new FileUploadResultDto(url, file.FileName, file.Length, file.ContentType));
    }
}