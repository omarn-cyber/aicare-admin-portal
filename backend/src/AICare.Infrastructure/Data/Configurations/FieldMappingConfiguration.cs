using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class FieldMappingConfiguration : IEntityTypeConfiguration<FieldMapping>
{
    public void Configure(EntityTypeBuilder<FieldMapping> builder)
    {
        builder.ToTable("FieldMappings");

        // Primary key
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        // External identifier
        builder.HasIndex(e => e.MappingId).IsUnique();
        builder.Property(e => e.MappingId).IsRequired();

        builder.Property(e => e.ProfileId).IsRequired();
        builder.Property(e => e.SourceField).IsRequired().HasMaxLength(500);
        builder.Property(e => e.TargetField).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Transformation);
        builder.Property(e => e.Required).IsRequired();
        builder.Property(e => e.DefaultValue);
    }
}
