// HelpSphere.Application/Interfaces/Persistence/ICustomFieldRepository.cs
using HelpSphere.Domain.Entities;

namespace HelpSphere.Application.Interfaces.Persistence;

public interface ICustomFieldRepository
{
    Task<CustomField?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<CustomField>> GetByCategoryIdAsync(int categoryId, CancellationToken ct = default);
    Task AddAsync(CustomField field, CancellationToken ct = default);
    void Update(CustomField field);
    void Remove(CustomField field);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}