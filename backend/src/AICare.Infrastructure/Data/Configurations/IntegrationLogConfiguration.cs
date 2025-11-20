using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class IntegrationLogConfiguration : IEntityTypeConfiguration<IntegrationLog>
{
    public void Configure(EntityTypeBuilder<IntegrationLog> builder)
    {
        builder.ToTable("IntegrationLogs");

        // Primary key
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        // External identifier
        builder.HasIndex(e => e.LogId).IsUnique();
        builder.Property(e => e.LogId).IsRequired();

        builder.Property(e => e.ProfileId);
        builder.Property(e => e.CorrelationId).IsRequired();
        builder.Property(e => e.ActionType).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Request);
        builder.Property(e => e.Response);
        builder.Property(e => e.StatusCode);
        builder.Property(e => e.Duration).IsRequired();
        builder.Property(e => e.Success).IsRequired();
        builder.Property(e => e.ErrorMessage);
        builder.Property(e => e.Timestamp).IsRequired();
        builder.Property(e => e.UserId);
        builder.Property(e => e.FacilityId);
    }
}
