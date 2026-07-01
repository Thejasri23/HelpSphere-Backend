// HelpSphere.Application/DTOs/Rules/EscalationLevelDto.cs
using HelpSphere.Domain.Enums;

namespace HelpSphere.Application.DTOs.Rules;

public record EscalationLevelDto(
    int Id, int LevelOrder, int DelayMinutesFromPreviousLevel,
    EscalationStepCondition Condition, EscalationRecipientType RecipientType, string RecipientValue);