// HelpSphere.Infrastructure/Persistence/Repositories/TicketRepository.cs
using HelpSphere.Application.Common;
using HelpSphere.Application.DTOs.Tickets;
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpSphere.Infrastructure.Persistence.Repositories;

public class TicketRepository(AppDbContext context) : ITicketRepository
{
    public Task<Ticket?> GetByIdAsync(int id, CancellationToken ct = default) =>
        context.Tickets.FirstOrDefaultAsync(t => t.Id == id, ct);

    public Task<Ticket?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default) =>
        context.Tickets
            .Include(t => t.RaisedBy)
            .Include(t => t.Assignee)
            .Include(t => t.AssignedBy)
            .Include(t => t.Status)
            .Include(t => t.Priority)
            .Include(t => t.Category)
            .Include(t => t.Replies).ThenInclude(r => r.Author)
            .Include(t => t.Attachments)
            .Include(t => t.CustomFieldValues)
            .Include(t => t.Collaborators).ThenInclude(c => c.User)
            .FirstOrDefaultAsync(t => t.Id == id, ct);

    public Task<Ticket?> GetByTrackingIdAsync(string trackingId, CancellationToken ct = default) =>
        context.Tickets
            .Include(t => t.RaisedBy)
            .Include(t => t.Assignee)
            .Include(t => t.Status)
            .Include(t => t.Priority)
            .Include(t => t.Category)
            .Include(t => t.Replies).ThenInclude(r => r.Author)
            .FirstOrDefaultAsync(t => t.TrackingId == trackingId, ct);

    public async Task<List<Ticket>> GetAllForOverviewAsync(CancellationToken ct = default) =>
    await context.Tickets
        .Where(t => !t.IsDeleted)
        .Include(t => t.Replies)
        .ToListAsync(ct);
    public async Task<PagedResult<Ticket>> GetPagedAsync(TicketFilterParams filter, CancellationToken ct = default)
    {
        var query = context.Tickets
            .Include(t => t.RaisedBy)
            .Include(t => t.Assignee)
            .Include(t => t.Status)
            .Include(t => t.Priority)
            .Include(t => t.Replies).ThenInclude(r => r.Author)
            .AsQueryable();

        if (filter.StatusId.HasValue)
            query = query.Where(t => t.StatusId == filter.StatusId.Value);

        if (filter.PriorityId.HasValue)
            query = query.Where(t => t.PriorityId == filter.PriorityId.Value);

        if (filter.CategoryId.HasValue)
            query = query.Where(t => t.CategoryId == filter.CategoryId.Value);

        if (filter.AssigneeId.HasValue)
            query = query.Where(t => t.AssigneeId == filter.AssigneeId.Value);

        if (filter.RaisedByUserId.HasValue)
            query = query.Where(t => t.RaisedByUserId == filter.RaisedByUserId.Value);

        if (filter.UnassignedOnly == true)
            query = query.Where(t => t.AssigneeId == null);

        if (filter.OverdueOnly == true)
        {
            var now = DateTime.UtcNow;
            query = query.Where(t => t.DueDate.HasValue && t.ResolvedAt == null && t.DueDate.Value < now);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            query = query.Where(t => t.Subject.Contains(term) || t.TrackingId.Contains(term));
        }

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(t => t.UpdatedAt ?? t.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(ct);

        return new PagedResult<Ticket>
        {
            Items = items,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public Task<List<Ticket>> GetOverdueAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        return context.Tickets
            .Include(t => t.Replies)
            .Where(t => t.DueDate.HasValue && t.ResolvedAt == null && t.DueDate.Value < now)
            .ToListAsync(ct);
    }

    public Task<List<Ticket>> GetAllActiveAsync(CancellationToken ct = default) =>
        context.Tickets
            .Include(t => t.Replies)
            .Where(t => t.ResolvedAt == null)
            .ToListAsync(ct);

    public Task<List<Ticket>> GetByCategoryAsync(int categoryId, bool activeOnly, CancellationToken ct = default)
    {
        var query = context.Tickets.Include(t => t.Replies).Where(t => t.CategoryId == categoryId);

        if (activeOnly)
            query = query.Where(t => t.ResolvedAt == null);

        return query.ToListAsync(ct);
    }

    public Task<List<Ticket>> GetCreatedOrUpdatedBetweenAsync(
        DateTime fromDate, DateTime toDate, CancellationToken ct = default) =>
        context.Tickets
            .Include(t => t.Replies)
            .Where(t => t.CreatedAt >= fromDate && t.CreatedAt <= toDate)
            .ToListAsync(ct);

    public async Task AddAsync(Ticket ticket, CancellationToken ct = default) =>
        await context.Tickets.AddAsync(ticket, ct);

    public void Update(Ticket ticket) => context.Tickets.Update(ticket);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}