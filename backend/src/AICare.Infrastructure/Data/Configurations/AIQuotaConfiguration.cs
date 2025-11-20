using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class AIQuotaConfiguration : IEntityTypeConfiguration<AIQuota>
{
    public void Configure(EntityTypeBuilder<AIQuota> builder)
    {
        builder.ToTable("AIQuotas");

        // Primary key
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        // External identifier
        builder.HasIndex(e => e.QuotaId).IsUnique();
        builder.Property(e => e.QuotaId).IsRequired();

        builder.Property(e => e.FacilityId);
        builder.Property(e => e.UserId);
        builder.Property(e => e.QuotaType).IsRequired().HasMaxLength(500);
        builder.Property(e => e.MaxTokens).IsRequired();
        builder.Property(e => e.UsedTokens).IsRequired();
        builder.Property(e => e.ResetAt);
    }
}
