// HelpSphere.Infrastructure/Persistence/Repositories/CustomFieldRepository.cs
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpSphere.Infrastructure.Persistence.Repositories;

public class CustomFieldRepository(AppDbContext context) : ICustomFieldRepository
{
    public Task<CustomField?> GetByIdAsync(int id, CancellationToken ct = default) =>
        context.CustomFields.FirstOrDefaultAsync(f => f.Id == id, ct);

    public Task<List<CustomField>> GetByCategoryIdAsync(int categoryId, CancellationToken ct = default) =>
        context.CustomFields.Where(f => f.CategoryId == categoryId).ToListAsync(ct);

    public async Task AddAsync(CustomField field, CancellationToken ct = default) =>
        await context.CustomFields.AddAsync(field, ct);

    public void Update(CustomField field) => context.CustomFields.Update(field);
    public void Remove(CustomField field) => context.CustomFields.Remove(field);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}