// HelpSphere.Application/Services/RecurringTicketRuleService.cs
using HelpSphere.Application.Common.Exceptions;
using HelpSphere.Application.DTOs.Rules;
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Application.Interfaces.Services;
using HelpSphere.Domain.Entities;
using HelpSphere.Domain.Enums;

namespace HelpSphere.Application.Services;

public class RecurringTicketRuleService(
    IRecurringTicketRuleRepository ruleRepository,
    ITicketRepository ticketRepository,
    ITicketStatusRepository statusRepository,
    ITrackingIdGenerator trackingIdGenerator,
    IDateTimeProvider dateTimeProvider)
{
    public async Task<List<RecurringTicketRuleDto>> GetAllAsync(CancellationToken ct = default)
    {
        var rules = await ruleRepository.GetAllAsync(ct);
        return rules.Select(ToDto).ToList();
    }

    public async Task<RecurringTicketRuleDto> CreateAsync(
        CreateRecurringTicketRuleRequest request, CancellationToken ct = default)
    {
        var rule = new RecurringTicketRule(
            request.TicketTitle, request.TicketBody, request.Frequency,
            request.CategoryId, request.PriorityId, request.NextRunAt, request.AssigneeId);

        await ruleRepository.AddAsync(rule, ct);
        await ruleRepository.SaveChangesAsync(ct);

        return ToDto(rule);
    }

    public async Task SetActiveAsync(int ruleId, bool isActive, CancellationToken ct = default)
    {
        var rule = await ruleRepository.GetByIdAsync(ruleId, ct)
            ?? throw new NotFoundException(nameof(RecurringTicketRule), ruleId);

        if (isActive) rule.Activate(); else rule.Deactivate();

        ruleRepository.Update(rule);
        await ruleRepository.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int ruleId, CancellationToken ct = default)
    {
        var rule = await ruleRepository.GetByIdAsync(ruleId, ct)
            ?? throw new NotFoundException(nameof(RecurringTicketRule), ruleId);

        ruleRepository.Remove(rule);
        await ruleRepository.SaveChangesAsync(ct);
    }

    public async Task ProcessDueRulesAsync(int systemUserId, CancellationToken ct = default)
    {
        var now = dateTimeProvider.UtcNow;
        var dueRules = await ruleRepository.GetDueToRunAsync(now, ct);
        if (dueRules.Count == 0) return;

        var newStatus = await statusRepository.GetDefaultNewStatusAsync(ct);

        foreach (var rule in dueRules)
        {
            var ticket = new Ticket(
                trackingIdGenerator.Generate(), rule.TicketTitle, TicketSource.StaffCreated,
                raisedByUserId: systemUserId, statusId: newStatus.Id,
                priorityId: rule.PriorityId, categoryId: rule.CategoryId);

            ticket.AddReply(systemUserId, rule.TicketBody, isStaffReply: true);

            if (rule.AssigneeId.HasValue)
                ticket.AssignTo(rule.AssigneeId.Value, systemUserId);

            await ticketRepository.AddAsync(ticket, ct);

            rule.RecordRun(now, ComputeNextRun(rule.Frequency, now));
            ruleRepository.Update(rule);
        }

        await ticketRepository.SaveChangesAsync(ct);
        await ruleRepository.SaveChangesAsync(ct);
    }

    private static DateTime ComputeNextRun(RecurrenceFrequency frequency, DateTime from) => frequency switch
    {
        RecurrenceFrequency.Daily => from.AddDays(1),
        RecurrenceFrequency.Weekly => from.AddDays(7),
        RecurrenceFrequency.Monthly => from.AddMonths(1),
        _ => from.AddDays(1)
    };

    private static RecurringTicketRuleDto ToDto(RecurringTicketRule r) => new(
        r.Id, r.TicketTitle, r.Frequency, r.CategoryId, r.PriorityId, r.AssigneeId,
        r.IsActive, r.HitCount, r.LastRunAt, r.NextRunAt);
}