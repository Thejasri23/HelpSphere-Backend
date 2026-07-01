// HelpSphere.Application/Interfaces/Persistence/IRecurringTicketRuleRepository.cs
using HelpSphere.Domain.Entities;

namespace HelpSphere.Application.Interfaces.Persistence;

public interface IRecurringTicketRuleRepository
{
    Task<RecurringTicketRule?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<RecurringTicketRule>> GetAllAsync(CancellationToken ct = default);
    Task<List<RecurringTicketRule>> GetDueToRunAsync(DateTime asOf, CancellationToken ct = default);
    Task AddAsync(RecurringTicketRule rule, CancellationToken ct = default);
    void Update(RecurringTicketRule rule);
    void Remove(RecurringTicketRule rule);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}