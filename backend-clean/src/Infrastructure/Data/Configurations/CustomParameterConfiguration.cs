using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class CustomParameterConfiguration : IEntityTypeConfiguration<CustomParameter>
{
    public void Configure(EntityTypeBuilder<CustomParameter> builder)
    {
        builder.ToTable("CustomParameters");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.ExternalId)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(p => p.ExternalId)
            .IsUnique();

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Value)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(p => p.Location)
            .IsRequired()
            .HasMaxLength(20); // header, query, body

        builder.Property(p => p.Description)
            .HasMaxLength(500);

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        builder.Property(p => p.UpdatedAt);

        builder.Property(p => p.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.UpdatedBy)
            .HasMaxLength(100);

        // Relationship with UILConnector
        builder.HasOne(p => p.UILConnector)
            .WithMany(c => c.CustomParameters)
            .HasForeignKey(p => p.UILConnectorId)
            .OnDelete(DeleteBehavior.Cascade);

        // Query filter for soft delete
        builder.HasQueryFilter(p => !p.IsDeleted);

        // Indexes
        builder.HasIndex(p => p.UILConnectorId);
        builder.HasIndex(p => p.Name);
        builder.HasIndex(p => p.Location);
    }
}
