namespace HelpSphere.Application.DTOs.Chat;

public record ChatMessageDto(
    int Id, int SenderId, string SenderName, int RecipientId, string Body, DateTime CreatedAt, bool IsRead, int? TicketId,
    string? AttachmentUrl = null, string? AttachmentFileName = null, long? AttachmentSizeInBytes = null);