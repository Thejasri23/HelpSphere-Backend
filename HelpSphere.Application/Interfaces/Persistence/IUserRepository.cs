// HelpSphere.Application/Interfaces/Persistence/IUserRepository.cs
using HelpSphere.Domain.Entities;
using HelpSphere.Domain.Enums;

namespace HelpSphere.Application.Interfaces.Persistence;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<List<User>> GetByRoleAsync(UserRole role, CancellationToken ct = default);
    Task<bool> ExistsByUsernameOrEmailAsync(string username, string email, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
    void Update(User user);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}