using AICare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICare.Infrastructure.Data.Configurations;

public class ToolConfiguration : IEntityTypeConfiguration<Tool>
{
    public void Configure(EntityTypeBuilder<Tool> builder)
    {
        builder.ToTable("Tools");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.Description)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(t => t.ToolType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.InputSchema)
            .HasColumnType("jsonb");

        builder.Property(t => t.OutputSchema)
            .HasColumnType("jsonb");

        builder.Property(t => t.Configuration)
            .HasColumnType("jsonb");

        builder.Property(t => t.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(t => t.CreatedAt)
            .IsRequired();

        builder.Property(t => t.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.UpdatedAt);

        builder.Property(t => t.UpdatedBy)
            .HasMaxLength(100);

        builder.Property(t => t.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        // Indexes
        builder.HasIndex(t => t.Name);
        builder.HasIndex(t => t.ToolType);
        builder.HasIndex(t => t.IsActive);
        builder.HasIndex(t => t.IsDeleted);
    }
}
