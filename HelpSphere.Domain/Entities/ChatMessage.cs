using HelpSphere.Domain.Common;

namespace HelpSphere.Domain.Entities;

public class ChatMessage : BaseEntity
{
    public int SenderId { get; private set; }
    public int RecipientId { get; private set; }
    public int? TicketId { get; private set; }
    public string Body { get; private set; } = default!;
    public DateTime CreatedAt { get; private set; }
    public bool IsRead { get; private set; }
    public DateTime? ReadAt { get; private set; }

    public string? AttachmentUrl { get; private set; }
    public string? AttachmentFileName { get; private set; }
    public long? AttachmentSizeInBytes { get; private set; }
    public string? AttachmentContentType { get; private set; }

    private ChatMessage() { }

    public ChatMessage(int senderId, int recipientId, string body, DateTime createdAt, int? ticketId = null)
    {
        SenderId = senderId;
        RecipientId = recipientId;
        Body = Guard.NotEmpty(body, nameof(body));
        CreatedAt = createdAt;
        TicketId = ticketId;
    }

    public void SetAttachment(string url, string fileName, long sizeInBytes, string contentType)
    {
        AttachmentUrl = url;
        AttachmentFileName = fileName;
        AttachmentSizeInBytes = sizeInBytes;
        AttachmentContentType = contentType;
    }

    public void MarkRead(DateTime readAt)
    {
        if (IsRead) return;
        IsRead = true;
        ReadAt = readAt;
    }
}