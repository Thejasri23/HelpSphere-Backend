// HelpSphere.Domain/Entities/TicketAttachment.cs
using HelpSphere.Domain.Common;

namespace HelpSphere.Domain.Entities;

public class TicketAttachment : BaseEntity
{
    public int TicketId { get; private set; }
    public int? TicketReplyId { get; private set; }
    public string FileName { get; private set; } = default!;
    public string StoragePath { get; private set; } = default!;
    public long SizeInBytes { get; private set; }
    public string ContentType { get; private set; } = default!;
    public DateTime UploadedAt { get; private set; } = DateTime.UtcNow;

    private TicketAttachment() { }

    public TicketAttachment(int ticketId, string fileName, string storagePath,
        long sizeInBytes, string contentType, int? ticketReplyId = null)
    {
        TicketId = ticketId;
        FileName = Guard.NotEmpty(fileName, nameof(fileName));
        StoragePath = Guard.NotEmpty(storagePath, nameof(storagePath));
        SizeInBytes = sizeInBytes;
        ContentType = Guard.NotEmpty(contentType, nameof(contentType));
        TicketReplyId = ticketReplyId;
    }
}