using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class AIProviderConfiguration : IEntityTypeConfiguration<AIProvider>
{
    public void Configure(EntityTypeBuilder<AIProvider> builder)
    {
        builder.ToTable("AIProviders");

        // Primary key
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        // External identifier
        builder.HasIndex(e => e.ProviderId).IsUnique();
        builder.Property(e => e.ProviderId).IsRequired();

        builder.Property(e => e.FacilityId);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(500);
        builder.Property(e => e.ApiKeyEncrypted).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Endpoint);
        builder.Property(e => e.Model);
        builder.Property(e => e.Temperature).IsRequired();
        builder.Property(e => e.MaxTokens).IsRequired();
    }
}
