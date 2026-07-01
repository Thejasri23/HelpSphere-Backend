// HelpSphere.Infrastructure/BackgroundJobs/RecurringTicketProcessor.cs
using HelpSphere.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HelpSphere.Infrastructure.BackgroundJobs;

public class RecurringTicketProcessor(
    IServiceScopeFactory scopeFactory,
    IOptions<SystemUserOptions> systemUserOptions,
    ILogger<RecurringTicketProcessor> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(15);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var recurringService = scope.ServiceProvider.GetRequiredService<RecurringTicketRuleService>();
                await recurringService.ProcessDueRulesAsync(systemUserOptions.Value.UserId, stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Recurring ticket rule processing failed.");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }
}