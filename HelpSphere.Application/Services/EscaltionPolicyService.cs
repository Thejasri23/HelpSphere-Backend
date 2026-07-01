// HelpSphere.Application/Services/EscalationPolicyService.cs
using HelpSphere.Application.Common.Exceptions;
using HelpSphere.Application.DTOs.Rules;
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Application.Interfaces.Services;
using HelpSphere.Domain.Entities;
using HelpSphere.Domain.Enums;

namespace HelpSphere.Application.Services;

public class EscalationPolicyService(
    IEscalationPolicyRepository policyRepository,
    IEscalationTicketStateRepository ticketStateRepository,
    ITicketRepository ticketRepository,
    INotificationService notificationService,
    IDateTimeProvider dateTimeProvider)
{
    public async Task<List<EscalationPolicyDto>> GetAllAsync(CancellationToken ct = default)
    {
        var policies = await policyRepository.GetAllAsync(ct);
        return policies.Select(ToDto).ToList();
    }

    public async Task<EscalationPolicyDto> CreateAsync(CreateEscalationPolicyRequest request, CancellationToken ct = default)
    {
        var policy = new EscalationPolicy(
            request.Name, request.Description, request.CategoryId,
            request.RepeatEnabled, request.RepeatCount, request.RepeatWaitMinutes);

        foreach (var level in request.Levels)
            policy.AddLevel(level.DelayMinutesFromPreviousLevel, level.Condition, level.RecipientType, level.RecipientValue);

        await policyRepository.AddAsync(policy, ct);
        await policyRepository.SaveChangesAsync(ct);

        return ToDto(policy);
    }

    public async Task SetActiveAsync(int policyId, bool isActive, CancellationToken ct = default)
    {
        var policy = await policyRepository.GetByIdAsync(policyId, ct)
            ?? throw new NotFoundException(nameof(EscalationPolicy), policyId);

        if (isActive) policy.Activate(); else policy.Deactivate();

        policyRepository.Update(policy);
        await policyRepository.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int policyId, CancellationToken ct = default)
    {
        var policy = await policyRepository.GetByIdAsync(policyId, ct)
            ?? throw new NotFoundException(nameof(EscalationPolicy), policyId);

        policyRepository.Remove(policy);
        await policyRepository.SaveChangesAsync(ct);
    }

    public async Task ProcessActivePoliciesAsync(int systemUserId, CancellationToken ct = default)
    {
        var activePolicies = await policyRepository.GetActiveWithLevelsAsync(ct);
        if (activePolicies.Count == 0) return;

        var now = dateTimeProvider.UtcNow;

        foreach (var policy in activePolicies)
        {
            var orderedLevels = policy.Levels.OrderBy(l => l.LevelOrder).ToList();
            if (orderedLevels.Count == 0) continue;

            var candidateTickets = policy.CategoryId.HasValue
                ? await ticketRepository.GetByCategoryAsync(policy.CategoryId.Value, activeOnly: true, ct)
                : await ticketRepository.GetAllActiveAsync(ct);

            var statesByTicket = await ticketStateRepository.GetByPolicyIdAsync(policy.Id, ct);

            foreach (var ticket in candidateTickets)
            {
                var state = statesByTicket.GetValueOrDefault(ticket.Id);

                if (state is null)
                {
                    state = new EscalationTicketState(ticket.Id, policy.Id, ticket.CreatedAt);
                    await ticketStateRepository.AddAsync(state, ct);
                }

                await AdvanceTicketThroughLevelsAsync(policy, orderedLevels, ticket, state, now, ct);
            }
        }

        await ticketStateRepository.SaveChangesAsync(ct);
    }

    private async Task AdvanceTicketThroughLevelsAsync(
        EscalationPolicy policy, List<EscalationLevel> orderedLevels, Ticket ticket,
        EscalationTicketState state, DateTime now, CancellationToken ct)
    {
        var nextLevelIndex = state.LastLevelFired;
        if (nextLevelIndex >= orderedLevels.Count)
        {
            if (!policy.RepeatEnabled) return;

            var sinceLastFired = now - state.LastFiredAt;
            if (sinceLastFired < TimeSpan.FromMinutes(policy.RepeatWaitMinutes)) return;
            if (state.RepeatCycleCount >= policy.RepeatCount) return;

            state.ResetForRepeatCycle(now);
            nextLevelIndex = 0;
        }

        var level = orderedLevels[nextLevelIndex];

        var elapsedSincePrevious = now - state.LastFiredAt;
        if (elapsedSincePrevious < TimeSpan.FromMinutes(level.DelayMinutesFromPreviousLevel))
            return;

        if (!ConditionStillHolds(level.Condition, ticket))
            return;

        await NotifyRecipientAsync(level, ticket, ct);

        state.AdvanceToLevel(level.LevelOrder, now);
    }

    private static bool ConditionStillHolds(EscalationStepCondition condition, Ticket ticket) => condition switch
    {
        EscalationStepCondition.NotResolved => ticket.ResolvedAt is null,
        EscalationStepCondition.NotAssigned => ticket.AssigneeId is null,
        EscalationStepCondition.NoStaffReplyYet => !ticket.Replies.Any(r => r.IsStaffReply),
        _ => false
    };

    private async Task NotifyRecipientAsync(EscalationLevel level, Ticket ticket, CancellationToken ct)
    {
        var payload = new { ticket.Id, ticket.TrackingId, ticket.Subject, LevelOrder = level.LevelOrder };

        if (level.RecipientType == EscalationRecipientType.Role)
        {
            await notificationService.NotifyRoleAsync(level.RecipientValue, "EscalationLevelTriggered", payload, ct);
        }
        else if (int.TryParse(level.RecipientValue, out var userId))
        {
            await notificationService.NotifyUserAsync(userId, "EscalationLevelTriggered", payload, ct);
        }
    }

    private static EscalationPolicyDto ToDto(EscalationPolicy p) => new(
        p.Id, p.Name, p.Description, p.IsActive, p.CategoryId,
        p.RepeatEnabled, p.RepeatCount, p.RepeatWaitMinutes,
        p.Levels.OrderBy(l => l.LevelOrder)
            .Select(l => new EscalationLevelDto(l.Id, l.LevelOrder, l.DelayMinutesFromPreviousLevel,
                l.Condition, l.RecipientType, l.RecipientValue))
            .ToList());
}