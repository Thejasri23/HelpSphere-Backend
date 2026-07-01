// HelpSphere.Application/Interfaces/Persistence/ITicketPriorityRepository.cs
using HelpSphere.Domain.Entities;

namespace HelpSphere.Application.Interfaces.Persistence;

public interface ITicketPriorityRepository
{
    Task<TicketPriority?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<TicketPriority>> GetAllAsync(CancellationToken ct = default);
    Task<Dictionary<int, int>> GetTicketCountsByPriorityAsync(CancellationToken ct = default);
    Task<bool> IsInUseAsync(int priorityId, CancellationToken ct = default);
    Task AddAsync(TicketPriority priority, CancellationToken ct = default);
    void Update(TicketPriority priority);
    void Remove(TicketPriority priority);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}