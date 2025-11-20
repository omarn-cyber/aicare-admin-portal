using AICare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICare.Infrastructure.Data.Configurations;

public class AIProviderConfiguration : IEntityTypeConfiguration<AIProvider>
{
    public void Configure(EntityTypeBuilder<AIProvider> builder)
    {
        builder.ToTable("AIProviders");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.ProviderType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.ApiEndpoint)
            .HasMaxLength(500);

        builder.Property(p => p.ModelName)
            .HasMaxLength(200);

        builder.Property(p => p.Temperature)
            .HasPrecision(3, 2);

        builder.Property(p => p.AdditionalConfig)
            .HasColumnType("jsonb");

        builder.Property(p => p.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        builder.Property(p => p.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.UpdatedAt);

        builder.Property(p => p.UpdatedBy)
            .HasMaxLength(100);

        builder.Property(p => p.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        // Indexes
        builder.HasIndex(p => p.Name);
        builder.HasIndex(p => p.ProviderType);
        builder.HasIndex(p => p.IsActive);
        builder.HasIndex(p => p.IsDeleted);
    }
}
