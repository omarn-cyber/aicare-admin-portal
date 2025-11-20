using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class ApiDefinitionConfiguration : IEntityTypeConfiguration<ApiDefinition>
{
    public void Configure(EntityTypeBuilder<ApiDefinition> builder)
    {
        builder.ToTable("ApiDefinitions");

        // Primary key
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        // External identifier
        builder.HasIndex(e => e.ApiDefinitionId).IsUnique();
        builder.Property(e => e.ApiDefinitionId).IsRequired();

        builder.Property(e => e.FacilityId);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Description);
        builder.Property(e => e.BaseUrl).IsRequired().HasMaxLength(500);
        builder.Property(e => e.PathTemplate).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Method).IsRequired().HasMaxLength(500);
        builder.Property(e => e.RequestSchema);
        builder.Property(e => e.ResponseSchema);
        builder.Property(e => e.AuthType);
    }
}
