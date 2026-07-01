// HelpSphere.Infrastructure/Persistence/Repositories/TicketPriorityRepository.cs
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpSphere.Infrastructure.Persistence.Repositories;

public class TicketPriorityRepository(AppDbContext context) : ITicketPriorityRepository
{
    public Task<TicketPriority?> GetByIdAsync(int id, CancellationToken ct = default) =>
        context.TicketPriorities.FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<List<TicketPriority>> GetAllAsync(CancellationToken ct = default) =>
        context.TicketPriorities.ToListAsync(ct);

    public async Task<Dictionary<int, int>> GetTicketCountsByPriorityAsync(CancellationToken ct = default) =>
        await context.Tickets
            .GroupBy(t => t.PriorityId)
            .Select(g => new { PriorityId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.PriorityId, x => x.Count, ct);

    public Task<bool> IsInUseAsync(int priorityId, CancellationToken ct = default) =>
        context.Tickets.AnyAsync(t => t.PriorityId == priorityId, ct);

    public async Task AddAsync(TicketPriority priority, CancellationToken ct = default) =>
        await context.TicketPriorities.AddAsync(priority, ct);

    public void Update(TicketPriority priority) => context.TicketPriorities.Update(priority);
    public void Remove(TicketPriority priority) => context.TicketPriorities.Remove(priority);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}