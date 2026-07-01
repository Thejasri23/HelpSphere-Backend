// HelpSphere.Infrastructure/Common/AgentIdGenerator.cs
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Application.Interfaces.Services;

namespace HelpSphere.Infrastructure.Common;

public class AgentIdGenerator(IAgentProfileRepository agentProfileRepository) : IAgentIdGenerator
{
    public async Task<string> GenerateNextAsync(CancellationToken ct = default)
    {
        var currentCount = await agentProfileRepository.GetCountAsync(ct);
        var nextNumber = currentCount + 1;
        return $"AGT-{nextNumber:D3}";
    }
}