// HelpSphere.Domain/Entities/TicketCollaborator.cs
using HelpSphere.Domain.Common;

namespace HelpSphere.Domain.Entities;

public class TicketCollaborator : BaseEntity
{
    public int TicketId { get; private set; }
    public int UserId { get; private set; }
    public User User { get; private set; } = default!;
    public DateTime AddedAt { get; private set; } = DateTime.UtcNow;

    private TicketCollaborator() { }

    internal TicketCollaborator(int ticketId, int userId)
    {
        TicketId = ticketId;
        UserId = userId;
    }
}