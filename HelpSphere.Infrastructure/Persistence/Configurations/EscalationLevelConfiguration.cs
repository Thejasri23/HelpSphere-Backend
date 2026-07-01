// HelpSphere.Infrastructure/Persistence/Configurations/EscalationLevelConfiguration.cs
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpSphere.Infrastructure.Persistence.Configurations;

public class EscalationLevelConfiguration : IEntityTypeConfiguration<EscalationLevel>
{
    public void Configure(EntityTypeBuilder<EscalationLevel> builder)
    {
        builder.ToTable("EscalationLevels");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Condition).HasConversion<string>().HasMaxLength(30);
        builder.Property(l => l.RecipientType).HasConversion<string>().HasMaxLength(20);
        builder.Property(l => l.RecipientValue).IsRequired().HasMaxLength(100);

        builder.HasOne<EscalationPolicy>()
            .WithMany(p => p.Levels)
            .HasForeignKey(l => l.EscalationPolicyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(l => new { l.EscalationPolicyId, l.LevelOrder }).IsUnique();
    }
}