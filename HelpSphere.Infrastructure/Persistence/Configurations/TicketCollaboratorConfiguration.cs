// HelpSphere.Infrastructure/Persistence/Configurations/TicketCollaboratorConfiguration.cs
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpSphere.Infrastructure.Persistence.Configurations;

public class TicketCollaboratorConfiguration : IEntityTypeConfiguration<TicketCollaborator>
{
    public void Configure(EntityTypeBuilder<TicketCollaborator> builder)
    {
        builder.ToTable("TicketCollaborators");
        builder.HasKey(c => c.Id);

        builder.HasOne<Ticket>()
            .WithMany(t => t.Collaborators)
            .HasForeignKey(c => c.TicketId)
            .OnDelete(DeleteBehavior.Cascade);


        builder.HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasIndex(c => new { c.TicketId, c.UserId }).IsUnique();
    }
}