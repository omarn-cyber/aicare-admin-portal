using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class AIProviderConfiguration : IEntityTypeConfiguration<AIProvider>
{
    public void Configure(EntityTypeBuilder<AIProvider> builder)
    {
        builder.ToTable("ai_providers");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.ProviderId).IsUnique();
        builder.Property(e => e.ProviderId).IsRequired();

        builder.Property(e => e.ProviderName).IsRequired().HasMaxLength(100);
        builder.Property(e => e.ApiKey).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Model).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Temperature).HasPrecision(3, 2);
        builder.Property(e => e.IsActive).IsRequired();
        builder.Property(e => e.CreatedAt).IsRequired();

        builder.HasIndex(e => e.FacilityId);
        builder.HasIndex(e => e.UserId);
        builder.HasIndex(e => e.ProviderName);
        builder.HasIndex(e => e.IsActive);
    }
}