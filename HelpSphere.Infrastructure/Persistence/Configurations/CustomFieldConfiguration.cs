// HelpSphere.Infrastructure/Persistence/Configurations/CustomFieldConfiguration.cs
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HelpSphere.Infrastructure.Persistence.Configurations;

public class CustomFieldConfiguration : IEntityTypeConfiguration<CustomField>
{
    public void Configure(EntityTypeBuilder<CustomField> builder)
    {
        builder.ToTable("CustomFields");
        builder.HasKey(f => f.Id);

        builder.Property(f => f.FieldName).IsRequired().HasMaxLength(100);
        builder.Property(f => f.Type).HasConversion<string>().HasMaxLength(20);
        builder.Property(f => f.OptionsCsv).HasMaxLength(1000);

        builder.HasIndex(f => f.CategoryId);

        builder.HasOne<TicketCategory>()
            .WithMany(c => c.CustomFields)
            .HasForeignKey(f => f.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}