// HelpSphere.Application/DTOs/Reports/FirstReplyTimeReportDto.cs
namespace HelpSphere.Application.DTOs.Reports;

public record TimeBucket(string Label, double Percentage);

public record FirstReplyTimeReportDto(
    TimeSpan AverageTimeToFirstReply, List<TimeBucket> DistributionBuckets, List<TimeBucket> CumulativeWithinTimeframe);