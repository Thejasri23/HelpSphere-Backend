// HelpSphere.Infrastructure/DependencyInjection.cs
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Application.Interfaces.Services;
using HelpSphere.Application.Services;
using HelpSphere.Infrastructure.BackgroundJobs;
using HelpSphere.Infrastructure.Common;
using HelpSphere.Infrastructure.Email;
using HelpSphere.Infrastructure.Identity;
using HelpSphere.Infrastructure.Persistence;
using HelpSphere.Infrastructure.Persistence.Interceptors;
using HelpSphere.Infrastructure.Persistence.Repositories;
using HelpSphere.Infrastructure.RealTime;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace HelpSphere.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");

        services.AddSingleton<AuditableEntityInterceptor>();

        services.AddDbContext<AppDbContext>((sp, options) =>
        {
            options.UseSqlServer(connectionString);
            options.AddInterceptors(sp.GetRequiredService<AuditableEntityInterceptor>());
        });

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IClientProfileRepository, ClientProfileRepository>();
        services.AddScoped<IAgentProfileRepository, AgentProfileRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<ITicketStatusRepository, TicketStatusRepository>();
        services.AddScoped<ITicketPriorityRepository, TicketPriorityRepository>();
        services.AddScoped<ITicketCategoryRepository, TicketCategoryRepository>();
        services.AddScoped<ICustomFieldRepository, CustomFieldRepository>();
        services.AddScoped<IEscalationPolicyRepository, EscalationPolicyRepository>();
        services.AddScoped<IEscalationTicketStateRepository, EscalationTicketStateRepository>();
        services.AddScoped<IRecurringTicketRuleRepository, RecurringTicketRuleRepository>();

        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        services.Configure<EmailSettings>(configuration.GetSection("Email"));
        services.AddSingleton<EmailTemplateRenderer>();
        services.AddScoped<IEmailService, MailKitEmailService>();

        services.AddScoped<INotificationService, SignalRNotificationService>();

        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddSingleton<ITrackingIdGenerator, TrackingIdGenerator>();
        services.AddScoped<IAgentIdGenerator, AgentIdGenerator>();
        services.AddScoped<IChatMessageRepository, ChatMessageRepository>();

        services.AddScoped<AuthService>();
        services.AddScoped<TicketService>();
        services.AddScoped<TicketLookupService>();
        services.AddScoped<CustomFieldService>();
        services.AddScoped<EscalationPolicyService>();
        services.AddScoped<RecurringTicketRuleService>();
        services.AddScoped<ReportingService>();
        services.AddScoped<ProfileService>();

        services.AddScoped<AgentAdminService>();
        services.AddScoped<ChatService>();
        services.AddScoped<UserDirectoryService>();
        services.Configure<SystemUserOptions>(configuration.GetSection("SystemUser"));
        services.AddHostedService<EscalationPolicyProcessor>();
        services.AddHostedService<RecurringTicketProcessor>();

        return services;
    }
}