namespace HelpSphere.Application.DTOs.Reports;

public record TicketOverviewDto(
    int TotalTickets, int OpenCount, int ResolvedAwaitingCloseCount, int ClosedCount,
    int UnansweredCount, int UnassignedCount);