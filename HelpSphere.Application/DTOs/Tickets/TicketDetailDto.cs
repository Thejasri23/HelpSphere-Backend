// HelpSphere.Application/DTOs/Tickets/TicketDetailDto.cs
namespace HelpSphere.Application.DTOs.Tickets;

public record TicketDetailDto(
    int Id, string TrackingId, string Subject, string CustomerName, string CustomerEmail,
    int StatusId, string StatusName, int PriorityId, string PriorityName,
    int CategoryId, string CategoryName, string? AssigneeName, int? AssigneeId,
    string? AssignedByName, DateTime CreatedAt, DateTime? UpdatedAt, DateTime? DueDate,
    DateTime? ResolvedAt, TimeSpan TimeWorked, List<TicketReplyDto> Replies, List<string> CollaboratorNames);