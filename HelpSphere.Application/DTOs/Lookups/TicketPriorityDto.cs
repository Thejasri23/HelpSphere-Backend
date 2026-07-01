// HelpSphere.Application/DTOs/Lookups/TicketPriorityDto.cs
namespace HelpSphere.Application.DTOs.Lookups;

public record TicketPriorityDto(
    int Id, string Name, string CssClassOrColor, int Weight, bool IsSelectableByCustomer, int TicketCount);