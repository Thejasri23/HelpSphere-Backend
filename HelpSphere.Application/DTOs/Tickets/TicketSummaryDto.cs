namespace HelpSphere.Application.DTOs.Tickets;

public record TicketSummaryDto(
    int Id, string TrackingId, string Subject, string CustomerName,
    string StatusName, string StatusColor, string PriorityName, string PriorityColor,
    string? AssigneeName, int? AssigneeId, string? AssigneeAvatarUrl,
    DateTime CreatedAt, DateTime UpdatedAt, DateTime? ResolvedAt,
    string? LastReplierName, bool IsOverdue);