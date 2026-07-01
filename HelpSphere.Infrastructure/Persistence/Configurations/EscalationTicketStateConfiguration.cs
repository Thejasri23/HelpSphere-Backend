// HelpSphere.Infrastructure/Persistence/Configurations/EscalationTicketStateConfiguration.cs
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpSphere.Infrastructure.Persistence.Configurations;

public class EscalationTicketStateConfiguration : IEntityTypeConfiguration<EscalationTicketState>
{
    public void Configure(EntityTypeBuilder<EscalationTicketState> builder)
    {
        builder.ToTable("EscalationTicketStates");
        builder.HasKey(s => s.Id);

        builder.HasOne<Ticket>()
            .WithMany()
            .HasForeignKey(s => s.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<EscalationPolicy>()
            .WithMany()
            .HasForeignKey(s => s.EscalationPolicyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(s => new { s.TicketId, s.EscalationPolicyId }).IsUnique();
    }
}