// HelpSphere.Application/Services/CustomFieldService.cs
using HelpSphere.Application.Common.Exceptions;
using HelpSphere.Application.Common.Mapping;
using HelpSphere.Application.DTOs.Lookups;
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Domain.Entities;
using HelpSphere.Domain.Enums;

namespace HelpSphere.Application.Services;

public class CustomFieldService(
    ICustomFieldRepository customFieldRepository,
    ITicketCategoryRepository categoryRepository)
{
    public async Task<List<CustomFieldDto>> GetAllAsync(CancellationToken ct = default)
    {
        var categories = await categoryRepository.GetAllAsync(ct);
        var allFields = new List<CustomFieldDto>();

        foreach (var category in categories)
        {
            var fields = await customFieldRepository.GetByCategoryIdAsync(category.Id, ct);
            allFields.AddRange(fields.Select(f => f.ToDto()));
        }

        return allFields;
    }

    public async Task<List<CustomFieldDto>> GetByCategoryAsync(int categoryId, CancellationToken ct = default)
    {
        var fields = await customFieldRepository.GetByCategoryIdAsync(categoryId, ct);
        return fields.Select(f => f.ToDto()).ToList();
    }

    public async Task<CustomFieldDto> CreateAsync(
        int categoryId, string fieldName, CustomFieldType type,
        bool isStaffOnly, bool isRequired, string? optionsCsv, CancellationToken ct = default)
    {
        var category = await categoryRepository.GetByIdWithCustomFieldsAsync(categoryId, ct)
            ?? throw new NotFoundException(nameof(TicketCategory), categoryId);

        var field = new CustomField(categoryId, fieldName, type, isStaffOnly, isRequired, optionsCsv);
        category.AddCustomField(field);

        categoryRepository.Update(category);
        await categoryRepository.SaveChangesAsync(ct);

        return field.ToDto();
    }

    public async Task<CustomFieldDto> UpdateAsync(
        int fieldId, string fieldName, bool isStaffOnly, bool isRequired,
        string? optionsCsv, CancellationToken ct = default)
    {
        var field = await customFieldRepository.GetByIdAsync(fieldId, ct)
            ?? throw new NotFoundException(nameof(CustomField), fieldId);

        field.Rename(fieldName);
        field.UpdateRequirements(isStaffOnly, isRequired);
        field.UpdateOptions(optionsCsv);

        customFieldRepository.Update(field);
        await customFieldRepository.SaveChangesAsync(ct);

        return field.ToDto();
    }

    public async Task DeleteAsync(int fieldId, CancellationToken ct = default)
    {
        var field = await customFieldRepository.GetByIdAsync(fieldId, ct)
            ?? throw new NotFoundException(nameof(CustomField), fieldId);

        customFieldRepository.Remove(field);
        await customFieldRepository.SaveChangesAsync(ct);
    }
}