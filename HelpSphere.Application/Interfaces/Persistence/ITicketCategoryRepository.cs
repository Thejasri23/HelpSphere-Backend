// HelpSphere.Application/Interfaces/Persistence/ITicketCategoryRepository.cs
using HelpSphere.Domain.Entities;

namespace HelpSphere.Application.Interfaces.Persistence;

public interface ITicketCategoryRepository
{
    Task<TicketCategory?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<TicketCategory?> GetByIdWithCustomFieldsAsync(int id, CancellationToken ct = default);
    Task<List<TicketCategory>> GetAllAsync(CancellationToken ct = default);
    Task<Dictionary<int, int>> GetTicketCountsByCategoryAsync(CancellationToken ct = default);
    Task<bool> IsInUseAsync(int categoryId, CancellationToken ct = default);
    Task AddAsync(TicketCategory category, CancellationToken ct = default);
    void Update(TicketCategory category);
    void Remove(TicketCategory category);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}