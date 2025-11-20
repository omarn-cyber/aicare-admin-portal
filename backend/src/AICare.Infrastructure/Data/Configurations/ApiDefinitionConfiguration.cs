using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class ApiDefinitionConfiguration : IEntityTypeConfiguration<ApiDefinition>
{
    public void Configure(EntityTypeBuilder<ApiDefinition> builder)
    {
        builder.ToTable("api_definitions");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.ApiDefinitionId).IsUnique();
        builder.Property(e => e.ApiDefinitionId).IsRequired();

        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.Property(e => e.BaseUrl).IsRequired().HasMaxLength(500);
        builder.Property(e => e.PathTemplate).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Method).IsRequired();
        builder.Property(e => e.AuthType).IsRequired();
        builder.Property(e => e.AuthConfig).HasColumnType("text");
        builder.Property(e => e.Headers).HasColumnType("text");
        builder.Property(e => e.IsActive).IsRequired();
        builder.Property(e => e.CreatedAt).IsRequired();

        builder.HasIndex(e => e.FacilityId);
        builder.HasIndex(e => e.Name);
        builder.HasIndex(e => new { e.Method, e.IsActive });
    }
}