// HelpSphere.Infrastructure/Persistence/Repositories/EscalationTicketStateRepository.cs
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpSphere.Infrastructure.Persistence.Repositories;

public class EscalationTicketStateRepository(AppDbContext context) : IEscalationTicketStateRepository
{
    public Task<EscalationTicketState?> GetAsync(int ticketId, int policyId, CancellationToken ct = default) =>
        context.EscalationTicketStates
            .FirstOrDefaultAsync(s => s.TicketId == ticketId && s.EscalationPolicyId == policyId, ct);

    public async Task<Dictionary<int, EscalationTicketState>> GetByPolicyIdAsync(int policyId, CancellationToken ct = default) =>
        await context.EscalationTicketStates
            .Where(s => s.EscalationPolicyId == policyId)
            .ToDictionaryAsync(s => s.TicketId, ct);

    public async Task AddAsync(EscalationTicketState state, CancellationToken ct = default) =>
        await context.EscalationTicketStates.AddAsync(state, ct);

    public void Update(EscalationTicketState state) => context.EscalationTicketStates.Update(state);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}