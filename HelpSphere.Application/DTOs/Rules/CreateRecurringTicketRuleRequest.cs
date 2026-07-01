// HelpSphere.Application/DTOs/Rules/CreateRecurringTicketRuleRequest.cs
using HelpSphere.Domain.Enums;

namespace HelpSphere.Application.DTOs.Rules;

public record CreateRecurringTicketRuleRequest(
    string TicketTitle, string TicketBody, RecurrenceFrequency Frequency,
    int CategoryId, int PriorityId, int? AssigneeId, DateTime NextRunAt);