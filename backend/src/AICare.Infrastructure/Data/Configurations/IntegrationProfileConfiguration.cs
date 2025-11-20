using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class IntegrationProfileConfiguration : IEntityTypeConfiguration<IntegrationProfile>
{
    public void Configure(EntityTypeBuilder<IntegrationProfile> builder)
    {
        builder.ToTable("IntegrationProfiles");

        // Primary key
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        // External identifier
        builder.HasIndex(e => e.ProfileId).IsUnique();
        builder.Property(e => e.ProfileId).IsRequired();

        builder.Property(e => e.FacilityId);
        builder.Property(e => e.ActionType).IsRequired().HasMaxLength(500);
        builder.Property(e => e.DataType).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Endpoint).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Method).IsRequired().HasMaxLength(500);
        builder.Property(e => e.AuthType).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Headers);
        builder.Property(e => e.TimeoutMs).IsRequired();
        builder.Property(e => e.RetryPolicy);
    }
}
