// HelpSphere.Api/Controllers/AuthController.cs
using HelpSphere.Application.DTOs.Auth;
using HelpSphere.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpSphere.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService authService) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResultDto>> Login(LoginRequest request, CancellationToken ct) =>
        Ok(await authService.LoginAsync(request, ct));

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResultDto>> Refresh(
        [FromQuery] int userId, [FromBody] string refreshToken, CancellationToken ct) =>
        Ok(await authService.RefreshAsync(refreshToken, userId, ct));

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout([FromQuery] int userId, CancellationToken ct)
    {
        await authService.LogoutAsync(userId, ct);
        return NoContent();
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request, CancellationToken ct)
    {
        await authService.ChangePasswordAsync(request, ct);
        return NoContent();
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request, CancellationToken ct)
    {
        await authService.ForgotPasswordAsync(request, ct);
        return NoContent();
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request, CancellationToken ct)
    {
        await authService.ResetPasswordAsync(request, ct);
        return NoContent();
    }

    // Admin-only account creation — no public self-registration exists in this system.
    [HttpPost("create-client")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<CreatedUserDto>> CreateClient(CreateClientRequest request, CancellationToken ct) =>
        Ok(await authService.CreateClientAsync(request, ct));

    [HttpPost("create-agent")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<CreatedUserDto>> CreateAgent(CreateAgentRequest request, CancellationToken ct) =>
        Ok(await authService.CreateAgentAsync(request, ct));
}