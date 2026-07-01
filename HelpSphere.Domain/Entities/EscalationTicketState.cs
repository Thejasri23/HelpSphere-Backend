// HelpSphere.Domain/Entities/EscalationTicketState.cs
using HelpSphere.Domain.Common;

namespace HelpSphere.Domain.Entities;

public class EscalationTicketState : BaseEntity
{
    public int TicketId { get; private set; }
    public int EscalationPolicyId { get; private set; }
    public int LastLevelFired { get; private set; }
    public DateTime LastFiredAt { get; private set; }
    public int RepeatCycleCount { get; private set; }

    private EscalationTicketState() { }

    public EscalationTicketState(int ticketId, int escalationPolicyId, DateTime ticketCreatedAt)
    {
        TicketId = ticketId;
        EscalationPolicyId = escalationPolicyId;
        LastLevelFired = 0;
        LastFiredAt = ticketCreatedAt;
    }

    public void AdvanceToLevel(int levelOrder, DateTime firedAt)
    {
        LastLevelFired = levelOrder;
        LastFiredAt = firedAt;
    }

    public void ResetForRepeatCycle(DateTime resetAt)
    {
        LastLevelFired = 0;
        LastFiredAt = resetAt;
        RepeatCycleCount++;
    }
}