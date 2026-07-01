// HelpSphere.Domain/Entities/TicketPriority.cs
using HelpSphere.Domain.Common;

namespace HelpSphere.Domain.Entities;

public class TicketPriority : BaseEntity
{
    public string Name { get; private set; } = default!;
    public string CssClassOrColor { get; private set; } = default!;
    public int Weight { get; private set; }
    public bool IsSelectableByCustomer { get; private set; }

    private TicketPriority() { }

    public TicketPriority(string name, string cssClassOrColor, int weight, bool isSelectableByCustomer)
    {
        Name = Guard.NotEmpty(name, nameof(name));
        CssClassOrColor = Guard.NotEmpty(cssClassOrColor, nameof(cssClassOrColor));
        Weight = weight;
        IsSelectableByCustomer = isSelectableByCustomer;
    }
}