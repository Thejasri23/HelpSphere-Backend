// HelpSphere.Application/DTOs/Reports/TicketsPerDayReportDto.cs
namespace HelpSphere.Application.DTOs.Reports;

public record TicketsPerDayRow(DateTime Date, int NewTickets, int Open, int Resolved, TimeSpan TimeWorked);

public record TicketsPerDayReportDto(
    DateTime FromDate, DateTime ToDate, int TotalNew, int TotalOpen, int TotalResolved,
    TimeSpan TotalTimeWorked, List<TicketsPerDayRow> Rows);