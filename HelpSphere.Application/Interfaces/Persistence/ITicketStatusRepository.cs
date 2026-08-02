// HelpSphere.Application/Interfaces/Persistence/ITicketStatusRepository.cs
using HelpSphere.Domain.Entities;

namespace HelpSphere.Application.Interfaces.Persistence;

public interface ITicketStatusRepository
{
    Task<TicketStatus?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<TicketStatus>> GetAllAsync(CancellationToken ct = default);
    Task<TicketStatus> GetDefaultNewStatusAsync(CancellationToken ct = default);
    Task<TicketStatus> GetResolvedStatusAsync(CancellationToken ct = default);
    Task<Dictionary<int, int>> GetTicketCountsByStatusAsync(CancellationToken ct = default);
    Task<TicketStatus?> GetByNameAsync(string name, CancellationToken ct = default);
    Task<bool> IsInUseAsync(int statusId, CancellationToken ct = default);
    Task AddAsync(TicketStatus status, CancellationToken ct = default);
    void Update(TicketStatus status);
    void Remove(TicketStatus status);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}