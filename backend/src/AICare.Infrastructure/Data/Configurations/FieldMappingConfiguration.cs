using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class FieldMappingConfiguration : IEntityTypeConfiguration<FieldMapping>
{
    public void Configure(EntityTypeBuilder<FieldMapping> builder)
    {
        builder.ToTable("field_mappings");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.MappingId).IsUnique();
        builder.Property(e => e.MappingId).IsRequired();

        builder.Property(e => e.ProfileId).IsRequired();
        builder.Property(e => e.SourceField).IsRequired().HasMaxLength(200);
        builder.Property(e => e.TargetField).IsRequired().HasMaxLength(200);
        builder.Property(e => e.TransformationRule).HasColumnType("text");
        builder.Property(e => e.IsRequired).IsRequired();

        builder.HasIndex(e => e.ProfileId);
        builder.HasIndex(e => new { e.ProfileId, e.SourceField });

        builder.HasOne<IntegrationProfile>()
            .WithMany()
            .HasForeignKey(e => e.ProfileId)
            .HasPrincipalKey(p => p.ProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}