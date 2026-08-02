// HelpSphere.Domain/Entities/Ticket.cs
using HelpSphere.Domain.Common;
using HelpSphere.Domain.Enums;
using HelpSphere.Domain.Exceptions;

namespace HelpSphere.Domain.Entities;

public class Ticket : BaseEntity, IAuditable, ISoftDeletable
{
    public string TrackingId { get; private set; } = default!;
    public string Subject { get; private set; } = default!;
    public TicketSource Source { get; private set; }

    public int RaisedByUserId { get; private set; }
    public User RaisedBy { get; private set; } = default!;

    public int? AssigneeId { get; private set; }
    public User? Assignee { get; private set; }

    public int? AssignedByUserId { get; private set; }
    public User? AssignedBy { get; private set; }

    public int StatusId { get; private set; }
    public TicketStatus Status { get; private set; } = default!;

    public int PriorityId { get; private set; }
    public TicketPriority Priority { get; private set; } = default!;

    public int CategoryId { get; private set; }
    public TicketCategory Category { get; private set; } = default!;

    public DateTime? DueDate { get; private set; }
    public DateTime? ResolvedAt { get; private set; }
    public DateTime? ClosedAt { get; private set; }
    public TimeSpan TimeWorked { get; private set; } = TimeSpan.Zero;

    private readonly List<TicketReply> _replies = [];
    public IReadOnlyCollection<TicketReply> Replies => _replies.AsReadOnly();

    private readonly List<TicketAttachment> _attachments = [];
    public IReadOnlyCollection<TicketAttachment> Attachments => _attachments.AsReadOnly();

    private readonly List<TicketCustomFieldValue> _customFieldValues = [];
    public IReadOnlyCollection<TicketCustomFieldValue> CustomFieldValues => _customFieldValues.AsReadOnly();

    private readonly List<TicketCollaborator> _collaborators = [];
    public IReadOnlyCollection<TicketCollaborator> Collaborators => _collaborators.AsReadOnly();

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }


    private Ticket() { } // EF Core

    public Ticket(string trackingId, string subject, TicketSource source, int raisedByUserId,
        int statusId, int priorityId, int categoryId, DateTime? dueDate = null)
    {
        TrackingId = Guard.NotEmpty(trackingId, nameof(trackingId));
        Subject = Guard.NotEmpty(subject, nameof(subject));
        Source = source;
        RaisedByUserId = raisedByUserId;
        StatusId = statusId;
        PriorityId = priorityId;
        CategoryId = categoryId;
        DueDate = dueDate;
    }

    public void AssignTo(int assigneeUserId, int assignedByUserId)
    {
        if (IsDeleted)
            throw new InvalidTicketStateException("Cannot assign a deleted ticket.");

        AssigneeId = assigneeUserId;
        AssignedByUserId = assignedByUserId;
    }

    public void Unassign()
    {
        AssigneeId = null;
        AssignedByUserId = null;
    }

    public void ChangeStatus(int newStatusId, bool isResolvedState)
    {
        if (IsDeleted)
            throw new InvalidTicketStateException("Cannot change status of a deleted ticket.");

        StatusId = newStatusId;
        ResolvedAt = isResolvedState ? DateTime.UtcNow : null;
    }

    public void ChangePriority(int newPriorityId) => PriorityId = newPriorityId;

    public void Reassign(int newCategoryId) => CategoryId = newCategoryId;

    public void SetDueDate(DateTime? dueDate) => DueDate = dueDate;

    public void AddTimeWorked(TimeSpan duration)
    {
        if (duration < TimeSpan.Zero)
            throw new ArgumentException("Time worked cannot be negative.", nameof(duration));
        TimeWorked += duration;
    }

    public TicketReply AddReply(int authorUserId, string message, bool isStaffReply)
    {
        if (IsDeleted)
            throw new InvalidTicketStateException("Cannot reply to a deleted ticket.");

        var reply = new TicketReply(Id, authorUserId, message, isStaffReply);
        _replies.Add(reply);
        return reply;
    }

    public void AddAttachment(TicketAttachment attachment) => _attachments.Add(attachment);

    public void SetCustomFieldValue(int customFieldId, string value)
    {
        var existing = _customFieldValues.FirstOrDefault(v => v.CustomFieldId == customFieldId);
        if (existing is not null)
        {
            existing.UpdateValue(value);
            return;
        }
        _customFieldValues.Add(new TicketCustomFieldValue(Id, customFieldId, value));
    }
    public void Close(DateTime closedAt)
    {
        if (IsDeleted)
            throw new InvalidTicketStateException("Cannot close a deleted ticket.");
        ClosedAt = closedAt;
    }

    public void AddCollaborator(int userId)
    {
        if (_collaborators.Any(c => c.UserId == userId)) return;
        _collaborators.Add(new TicketCollaborator(Id, userId));
    }

    public void RemoveCollaborator(int userId) =>
        _collaborators.RemoveAll(c => c.UserId == userId);

    public void SoftDelete()
    {
        if (IsDeleted) return;
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }
}