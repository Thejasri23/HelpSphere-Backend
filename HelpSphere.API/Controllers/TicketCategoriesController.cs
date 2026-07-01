// HelpSphere.Api/Controllers/TicketCategoriesController.cs
using HelpSphere.Application.DTOs.Lookups;
using HelpSphere.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpSphere.Api.Controllers;

[ApiController]
[Route("api/ticket-categories")]
[Authorize]
public class TicketCategoriesController(TicketLookupService lookupService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TicketCategoryDto>>> GetAll(CancellationToken ct) =>
        Ok(await lookupService.GetCategoriesAsync(ct));

    [HttpPost]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<TicketCategoryDto>> Create(
        [FromBody] CreateCategoryRequest request, CancellationToken ct) =>
        Ok(await lookupService.CreateCategoryAsync(
            request.Name, request.IsPublic, request.DefaultPriorityId,
            request.AutoAssign, request.DefaultDueDateDays, ct));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await lookupService.DeleteCategoryAsync(id, ct);
        return NoContent();
    }
}

public record CreateCategoryRequest(
    string Name, bool IsPublic, int? DefaultPriorityId, bool AutoAssign, int? DefaultDueDateDays);