namespace HelpSphere.Application.DTOs.Chat;

public record SendTicketMessageRequest(
    string Body,
    string? AttachmentUrl = null, string? AttachmentFileName = null,
    long? AttachmentSizeInBytes = null, string? AttachmentContentType = null);