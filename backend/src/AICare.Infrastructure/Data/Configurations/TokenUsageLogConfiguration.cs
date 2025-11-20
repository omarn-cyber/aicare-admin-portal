using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class TokenUsageLogConfiguration : IEntityTypeConfiguration<TokenUsageLog>
{
    public void Configure(EntityTypeBuilder<TokenUsageLog> builder)
    {
        builder.ToTable("TokenUsageLogs");

        // Primary key
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        // External identifier
        builder.HasIndex(e => e.LogId).IsUnique();
        builder.Property(e => e.LogId).IsRequired();

        builder.Property(e => e.UserId).IsRequired();
        builder.Property(e => e.FacilityId).IsRequired();
        builder.Property(e => e.ProviderId).IsRequired();
        builder.Property(e => e.Model).IsRequired().HasMaxLength(500);
        builder.Property(e => e.PromptTokens).IsRequired();
        builder.Property(e => e.CompletionTokens).IsRequired();
        builder.Property(e => e.TotalTokens).IsRequired();
        builder.Property(e => e.Cost);
        builder.Property(e => e.Timestamp).IsRequired();
        builder.Property(e => e.CorrelationId);
    }
}
