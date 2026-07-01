// HelpSphere.Application/DTOs/Tickets/TicketSummaryDto.cs
namespace HelpSphere.Application.DTOs.Tickets;

public record TicketSummaryDto(
    int Id, string TrackingId, string Subject, string CustomerName,
    string StatusName, string StatusColor, string PriorityName, string PriorityColor,
    string? AssigneeName, DateTime UpdatedAt, string? LastReplierName, bool IsOverdue);