// HelpSphere.Api/Controllers/UsersController.cs
using System.Security.Claims;
using HelpSphere.Application.DTOs.Users;
using HelpSphere.Application.Services;
using HelpSphere.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpSphere.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController(UserDirectoryService userDirectoryService, ProfileService profileService) : ControllerBase
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("directory")]
    public async Task<ActionResult<List<UserSummaryDto>>> GetDirectory(CancellationToken ct)
    {
        try
        {
            var role = Enum.Parse<UserRole>(User.FindFirstValue(ClaimTypes.Role)!);
            return Ok(await userDirectoryService.GetChatDirectoryAsync(CurrentUserId, role, ct));
        }
        catch (Exception ex)
        {
            // TEMPORARY — remove after debugging
            return StatusCode(500, new { message = ex.Message, type = ex.GetType().Name, inner = ex.InnerException?.Message });
        }
    }

    [HttpGet("me")]
    public async Task<ActionResult<CurrentUserProfileDto>> GetMe(CancellationToken ct) =>
        Ok(await profileService.GetCurrentProfileAsync(CurrentUserId, ct));

    [HttpPost("me/avatar")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<ActionResult<CurrentUserProfileDto>> UploadAvatar(IFormFile file, CancellationToken ct)
    {
        if (file is null || file.Length == 0) return BadRequest("No file was provided.");

        await using var stream = file.OpenReadStream();
        return Ok(await profileService.SetAvatarAsync(CurrentUserId, stream, file.FileName, file.ContentType, ct));
    }
    [HttpGet("{userId:int}/agent-profile")]
    public async Task<ActionResult<AgentProfileDetailDto>> GetAgentProfile(int userId, CancellationToken ct) =>
    Ok(await profileService.GetAgentProfileAsync(userId, ct));
}