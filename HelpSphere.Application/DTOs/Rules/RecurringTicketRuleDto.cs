// HelpSphere.Application/DTOs/Rules/RecurringTicketRuleDto.cs
using HelpSphere.Domain.Entities;
using HelpSphere.Domain.Enums;

namespace HelpSphere.Application.DTOs.Rules;

public record RecurringTicketRuleDto(
    int Id, string TicketTitle, RecurrenceFrequency Frequency, int CategoryId, int PriorityId,
    int? AssigneeId, bool IsActive, int HitCount, DateTime? LastRunAt, DateTime NextRunAt);