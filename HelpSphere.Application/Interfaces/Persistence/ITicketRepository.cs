// HelpSphere.Application/Interfaces/Persistence/ITicketRepository.cs
using HelpSphere.Application.Common;
using HelpSphere.Application.DTOs.Tickets;
using HelpSphere.Domain.Entities;

namespace HelpSphere.Application.Interfaces.Persistence;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Ticket?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
    Task<Ticket?> GetByTrackingIdAsync(string trackingId, CancellationToken ct = default);
    Task<PagedResult<Ticket>> GetPagedAsync(TicketFilterParams filter, CancellationToken ct = default);
    Task<List<Ticket>> GetOverdueAsync(CancellationToken ct = default);
    Task<List<Ticket>> GetAllActiveAsync(CancellationToken ct = default);
    Task<List<Ticket>> GetByCategoryAsync(int categoryId, bool activeOnly, CancellationToken ct = default);
    Task<List<Ticket>> GetCreatedOrUpdatedBetweenAsync(DateTime fromDate, DateTime toDate, CancellationToken ct = default);
    Task AddAsync(Ticket ticket, CancellationToken ct = default);
    Task<List<Ticket>> GetAllForOverviewAsync(CancellationToken ct = default);
    void Update(Ticket ticket);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}