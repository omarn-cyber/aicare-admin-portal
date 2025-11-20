using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class IntegrationProfileConfiguration : IEntityTypeConfiguration<IntegrationProfile>
{
    public void Configure(EntityTypeBuilder<IntegrationProfile> builder)
    {
        builder.ToTable("integration_profiles");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.ProfileId).IsUnique();
        builder.Property(e => e.ProfileId).IsRequired();

        builder.Property(e => e.ActionType).IsRequired().HasMaxLength(100);
        builder.Property(e => e.DataType).IsRequired().HasMaxLength(100);
        builder.Property(e => e.ApiDefinitionId).IsRequired();
        builder.Property(e => e.IsActive).IsRequired();
        builder.Property(e => e.CreatedAt).IsRequired();

        builder.HasIndex(e => e.FacilityId);
        builder.HasIndex(e => e.ApiDefinitionId);
        builder.HasIndex(e => new { e.ActionType, e.DataType });

        builder.HasOne<ApiDefinition>()
            .WithMany()
            .HasForeignKey(e => e.ApiDefinitionId)
            .HasPrincipalKey(a => a.ApiDefinitionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}