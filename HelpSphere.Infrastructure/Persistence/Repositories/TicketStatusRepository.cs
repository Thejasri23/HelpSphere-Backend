// HelpSphere.Infrastructure/Persistence/Repositories/TicketStatusRepository.cs
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpSphere.Infrastructure.Persistence.Repositories;

public class TicketStatusRepository(AppDbContext context) : ITicketStatusRepository
{
    public Task<TicketStatus?> GetByIdAsync(int id, CancellationToken ct = default) =>
        context.TicketStatuses.FirstOrDefaultAsync(s => s.Id == id, ct);

    public Task<List<TicketStatus>> GetAllAsync(CancellationToken ct = default) =>
        context.TicketStatuses.ToListAsync(ct);

    public Task<TicketStatus?> GetByNameAsync(string name, CancellationToken ct = default) =>
    context.TicketStatuses.FirstOrDefaultAsync(s => s.Name == name, ct);

    public async Task<TicketStatus> GetDefaultNewStatusAsync(CancellationToken ct = default) =>
        await context.TicketStatuses.FirstOrDefaultAsync(s => s.IsDefaultNew, ct)
            ?? throw new InvalidOperationException(
                "No TicketStatus is marked IsDefaultNew. Exactly one built-in status must carry this flag — check seeding.");

    public async Task<TicketStatus> GetResolvedStatusAsync(CancellationToken ct = default) =>
        await context.TicketStatuses.FirstOrDefaultAsync(s => s.IsBuiltIn && s.IsResolvedState, ct)
            ?? throw new InvalidOperationException(
                "No built-in TicketStatus has IsResolvedState=true. Check seeding.");

    public async Task<Dictionary<int, int>> GetTicketCountsByStatusAsync(CancellationToken ct = default) =>
        await context.Tickets
            .GroupBy(t => t.StatusId)
            .Select(g => new { StatusId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.StatusId, x => x.Count, ct);

    public Task<bool> IsInUseAsync(int statusId, CancellationToken ct = default) =>
        context.Tickets.AnyAsync(t => t.StatusId == statusId, ct);

    public async Task AddAsync(TicketStatus status, CancellationToken ct = default) =>
        await context.TicketStatuses.AddAsync(status, ct);

    public void Update(TicketStatus status) => context.TicketStatuses.Update(status);
    public void Remove(TicketStatus status) => context.TicketStatuses.Remove(status);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}