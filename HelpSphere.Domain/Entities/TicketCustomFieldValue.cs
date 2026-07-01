// HelpSphere.Domain/Entities/TicketCustomFieldValue.cs
using HelpSphere.Domain.Common;

namespace HelpSphere.Domain.Entities;

public class TicketCustomFieldValue : BaseEntity
{
    public int TicketId { get; private set; }
    public int CustomFieldId { get; private set; }
    public string Value { get; private set; } = default!;

    private TicketCustomFieldValue() { }

    internal TicketCustomFieldValue(int ticketId, int customFieldId, string value)
    {
        TicketId = ticketId;
        CustomFieldId = customFieldId;
        Value = value ?? string.Empty;
    }

    internal void UpdateValue(string value) => Value = value ?? string.Empty;
}