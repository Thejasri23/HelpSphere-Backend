// HelpSphere.Infrastructure/Persistence/Configurations/TicketCustomFieldValueConfiguration.cs
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpSphere.Infrastructure.Persistence.Configurations;

public class TicketCustomFieldValueConfiguration : IEntityTypeConfiguration<TicketCustomFieldValue>
{
    public void Configure(EntityTypeBuilder<TicketCustomFieldValue> builder)
    {
        builder.ToTable("TicketCustomFieldValues");
        builder.HasKey(v => v.Id);

        builder.Property(v => v.Value).IsRequired().HasMaxLength(2000);

        builder.HasOne<Ticket>()
            .WithMany(t => t.CustomFieldValues)
            .HasForeignKey(v => v.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<CustomField>()
            .WithMany()
            .HasForeignKey(v => v.CustomFieldId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(v => new { v.TicketId, v.CustomFieldId }).IsUnique();
    }
}