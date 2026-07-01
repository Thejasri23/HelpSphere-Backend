// HelpSphere.Application/DTOs/Lookups/CustomFieldDto.cs
using HelpSphere.Domain.Enums;

namespace HelpSphere.Application.DTOs.Lookups;

public record CustomFieldDto(
    int Id, int CategoryId, string FieldName, CustomFieldType Type,
    bool IsStaffOnly, bool IsRequired, string? OptionsCsv);