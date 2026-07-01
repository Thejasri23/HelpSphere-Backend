// HelpSphere.Infrastructure/Persistence/Configurations/EscalationPolicyConfiguration.cs
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpSphere.Infrastructure.Persistence.Configurations;

public class EscalationPolicyConfiguration : IEntityTypeConfiguration<EscalationPolicy>
{
    public void Configure(EntityTypeBuilder<EscalationPolicy> builder)
    {
        builder.ToTable("EscalationPolicies");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name).IsRequired().HasMaxLength(150);
        builder.Property(p => p.Description).HasMaxLength(500);

        builder.Navigation(p => p.Levels)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasField("_levels");
    }
}