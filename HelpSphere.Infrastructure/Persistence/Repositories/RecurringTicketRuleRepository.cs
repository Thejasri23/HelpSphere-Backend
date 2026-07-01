// HelpSphere.Infrastructure/Persistence/Repositories/RecurringTicketRuleRepository.cs
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpSphere.Infrastructure.Persistence.Repositories;

public class RecurringTicketRuleRepository(AppDbContext context) : IRecurringTicketRuleRepository
{
    public Task<RecurringTicketRule?> GetByIdAsync(int id, CancellationToken ct = default) =>
        context.RecurringTicketRules.FirstOrDefaultAsync(r => r.Id == id, ct);

    public Task<List<RecurringTicketRule>> GetAllAsync(CancellationToken ct = default) =>
        context.RecurringTicketRules.ToListAsync(ct);

    public Task<List<RecurringTicketRule>> GetDueToRunAsync(DateTime asOf, CancellationToken ct = default) =>
        context.RecurringTicketRules.Where(r => r.IsActive && r.NextRunAt <= asOf).ToListAsync(ct);

    public async Task AddAsync(RecurringTicketRule rule, CancellationToken ct = default) =>
        await context.RecurringTicketRules.AddAsync(rule, ct);

    public void Update(RecurringTicketRule rule) => context.RecurringTicketRules.Update(rule);
    public void Remove(RecurringTicketRule rule) => context.RecurringTicketRules.Remove(rule);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}