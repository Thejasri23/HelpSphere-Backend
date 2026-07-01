// HelpSphere.Application/DTOs/Tickets/AddTicketReplyRequest.cs
namespace HelpSphere.Application.DTOs.Tickets;

public record AddTicketReplyRequest(
    int TicketId, int AuthorUserId, string Message, bool IsStaffReply, bool MarkAsResolved = false);