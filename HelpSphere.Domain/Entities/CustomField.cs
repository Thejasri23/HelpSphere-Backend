// HelpSphere.Domain/Entities/CustomField.cs
using HelpSphere.Domain.Common;
using HelpSphere.Domain.Enums;

namespace HelpSphere.Domain.Entities;

public class CustomField : BaseEntity
{
    public int CategoryId { get; private set; }
    public string FieldName { get; private set; } = default!;
    public CustomFieldType Type { get; private set; }
    public bool IsStaffOnly { get; private set; }
    public bool IsRequired { get; private set; }
    public string? OptionsCsv { get; private set; }

    private CustomField() { }

    public CustomField(int categoryId, string fieldName, CustomFieldType type, bool isStaffOnly,
        bool isRequired, string? optionsCsv = null)
    {
        CategoryId = categoryId;
        FieldName = Guard.NotEmpty(fieldName, nameof(fieldName));
        Type = type;
        IsStaffOnly = isStaffOnly;
        IsRequired = isRequired;
        OptionsCsv = optionsCsv;
    }

    public void Rename(string fieldName) => FieldName = Guard.NotEmpty(fieldName, nameof(fieldName));

    public void UpdateRequirements(bool isStaffOnly, bool isRequired)
    {
        IsStaffOnly = isStaffOnly;
        IsRequired = isRequired;
    }

    public void UpdateOptions(string? optionsCsv) => OptionsCsv = optionsCsv;
}