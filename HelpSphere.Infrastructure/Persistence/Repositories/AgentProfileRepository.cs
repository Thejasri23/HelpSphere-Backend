// HelpSphere.Infrastructure/Persistence/Repositories/AgentProfileRepository.cs
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpSphere.Infrastructure.Persistence.Repositories;

public class AgentProfileRepository(AppDbContext context) : IAgentProfileRepository
{
    public Task<AgentProfile?> GetByUserIdAsync(int userId, CancellationToken ct = default) =>
        context.AgentProfiles.FirstOrDefaultAsync(a => a.UserId == userId, ct);

    public Task<AgentProfile?> GetByAgentIdAsync(string agentId, CancellationToken ct = default) =>
        context.AgentProfiles.FirstOrDefaultAsync(a => a.AgentId == agentId, ct);

    public Task<int> GetCountAsync(CancellationToken ct = default) =>
        context.AgentProfiles.CountAsync(ct);

    public async Task AddAsync(AgentProfile profile, CancellationToken ct = default) =>
        await context.AgentProfiles.AddAsync(profile, ct);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}