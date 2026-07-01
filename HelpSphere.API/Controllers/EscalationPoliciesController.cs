// HelpSphere.Api/Controllers/EscalationPoliciesController.cs
using HelpSphere.Application.DTOs.Rules;
using HelpSphere.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpSphere.Api.Controllers;

[ApiController]
[Route("api/escalation-policies")]
[Authorize(Roles = "Administrator")]
public class EscalationPoliciesController(EscalationPolicyService policyService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<EscalationPolicyDto>>> GetAll(CancellationToken ct) =>
        Ok(await policyService.GetAllAsync(ct));

    [HttpPost]
    public async Task<ActionResult<EscalationPolicyDto>> Create(
        CreateEscalationPolicyRequest request, CancellationToken ct) =>
        Ok(await policyService.CreateAsync(request, ct));

    [HttpPost("{id:int}/activate")]
    public async Task<IActionResult> Activate(int id, CancellationToken ct)
    {
        await policyService.SetActiveAsync(id, true, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/deactivate")]
    public async Task<IActionResult> Deactivate(int id, CancellationToken ct)
    {
        await policyService.SetActiveAsync(id, false, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await policyService.DeleteAsync(id, ct);
        return NoContent();
    }
}