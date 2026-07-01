// HelpSphere.Domain/Entities/RecurringTicketRule.cs
using HelpSphere.Domain.Common;
using HelpSphere.Domain.Enums;

namespace HelpSphere.Domain.Entities;

public class RecurringTicketRule : BaseEntity, IAuditable
{
    public string TicketTitle { get; private set; } = default!;
    public string TicketBody { get; private set; } = default!;
    public RecurrenceFrequency Frequency { get; private set; }
    public int CategoryId { get; private set; }
    public int PriorityId { get; private set; }
    public int? AssigneeId { get; private set; }
    public bool IsActive { get; private set; }
    public int HitCount { get; private set; }
    public DateTime? LastRunAt { get; private set; }
    public DateTime NextRunAt { get; private set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    private RecurringTicketRule() { }

    public RecurringTicketRule(string ticketTitle, string ticketBody, RecurrenceFrequency frequency,
        int categoryId, int priorityId, DateTime nextRunAt, int? assigneeId = null)
    {
        TicketTitle = Guard.NotEmpty(ticketTitle, nameof(ticketTitle));
        TicketBody = ticketBody ?? string.Empty;
        Frequency = frequency;
        CategoryId = categoryId;
        PriorityId = priorityId;
        AssigneeId = assigneeId;
        NextRunAt = nextRunAt;
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;

    public void RecordRun(DateTime ranAt, DateTime nextRunAt)
    {
        LastRunAt = ranAt;
        NextRunAt = nextRunAt;
        HitCount++;
    }
}