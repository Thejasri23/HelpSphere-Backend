// HelpSphere.Api/Controllers/AgentAdminController.cs
using HelpSphere.Application.DTOs.Users;
using HelpSphere.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpSphere.Api.Controllers;

[ApiController]
[Route("api/admin/agents")]
[Authorize(Roles = "Administrator")]
public class AgentAdminController(AgentAdminService agentAdminService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<AgentListItemDto>>> GetAll(CancellationToken ct) =>
        Ok(await agentAdminService.GetAllAsync(ct));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AgentListItemDto>> Update(int id, UpdateAgentProfileRequest request, CancellationToken ct) =>
        Ok(await agentAdminService.UpdateAsync(id, request, ct));

    [HttpPost("{id:int}/reset-password")]
    public async Task<IActionResult> ResetPassword(int id, AdminResetPasswordRequest request, CancellationToken ct)
    {
        await agentAdminService.ResetPasswordAsync(id, request.NewPassword, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
    {
        await agentAdminService.ToggleStatusAsync(id, ct);
        return NoContent();
    }
}