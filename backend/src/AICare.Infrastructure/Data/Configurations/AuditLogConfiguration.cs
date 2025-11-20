using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");

        // Primary key
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        // External identifier
        builder.HasIndex(e => e.LogId).IsUnique();
        builder.Property(e => e.LogId).IsRequired();

        builder.Property(e => e.Timestamp).IsRequired();
        builder.Property(e => e.UserId);
        builder.Property(e => e.FacilityId);
        builder.Property(e => e.ActionType).IsRequired().HasMaxLength(500);
        builder.Property(e => e.EntityType).IsRequired().HasMaxLength(500);
        builder.Property(e => e.EntityId);
        builder.Property(e => e.OldValue);
        builder.Property(e => e.NewValue);
        builder.Property(e => e.IpAddress);
        builder.Property(e => e.UserAgent);
        builder.Property(e => e.CorrelationId);
    }
}
