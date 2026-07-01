// HelpSphere.Infrastructure/Persistence/Repositories/TicketCategoryRepository.cs
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpSphere.Infrastructure.Persistence.Repositories;

public class TicketCategoryRepository(AppDbContext context) : ITicketCategoryRepository
{
    public Task<TicketCategory?> GetByIdAsync(int id, CancellationToken ct = default) =>
        context.TicketCategories.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<TicketCategory?> GetByIdWithCustomFieldsAsync(int id, CancellationToken ct = default) =>
        context.TicketCategories.Include(c => c.CustomFields).FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<List<TicketCategory>> GetAllAsync(CancellationToken ct = default) =>
        context.TicketCategories.Include(c => c.CustomFields).ToListAsync(ct);

    public async Task<Dictionary<int, int>> GetTicketCountsByCategoryAsync(CancellationToken ct = default) =>
        await context.Tickets
            .GroupBy(t => t.CategoryId)
            .Select(g => new { CategoryId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.CategoryId, x => x.Count, ct);

    public Task<bool> IsInUseAsync(int categoryId, CancellationToken ct = default) =>
        context.Tickets.AnyAsync(t => t.CategoryId == categoryId, ct);

    public async Task AddAsync(TicketCategory category, CancellationToken ct = default) =>
        await context.TicketCategories.AddAsync(category, ct);

    public void Update(TicketCategory category) => context.TicketCategories.Update(category);
    public void Remove(TicketCategory category) => context.TicketCategories.Remove(category);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}