// HelpSphere.Application/DTOs/Lookups/TicketCategoryDto.cs
namespace HelpSphere.Application.DTOs.Lookups;

public record TicketCategoryDto(
    int Id, string Name, bool IsPublic, int? DefaultPriorityId,
    bool AutoAssign, int? DefaultDueDateDays, int TicketCount, List<CustomFieldDto> CustomFields);