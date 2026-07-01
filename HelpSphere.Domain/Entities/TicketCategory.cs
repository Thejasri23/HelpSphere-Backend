// HelpSphere.Domain/Entities/TicketCategory.cs
using HelpSphere.Domain.Common;

namespace HelpSphere.Domain.Entities;

public class TicketCategory : BaseEntity
{
    public string Name { get; private set; } = default!;
    public int? DefaultPriorityId { get; private set; }
    public bool AutoAssign { get; private set; }
    public int? DefaultDueDateDays { get; private set; }
    public bool IsPublic { get; private set; } = true;

    private readonly List<CustomField> _customFields = [];
    public IReadOnlyCollection<CustomField> CustomFields => _customFields.AsReadOnly();

    private TicketCategory() { }

    public TicketCategory(string name, bool isPublic, int? defaultPriorityId = null,
        bool autoAssign = false, int? defaultDueDateDays = null)
    {
        Name = Guard.NotEmpty(name, nameof(name));
        IsPublic = isPublic;
        DefaultPriorityId = defaultPriorityId;
        AutoAssign = autoAssign;
        DefaultDueDateDays = defaultDueDateDays;
    }

    public void AddCustomField(CustomField field) => _customFields.Add(field);
}