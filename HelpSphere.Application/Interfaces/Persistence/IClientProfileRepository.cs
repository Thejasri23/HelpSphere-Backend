// HelpSphere.Application/Interfaces/Persistence/IClientProfileRepository.cs
using HelpSphere.Domain.Entities;

namespace HelpSphere.Application.Interfaces.Persistence;

public interface IClientProfileRepository
{
    Task<ClientProfile?> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task AddAsync(ClientProfile profile, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}