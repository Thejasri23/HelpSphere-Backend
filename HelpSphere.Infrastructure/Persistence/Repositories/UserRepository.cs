// HelpSphere.Infrastructure/Persistence/Repositories/UserRepository.cs
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Domain.Entities;
using HelpSphere.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HelpSphere.Infrastructure.Persistence.Repositories;

public class UserRepository(AppDbContext context) : IUserRepository
{
    public Task<User?> GetByIdAsync(int id, CancellationToken ct = default) =>
        context.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default) =>
        context.Users.FirstOrDefaultAsync(u => u.Username == username, ct);

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        context.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

    public Task<List<User>> GetByRoleAsync(UserRole role, CancellationToken ct = default) =>
        context.Users.Where(u => u.Role == role).ToListAsync(ct);

    public Task<bool> ExistsByUsernameOrEmailAsync(string username, string email, CancellationToken ct = default) =>
        context.Users.AnyAsync(u => u.Username == username || u.Email == email, ct);

    public async Task AddAsync(User user, CancellationToken ct = default) =>
        await context.Users.AddAsync(user, ct);

    public void Update(User user) => context.Users.Update(user);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}