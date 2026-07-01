// HelpSphere.Infrastructure/Persistence/Repositories/EscalationPolicyRepository.cs
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpSphere.Infrastructure.Persistence.Repositories;

public class EscalationPolicyRepository(AppDbContext context) : IEscalationPolicyRepository
{
    public Task<EscalationPolicy?> GetByIdAsync(int id, CancellationToken ct = default) =>
        context.EscalationPolicies.FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<EscalationPolicy?> GetByIdWithLevelsAsync(int id, CancellationToken ct = default) =>
        context.EscalationPolicies.Include(p => p.Levels).FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<List<EscalationPolicy>> GetAllAsync(CancellationToken ct = default) =>
        context.EscalationPolicies.Include(p => p.Levels).ToListAsync(ct);

    public Task<List<EscalationPolicy>> GetActiveWithLevelsAsync(CancellationToken ct = default) =>
        context.EscalationPolicies.Include(p => p.Levels).Where(p => p.IsActive).ToListAsync(ct);

    public async Task AddAsync(EscalationPolicy policy, CancellationToken ct = default) =>
        await context.EscalationPolicies.AddAsync(policy, ct);

    public void Update(EscalationPolicy policy) => context.EscalationPolicies.Update(policy);
    public void Remove(EscalationPolicy policy) => context.EscalationPolicies.Remove(policy);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}