using HelpSphere.Domain.Entities;

namespace HelpSphere.Application.Interfaces.Persistence;

public interface IAgentProfileRepository
{
    Task<AgentProfile?> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task<AgentProfile?> GetByAgentIdAsync(string agentId, CancellationToken ct = default);
    Task<int> GetCountAsync(CancellationToken ct = default);
    Task<List<AgentProfile>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(AgentProfile profile, CancellationToken ct = default);
    void Update(AgentProfile profile);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}