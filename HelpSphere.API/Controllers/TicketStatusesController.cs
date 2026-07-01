// HelpSphere.Api/Controllers/TicketStatusesController.cs
using HelpSphere.Application.DTOs.Lookups;
using HelpSphere.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpSphere.Api.Controllers;

[ApiController]
[Route("api/ticket-statuses")]
[Authorize]
public class TicketStatusesController(TicketLookupService lookupService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TicketStatusDto>>> GetAll(CancellationToken ct) =>
        Ok(await lookupService.GetStatusesAsync(ct));

    [HttpPost]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<TicketStatusDto>> Create(
        [FromBody] CreateStatusRequest request, CancellationToken ct) =>
        Ok(await lookupService.CreateStatusAsync(
            request.Name, request.Color, request.IsChangeableByCustomer,
            request.IsResolvedState, request.DisplayOrder, ct));

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<TicketStatusDto>> Update(
        int id, [FromBody] UpdateStatusRequest request, CancellationToken ct) =>
        Ok(await lookupService.UpdateStatusAsync(id, request.Name, request.Color, ct));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await lookupService.DeleteStatusAsync(id, ct);
        return NoContent();
    }
}

public record CreateStatusRequest(string Name, string Color, bool IsChangeableByCustomer, bool IsResolvedState, int DisplayOrder);
public record UpdateStatusRequest(string Name, string Color);