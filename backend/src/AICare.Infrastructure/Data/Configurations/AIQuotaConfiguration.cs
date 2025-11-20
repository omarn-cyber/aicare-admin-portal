using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class AIQuotaConfiguration : IEntityTypeConfiguration<AIQuota>
{
    public void Configure(EntityTypeBuilder<AIQuota> builder)
    {
        builder.ToTable("ai_quotas");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.QuotaId).IsUnique();
        builder.Property(e => e.QuotaId).IsRequired();

        builder.Property(e => e.TokenLimit).IsRequired();
        builder.Property(e => e.TokensUsed).IsRequired();
        builder.Property(e => e.ResetPeriod).IsRequired().HasMaxLength(50);
        builder.Property(e => e.LastReset).IsRequired();

        builder.HasIndex(e => e.FacilityId);
        builder.HasIndex(e => e.UserId);
        builder.HasIndex(e => new { e.FacilityId, e.UserId });
    }
}