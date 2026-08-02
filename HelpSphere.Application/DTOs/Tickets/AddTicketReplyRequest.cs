namespace HelpSphere.Application.DTOs.Tickets;

public record AddTicketReplyRequest(
    int TicketId, int AuthorUserId, string Message, bool IsStaffReply, bool MarkAsResolved = false,
    string? AttachmentUrl = null, string? AttachmentFileName = null,
    long? AttachmentSizeInBytes = null, string? AttachmentContentType = null);