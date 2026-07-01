// HelpSphere.Application/DTOs/Reports/ResolutionTimeReportDto.cs
namespace HelpSphere.Application.DTOs.Reports;

public record ResolutionTimeReportDto(
    TimeSpan AverageTimeToResolve, List<TimeBucket> DistributionBuckets, List<TimeBucket> CumulativeWithinTimeframe,
    int TotalStaffReplies, int TicketsRepliedTo, int TicketsResolvedWithoutReply, double AverageRepliesPerTicket);