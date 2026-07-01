// HelpSphere.Api/Controllers/TicketPrioritiesController.cs
using HelpSphere.Application.DTOs.Lookups;
using HelpSphere.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpSphere.Api.Controllers;

[ApiController]
[Route("api/ticket-priorities")]
[Authorize]
public class TicketPrioritiesController(TicketLookupService lookupService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TicketPriorityDto>>> GetAll(CancellationToken ct) =>
        Ok(await lookupService.GetPrioritiesAsync(ct));

    [HttpPost]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<TicketPriorityDto>> Create(
        [FromBody] CreatePriorityRequest request, CancellationToken ct) =>
        Ok(await lookupService.CreatePriorityAsync(
            request.Name, request.Color, request.Weight, request.IsSelectableByCustomer, ct));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await lookupService.DeletePriorityAsync(id, ct);
        return NoContent();
    }
}

public record CreatePriorityRequest(string Name, string Color, int Weight, bool IsSelectableByCustomer);