using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpSphere.Infrastructure.Persistence.Configurations;

public class AgentProfileConfiguration : IEntityTypeConfiguration<AgentProfile>
{
    public void Configure(EntityTypeBuilder<AgentProfile> builder)
    {
        builder.ToTable("AgentProfiles");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.AgentId)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(a => a.Department)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.JoinedDate)
            .IsRequired()
            .HasColumnType("date");

        builder.HasOne(a => a.User)
            .WithMany()
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasIndex(a => a.UserId)
            .IsUnique();

        builder.HasIndex(a => a.AgentId)
            .IsUnique();
    }
}