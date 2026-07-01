// HelpSphere.Domain/Entities/EscalationPolicy.cs
using HelpSphere.Domain.Common;
using HelpSphere.Domain.Enums;

namespace HelpSphere.Domain.Entities;

public class EscalationPolicy : BaseEntity, IAuditable
{
    public string Name { get; private set; } = default!;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }
    public int? CategoryId { get; private set; }

    public bool RepeatEnabled { get; private set; }
    public int RepeatCount { get; private set; }
    public int RepeatWaitMinutes { get; private set; }

    private readonly List<EscalationLevel> _levels = [];
    public IReadOnlyCollection<EscalationLevel> Levels => _levels.AsReadOnly();

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    private EscalationPolicy() { }

    public EscalationPolicy(string name, string? description, int? categoryId,
        bool repeatEnabled = false, int repeatCount = 0, int repeatWaitMinutes = 0)
    {
        Name = Guard.NotEmpty(name, nameof(name));
        Description = description;
        CategoryId = categoryId;
        RepeatEnabled = repeatEnabled;
        RepeatCount = repeatCount;
        RepeatWaitMinutes = repeatWaitMinutes;
    }

    public EscalationLevel AddLevel(int delayMinutesFromPreviousLevel, EscalationStepCondition condition,
        EscalationRecipientType recipientType, string recipientValue)
    {
        var level = new EscalationLevel(
            Id, _levels.Count + 1, delayMinutesFromPreviousLevel, condition, recipientType, recipientValue);
        _levels.Add(level);
        return level;
    }

    public void RemoveLevel(int levelId) => _levels.RemoveAll(l => l.Id == levelId);

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;

    public void UpdateRepeatBehavior(bool enabled, int count, int waitMinutes)
    {
        RepeatEnabled = enabled;
        RepeatCount = count;
        RepeatWaitMinutes = waitMinutes;
    }
}