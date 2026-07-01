// HelpSphere.Infrastructure/Persistence/Configurations/TicketStatusConfiguration.cs
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpSphere.Infrastructure.Persistence.Configurations;

public class TicketStatusConfiguration : IEntityTypeConfiguration<TicketStatus>
{
    public void Configure(EntityTypeBuilder<TicketStatus> builder)
    {
        builder.ToTable("TicketStatuses");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name).IsRequired().HasMaxLength(50);
        builder.Property(s => s.CssClassOrColor).IsRequired().HasMaxLength(20);

        builder.HasIndex(s => s.Name).IsUnique();

        // DB-enforced: only one status may ever be the default "New" status.
        builder.HasIndex(s => s.IsDefaultNew)
            .IsUnique()
            .HasFilter("[IsDefaultNew] = 1");
    }
}