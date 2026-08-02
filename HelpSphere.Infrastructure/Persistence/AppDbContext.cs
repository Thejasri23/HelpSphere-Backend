// HelpSphere.Infrastructure/Persistence/AppDbContext.cs
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpSphere.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<ClientProfile> ClientProfiles => Set<ClientProfile>();
    public DbSet<AgentProfile> AgentProfiles => Set<AgentProfile>();

    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketReply> TicketReplies => Set<TicketReply>();
    public DbSet<TicketAttachment> TicketAttachments => Set<TicketAttachment>();
    public DbSet<TicketCustomFieldValue> TicketCustomFieldValues => Set<TicketCustomFieldValue>();
    public DbSet<TicketCollaborator> TicketCollaborators => Set<TicketCollaborator>();

    public DbSet<TicketStatus> TicketStatuses => Set<TicketStatus>();
    public DbSet<TicketPriority> TicketPriorities => Set<TicketPriority>();
    public DbSet<TicketCategory> TicketCategories => Set<TicketCategory>();
    public DbSet<CustomField> CustomFields => Set<CustomField>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<EscalationPolicy> EscalationPolicies => Set<EscalationPolicy>();
    public DbSet<EscalationLevel> EscalationLevels => Set<EscalationLevel>();
    public DbSet<EscalationTicketState> EscalationTicketStates => Set<EscalationTicketState>();

    public DbSet<RecurringTicketRule> RecurringTicketRules => Set<RecurringTicketRule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}