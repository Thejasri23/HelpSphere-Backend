// HelpSphere.Infrastructure/Persistence/Configurations/TicketConfiguration.cs
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpSphere.Infrastructure.Persistence.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("Tickets");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.TrackingId).IsRequired().HasMaxLength(20);
        builder.Property(t => t.Subject).IsRequired().HasMaxLength(255);
        builder.Property(t => t.Source).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.TimeWorked)
            .HasConversion(ts => ts.Ticks, ticks => TimeSpan.FromTicks(ticks));

        builder.HasIndex(t => t.TrackingId).IsUnique();

        builder.HasOne(t => t.RaisedBy)
            .WithMany()
            .HasForeignKey(t => t.RaisedByUserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(t => t.Assignee)
            .WithMany()
            .HasForeignKey(t => t.AssigneeId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(t => t.AssignedBy)
            .WithMany()
            .HasForeignKey(t => t.AssignedByUserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(t => t.Status)
            .WithMany()
            .HasForeignKey(t => t.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Priority)
            .WithMany()
            .HasForeignKey(t => t.PriorityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Category)
            .WithMany()
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(t => t.Replies)
            .UsePropertyAccessMode(PropertyAccessMode.Field).HasField("_replies");
        builder.Navigation(t => t.Attachments)
            .UsePropertyAccessMode(PropertyAccessMode.Field).HasField("_attachments");
        builder.Navigation(t => t.CustomFieldValues)
            .UsePropertyAccessMode(PropertyAccessMode.Field).HasField("_customFieldValues");
        builder.Navigation(t => t.Collaborators)
            .UsePropertyAccessMode(PropertyAccessMode.Field).HasField("_collaborators");

        builder.HasQueryFilter(t => !t.IsDeleted);
    }
}