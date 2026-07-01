// HelpSphere.Application/DTOs/Reports/StatisticsSummaryDto.cs
namespace HelpSphere.Application.DTOs.Reports;

public record StatusBreakdownItem(string StatusName, int Count, double Percentage);

public record StatisticsSummaryDto(
    int OpenCount, int ResolvedCount, int AnsweredCount, int UnansweredCount,
    int AssignedCount, int UnassignedCount, List<StatusBreakdownItem> StatusBreakdown);