// HelpSphere.Api/Controllers/ReportsController.cs
using HelpSphere.Application.DTOs.Reports;
using HelpSphere.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpSphere.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Administrator,Staff")]
public class ReportsController(ReportingService reportingService) : ControllerBase
{
    [HttpGet("tickets-per-day")]
    public async Task<ActionResult<TicketsPerDayReportDto>> TicketsPerDay(
        [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken ct) =>
        Ok(await reportingService.GetTicketsPerDayAsync(fromDate, toDate, ct));

    [HttpGet("statistics")]
    public async Task<ActionResult<StatisticsSummaryDto>> Statistics(
        [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate,
        [FromQuery] int? categoryId, [FromQuery] int? userId, CancellationToken ct) =>
        Ok(await reportingService.GetStatisticsSummaryAsync(fromDate, toDate, categoryId, userId, ct));

    [HttpGet("first-reply-time")]
    public async Task<ActionResult<FirstReplyTimeReportDto>> FirstReplyTime(
        [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken ct) =>
        Ok(await reportingService.GetFirstReplyTimeReportAsync(fromDate, toDate, ct));

    [HttpGet("resolution-time")]
    public async Task<ActionResult<ResolutionTimeReportDto>> ResolutionTime(
        [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken ct) =>
        Ok(await reportingService.GetResolutionTimeReportAsync(fromDate, toDate, ct));
    
    [HttpGet("overview")]
    public async Task<ActionResult<TicketOverviewDto>> GetOverview(CancellationToken ct) =>
        Ok(await reportingService.GetOverviewAsync(ct));
}