// HelpSphere.Application/DTOs/Tickets/TicketReplyDto.cs
namespace HelpSphere.Application.DTOs.Tickets;

public record TicketReplyDto(
    int Id, string AuthorName, bool IsStaffReply, string Message, DateTime CreatedAt, bool? RatedHelpfulValue);