// HelpSphere.Domain/Entities/TicketReply.cs
using HelpSphere.Domain.Common;

namespace HelpSphere.Domain.Entities;

public class TicketReply : BaseEntity, IAuditable
{
    public int TicketId { get; private set; }
    public int AuthorUserId { get; private set; }
    public User Author { get; private set; } = default!;
    public string Message { get; private set; } = default!;
    public bool IsStaffReply { get; private set; }
    public bool RatedAsHelpful { get; private set; }
    public bool? RatedHelpfulValue { get; private set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    private TicketReply() { }

    internal TicketReply(int ticketId, int authorUserId, string message, bool isStaffReply)
    {
        TicketId = ticketId;
        AuthorUserId = authorUserId;
        Message = Guard.NotEmpty(message, nameof(message));
        IsStaffReply = isStaffReply;
    }

    public void EditMessage(string newMessage) =>
        Message = Guard.NotEmpty(newMessage, nameof(newMessage));

    public void RateHelpful(bool wasHelpful)
    {
        RatedAsHelpful = true;
        RatedHelpfulValue = wasHelpful;
    }
}