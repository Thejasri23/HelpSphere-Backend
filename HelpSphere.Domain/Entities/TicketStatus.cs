// HelpSphere.Domain/Entities/TicketStatus.cs
using HelpSphere.Domain.Common;

namespace HelpSphere.Domain.Entities;

public class TicketStatus : BaseEntity
{
    public string Name { get; private set; } = default!;
    public string CssClassOrColor { get; private set; } = default!;
    public bool IsBuiltIn { get; private set; }
    public bool IsChangeableByCustomer { get; private set; }
    public bool IsResolvedState { get; private set; }
    public bool IsDefaultNew { get; private set; }
    public int DisplayOrder { get; private set; }

    private TicketStatus() { }

    public TicketStatus(string name, string cssClassOrColor, bool isBuiltIn,
        bool isChangeableByCustomer, bool isResolvedState, int displayOrder, bool isDefaultNew = false)
    {
        Name = Guard.NotEmpty(name, nameof(name));
        CssClassOrColor = Guard.NotEmpty(cssClassOrColor, nameof(cssClassOrColor));
        IsBuiltIn = isBuiltIn;
        IsChangeableByCustomer = isChangeableByCustomer;
        IsResolvedState = isResolvedState;
        IsDefaultNew = isDefaultNew;
        DisplayOrder = displayOrder;
    }

    public void Rename(string name) => Name = Guard.NotEmpty(name, nameof(name));
    public void SetColor(string cssClassOrColor) =>
        CssClassOrColor = Guard.NotEmpty(cssClassOrColor, nameof(cssClassOrColor));
}