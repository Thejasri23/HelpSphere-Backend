// HelpSphere.Application/DTOs/Rules/CreateEscalationPolicyRequest.cs
using HelpSphere.Domain.Enums;

namespace HelpSphere.Application.DTOs.Rules;

public record CreateEscalationLevelRequest(
    int DelayMinutesFromPreviousLevel, EscalationStepCondition Condition,
    EscalationRecipientType RecipientType, string RecipientValue);

public record CreateEscalationPolicyRequest(
    string Name, string? Description, int? CategoryId,
    bool RepeatEnabled, int RepeatCount, int RepeatWaitMinutes,
    List<CreateEscalationLevelRequest> Levels);