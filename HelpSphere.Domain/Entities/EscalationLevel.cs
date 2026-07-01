// HelpSphere.Domain/Entities/EscalationLevel.cs
using HelpSphere.Domain.Common;
using HelpSphere.Domain.Enums;

namespace HelpSphere.Domain.Entities;

public class EscalationLevel : BaseEntity
{
    public int EscalationPolicyId { get; private set; }
    public int LevelOrder { get; private set; }
    public int DelayMinutesFromPreviousLevel { get; private set; }
    public EscalationStepCondition Condition { get; private set; }
    public EscalationRecipientType RecipientType { get; private set; }
    public string RecipientValue { get; private set; } = default!;

    private EscalationLevel() { }

    internal EscalationLevel(int escalationPolicyId, int levelOrder, int delayMinutesFromPreviousLevel,
        EscalationStepCondition condition, EscalationRecipientType recipientType, string recipientValue)
    {
        EscalationPolicyId = escalationPolicyId;
        LevelOrder = levelOrder;
        DelayMinutesFromPreviousLevel = delayMinutesFromPreviousLevel;
        Condition = condition;
        RecipientType = recipientType;
        RecipientValue = Guard.NotEmpty(recipientValue, nameof(recipientValue));
    }
}