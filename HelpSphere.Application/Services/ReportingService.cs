// HelpSphere.Application/Services/ReportingService.cs
using HelpSphere.Application.DTOs.Reports;
using HelpSphere.Application.Interfaces.Persistence;

namespace HelpSphere.Application.Services;

public class ReportingService(
    ITicketRepository ticketRepository,
    ITicketStatusRepository statusRepository)
{
    public async Task<TicketsPerDayReportDto> GetTicketsPerDayAsync(
        DateTime fromDate, DateTime toDate, CancellationToken ct = default)
    {
        var tickets = await ticketRepository.GetCreatedOrUpdatedBetweenAsync(fromDate, toDate, ct);

        var rows = new List<TicketsPerDayRow>();
        for (var day = fromDate.Date; day <= toDate.Date; day = day.AddDays(1))
        {
            var newCount = tickets.Count(t => t.CreatedAt.Date == day);
            var resolvedCount = tickets.Count(t => t.ResolvedAt?.Date == day);
            var openCount = tickets.Count(t => t.CreatedAt.Date <= day && t.ResolvedAt is null);
            var timeWorked = TimeSpan.FromTicks(
                tickets.Where(t => t.CreatedAt.Date == day).Sum(t => t.TimeWorked.Ticks));

            rows.Add(new TicketsPerDayRow(day, newCount, openCount, resolvedCount, timeWorked));
        }

        return new TicketsPerDayReportDto(
            fromDate, toDate,
            TotalNew: rows.Sum(r => r.NewTickets),
            TotalOpen: rows.Sum(r => r.Open),
            TotalResolved: rows.Sum(r => r.Resolved),
            TotalTimeWorked: TimeSpan.FromTicks(rows.Sum(r => r.TimeWorked.Ticks)),
            rows);
    }
    // Always-current snapshot — deliberately NOT date-filtered, unlike GetStatisticsSummaryAsync,
    // so these numbers reflect the true current state regardless of which date range is selected.
    public async Task<TicketOverviewDto> GetOverviewAsync(CancellationToken ct = default)
    {
        var tickets = await ticketRepository.GetAllForOverviewAsync(ct);

        var openCount = tickets.Count(t => t.ResolvedAt is null);
        var resolvedAwaitingCloseCount = tickets.Count(t => t.ResolvedAt is not null && t.ClosedAt is null);
        var closedCount = tickets.Count(t => t.ClosedAt is not null);
        var unansweredCount = tickets.Count(t => t.ResolvedAt is null && !t.Replies.Any(r => r.IsStaffReply));
        var unassignedCount = tickets.Count(t => t.ResolvedAt is null && t.AssigneeId is null);

        return new TicketOverviewDto(
            tickets.Count, openCount, resolvedAwaitingCloseCount, closedCount,
            unansweredCount, unassignedCount);
    }
    public async Task<StatisticsSummaryDto> GetStatisticsSummaryAsync(
        DateTime fromDate, DateTime toDate, int? categoryId, int? userId, CancellationToken ct = default)
    {
        var tickets = await ticketRepository.GetCreatedOrUpdatedBetweenAsync(fromDate, toDate, ct);

        if (categoryId.HasValue)
            tickets = tickets.Where(t => t.CategoryId == categoryId.Value).ToList();
        if (userId.HasValue)
            tickets = tickets.Where(t => t.AssigneeId == userId.Value || t.RaisedByUserId == userId.Value).ToList();

        var openCount = tickets.Count(t => t.ResolvedAt is null);
        var resolvedCount = tickets.Count(t => t.ResolvedAt is not null);

        var answeredCount = tickets.Count(t => t.ResolvedAt is null && t.Replies.Any(r => r.IsStaffReply));
        var unansweredCount = openCount - answeredCount;

        var assignedCount = tickets.Count(t => t.ResolvedAt is null && t.AssigneeId.HasValue);
        var unassignedCount = openCount - assignedCount;

        var statuses = await statusRepository.GetAllAsync(ct);
        var statusBreakdown = statuses
            .Select(s =>
            {
                var count = tickets.Count(t => t.StatusId == s.Id && t.ResolvedAt is null);
                var pct = openCount == 0 ? 0 : Math.Round(count * 100.0 / openCount, 1);
                return new StatusBreakdownItem(s.Name, count, pct);
            })
            .Where(item => item.Count > 0)
            .ToList();

        return new StatisticsSummaryDto(
            openCount, resolvedCount, answeredCount, unansweredCount,
            assignedCount, unassignedCount, statusBreakdown);
    }

    public async Task<FirstReplyTimeReportDto> GetFirstReplyTimeReportAsync(
        DateTime fromDate, DateTime toDate, CancellationToken ct = default)
    {
        var tickets = await ticketRepository.GetCreatedOrUpdatedBetweenAsync(fromDate, toDate, ct);

        var pairs = tickets
            .Select(t => new
            {
                Ticket = t,
                FirstStaffReply = t.Replies.Where(r => r.IsStaffReply).OrderBy(r => r.CreatedAt).FirstOrDefault()
            })
            .Where(x => x.FirstStaffReply is not null)
            .Select(x => x.FirstStaffReply!.CreatedAt - x.Ticket.CreatedAt)
            .ToList();

        var avg = pairs.Count == 0
            ? TimeSpan.Zero
            : TimeSpan.FromTicks((long)pairs.Average(ts => ts.Ticks));

        var buckets = BuildTimeBuckets(pairs);
        var cumulative = BuildCumulativeBuckets(buckets);

        return new FirstReplyTimeReportDto(avg, buckets, cumulative);
    }

    public async Task<ResolutionTimeReportDto> GetResolutionTimeReportAsync(
        DateTime fromDate, DateTime toDate, CancellationToken ct = default)
    {
        var tickets = await ticketRepository.GetCreatedOrUpdatedBetweenAsync(fromDate, toDate, ct);
        var resolved = tickets.Where(t => t.ResolvedAt.HasValue).ToList();

        var resolutionTimes = resolved.Select(t => t.ResolvedAt!.Value - t.CreatedAt).ToList();

        var avg = resolutionTimes.Count == 0
            ? TimeSpan.Zero
            : TimeSpan.FromTicks((long)resolutionTimes.Average(ts => ts.Ticks));

        var buckets = BuildTimeBuckets(resolutionTimes);
        var cumulative = BuildCumulativeBuckets(buckets);

        var staffReplies = tickets.SelectMany(t => t.Replies.Where(r => r.IsStaffReply)).Count();
        var ticketsRepliedTo = tickets.Count(t => t.Replies.Any(r => r.IsStaffReply));
        var resolvedWithoutReply = resolved.Count(t => !t.Replies.Any(r => r.IsStaffReply));
        var avgRepliesPerTicket = tickets.Count == 0 ? 0 : Math.Round(staffReplies / (double)tickets.Count, 1);

        return new ResolutionTimeReportDto(
            avg, buckets, cumulative, staffReplies, ticketsRepliedTo, resolvedWithoutReply, avgRepliesPerTicket);
    }

    private static readonly (string Label, TimeSpan Threshold)[] BucketThresholds =
    [
        ("30 minutes", TimeSpan.FromMinutes(30)),
        ("1 hour", TimeSpan.FromHours(1)),
        ("2 hours", TimeSpan.FromHours(2)),
        ("4 hours", TimeSpan.FromHours(4)),
        ("1 day", TimeSpan.FromDays(1)),
        ("2 days", TimeSpan.FromDays(2)),
        ("3 days", TimeSpan.FromDays(3)),
        ("1 week", TimeSpan.FromDays(7)),
    ];

    private static List<TimeBucket> BuildTimeBuckets(List<TimeSpan> durations)
    {
        if (durations.Count == 0)
            return BucketThresholds.Select(b => new TimeBucket(b.Label, 0)).Append(new TimeBucket("> 1 week", 0)).ToList();

        var buckets = new List<TimeBucket>();
        var previousThreshold = TimeSpan.Zero;

        foreach (var (label, threshold) in BucketThresholds)
        {
            var count = durations.Count(d => d > previousThreshold && d <= threshold);
            buckets.Add(new TimeBucket(label, Math.Round(count * 100.0 / durations.Count, 1)));
            previousThreshold = threshold;
        }

        var overCount = durations.Count(d => d > previousThreshold);
        buckets.Add(new TimeBucket("> 1 week", Math.Round(overCount * 100.0 / durations.Count, 1)));

        return buckets;
    }

    private static List<TimeBucket> BuildCumulativeBuckets(List<TimeBucket> buckets)
    {
        var cumulative = new List<TimeBucket>();
        double runningTotal = 0;

        foreach (var bucket in buckets)
        {
            runningTotal += bucket.Percentage;
            cumulative.Add(new TimeBucket(bucket.Label, Math.Round(runningTotal, 1)));
        }

        return cumulative;
    }
}