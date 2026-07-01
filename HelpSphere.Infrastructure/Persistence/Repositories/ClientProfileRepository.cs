// HelpSphere.Infrastructure/Persistence/Repositories/ClientProfileRepository.cs
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpSphere.Infrastructure.Persistence.Repositories;

public class ClientProfileRepository(AppDbContext context) : IClientProfileRepository
{
    public Task<ClientProfile?> GetByUserIdAsync(int userId, CancellationToken ct = default) =>
        context.ClientProfiles.FirstOrDefaultAsync(c => c.UserId == userId, ct);

    public async Task AddAsync(ClientProfile profile, CancellationToken ct = default) =>
        await context.ClientProfiles.AddAsync(profile, ct);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}