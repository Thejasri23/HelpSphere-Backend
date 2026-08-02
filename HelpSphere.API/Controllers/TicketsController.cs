// HelpSphere.Api/Controllers/TicketsController.cs
using System.Security.Claims;
using HelpSphere.Application.Common;
using HelpSphere.Application.DTOs.Tickets;
using HelpSphere.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpSphere.Api.Controllers;

[ApiController]
[Route("api/tickets")]
[Authorize]
public class TicketsController(TicketService ticketService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<TicketDetailDto>> Create(CreateTicketRequest request, CancellationToken ct) =>
        Ok(await ticketService.CreateAsync(request, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketDetailDto>> GetById(int id, CancellationToken ct) =>
        Ok(await ticketService.GetByIdAsync(id, ct));

    [HttpGet]
    public async Task<ActionResult<PagedResult<TicketSummaryDto>>> GetPaged(
        [FromQuery] TicketFilterParams filter, CancellationToken ct) =>
        Ok(await ticketService.GetPagedAsync(filter, ct));

    [HttpPost("{id:int}/assign")]
    [Authorize(Roles = "Administrator,Staff")]
    public async Task<ActionResult<TicketDetailDto>> Assign(
        int id, [FromBody] AssignTicketRequest request, CancellationToken ct)
    {
        if (id != request.TicketId) return BadRequest("Route id and body TicketId must match.");
        return Ok(await ticketService.AssignAsync(request, ct));
    }

    [HttpPost("{id:int}/status")]
    [Authorize(Roles = "Administrator,Staff")]
    public async Task<ActionResult<TicketDetailDto>> ChangeStatus(
        int id, [FromBody] ChangeTicketStatusRequest request, CancellationToken ct)
    {
        if (id != request.TicketId) return BadRequest("Route id and body TicketId must match.");
        return Ok(await ticketService.ChangeStatusAsync(request, ct));
    }

    [HttpPost("{id:int}/priority")]
    [Authorize(Roles = "Administrator,Staff")]
    public async Task<ActionResult<TicketDetailDto>> ChangePriority(
        int id, [FromBody] ChangeTicketPriorityRequest request, CancellationToken ct)
    {
        if (id != request.TicketId) return BadRequest("Route id and body TicketId must match.");
        return Ok(await ticketService.ChangePriorityAsync(id, request.NewPriorityId, ct));
    }

    [HttpPost("{id:int}/replies")]
    public async Task<ActionResult<TicketReplyDto>> AddReply(
        int id, [FromBody] AddTicketReplyRequest request, CancellationToken ct)
    {
        if (id != request.TicketId) return BadRequest("Route id and body TicketId must match.");
        return Ok(await ticketService.AddReplyAsync(request, ct));
    }

    [HttpPost("{id:int}/time-worked")]
    [Authorize(Roles = "Administrator,Staff")]
    public async Task<IActionResult> AddTimeWorked(
        int id, [FromBody] TimeSpan duration, CancellationToken ct)
    {
        await ticketService.AddTimeWorkedAsync(id, duration, ct);
        return NoContent();
    }

    // Customer-side close, once the ticket is Resolved. Administrators may also
    // force-close on a customer's behalf.
    [HttpPost("{id:int}/close")]
    public async Task<ActionResult<TicketDetailDto>> Close(int id, CancellationToken ct)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var isAdministrator = User.IsInRole("Administrator");
        return Ok(await ticketService.CloseTicketAsync(id, userId, isAdministrator, ct));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await ticketService.DeleteAsync(id, ct);
        return NoContent();
    }
}