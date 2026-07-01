// HelpSphere.Infrastructure/Persistence/Configurations/RecurringTicketRuleConfiguration.cs
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpSphere.Infrastructure.Persistence.Configurations;

public class RecurringTicketRuleConfiguration : IEntityTypeConfiguration<RecurringTicketRule>
{
    public void Configure(EntityTypeBuilder<RecurringTicketRule> builder)
    {
        builder.ToTable("RecurringTicketRules");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.TicketTitle).IsRequired().HasMaxLength(255);
        builder.Property(r => r.TicketBody).HasColumnType("text");
        builder.Property(r => r.Frequency).HasConversion<string>().HasMaxLength(20);
    }
}