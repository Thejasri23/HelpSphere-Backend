// HelpSphere.Application/DTOs/Lookups/TicketStatusDto.cs
namespace HelpSphere.Application.DTOs.Lookups;

public record TicketStatusDto(
    int Id, string Name, string CssClassOrColor, bool IsBuiltIn,
    bool IsChangeableByCustomer, bool IsResolvedState, int DisplayOrder, int TicketCount);