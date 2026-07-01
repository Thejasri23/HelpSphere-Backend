// HelpSphere.Application/Interfaces/Persistence/IEscalationTicketStateRepository.cs
using HelpSphere.Domain.Entities;

namespace HelpSphere.Application.Interfaces.Persistence;

public interface IEscalationTicketStateRepository
{
    Task<EscalationTicketState?> GetAsync(int ticketId, int policyId, CancellationToken ct = default);
    Task<Dictionary<int, EscalationTicketState>> GetByPolicyIdAsync(int policyId, CancellationToken ct = default);
    Task AddAsync(EscalationTicketState state, CancellationToken ct = default);
    void Update(EscalationTicketState state);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}