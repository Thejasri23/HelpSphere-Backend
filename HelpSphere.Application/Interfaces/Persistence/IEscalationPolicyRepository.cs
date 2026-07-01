// HelpSphere.Application/Interfaces/Persistence/IEscalationPolicyRepository.cs
using HelpSphere.Domain.Entities;

namespace HelpSphere.Application.Interfaces.Persistence;

public interface IEscalationPolicyRepository
{
    Task<EscalationPolicy?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<EscalationPolicy?> GetByIdWithLevelsAsync(int id, CancellationToken ct = default);
    Task<List<EscalationPolicy>> GetAllAsync(CancellationToken ct = default);
    Task<List<EscalationPolicy>> GetActiveWithLevelsAsync(CancellationToken ct = default);
    Task AddAsync(EscalationPolicy policy, CancellationToken ct = default);
    void Update(EscalationPolicy policy);
    void Remove(EscalationPolicy policy);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}