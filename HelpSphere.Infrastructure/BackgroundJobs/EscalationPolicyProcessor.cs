// HelpSphere.Infrastructure/BackgroundJobs/EscalationPolicyProcessor.cs
using HelpSphere.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HelpSphere.Infrastructure.BackgroundJobs;

public class EscalationPolicyProcessor(
    IServiceScopeFactory scopeFactory,
    IOptions<SystemUserOptions> systemUserOptions,
    ILogger<EscalationPolicyProcessor> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(15);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var escalationService = scope.ServiceProvider.GetRequiredService<EscalationPolicyService>();
                await escalationService.ProcessActivePoliciesAsync(systemUserOptions.Value.UserId, stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Escalation policy processing failed.");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }
}