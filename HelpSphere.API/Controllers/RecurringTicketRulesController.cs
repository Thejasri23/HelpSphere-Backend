// HelpSphere.Api/Controllers/RecurringTicketRulesController.cs
using HelpSphere.Application.DTOs.Rules;
using HelpSphere.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpSphere.Api.Controllers;

[ApiController]
[Route("api/recurring-ticket-rules")]
[Authorize(Roles = "Administrator")]
public class RecurringTicketRulesController(RecurringTicketRuleService ruleService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<RecurringTicketRuleDto>>> GetAll(CancellationToken ct) =>
        Ok(await ruleService.GetAllAsync(ct));

    [HttpPost]
    public async Task<ActionResult<RecurringTicketRuleDto>> Create(
        CreateRecurringTicketRuleRequest request, CancellationToken ct) =>
        Ok(await ruleService.CreateAsync(request, ct));

    [HttpPost("{id:int}/activate")]
    public async Task<IActionResult> Activate(int id, CancellationToken ct)
    {
        await ruleService.SetActiveAsync(id, true, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/deactivate")]
    public async Task<IActionResult> Deactivate(int id, CancellationToken ct)
    {
        await ruleService.SetActiveAsync(id, false, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await ruleService.DeleteAsync(id, ct);
        return NoContent();
    }
}