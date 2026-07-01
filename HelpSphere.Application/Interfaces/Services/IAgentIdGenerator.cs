// HelpSphere.Application/Interfaces/Services/IAgentIdGenerator.cs
namespace HelpSphere.Application.Interfaces.Services;

public interface IAgentIdGenerator
{
    Task<string> GenerateNextAsync(CancellationToken ct = default);
}