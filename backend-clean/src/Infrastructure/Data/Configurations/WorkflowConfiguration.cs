using AICare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICare.Infrastructure.Data.Configurations;

public class WorkflowConfiguration : IEntityTypeConfiguration<Workflow>
{
    public void Configure(EntityTypeBuilder<Workflow> builder)
    {
        builder.ToTable("Workflows");

        builder.HasKey(w => w.Id);

        builder.Property(w => w.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(w => w.Description)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(w => w.Definition)
            .HasColumnType("jsonb");

        builder.Property(w => w.InputSchema)
            .HasColumnType("jsonb");

        builder.Property(w => w.OutputSchema)
            .HasColumnType("jsonb");

        builder.Property(w => w.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(w => w.CreatedAt)
            .IsRequired();

        builder.Property(w => w.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(w => w.UpdatedAt);

        builder.Property(w => w.UpdatedBy)
            .HasMaxLength(100);

        builder.Property(w => w.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        // Indexes
        builder.HasIndex(w => w.Name);
        builder.HasIndex(w => w.IsActive);
        builder.HasIndex(w => w.IsDeleted);
    }
}
