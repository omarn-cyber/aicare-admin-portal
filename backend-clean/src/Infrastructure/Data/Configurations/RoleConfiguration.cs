using AICare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICare.Infrastructure.Data.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(r => r.Description)
            .HasMaxLength(255);

        builder.Property(r => r.Permissions)
            .IsRequired()
            .HasColumnType("text"); // JSON stored as text

        builder.Property(r => r.Level)
            .IsRequired();

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.Property(r => r.UpdatedAt)
            .IsRequired(false);

        builder.Property(r => r.CreatedBy)
            .HasMaxLength(100);

        builder.Property(r => r.UpdatedBy)
            .HasMaxLength(100);

        builder.Property(r => r.IsDeleted)
            .IsRequired();

        // Indexes
        builder.HasIndex(r => r.Name).IsUnique();

        // Query filter for soft delete
        builder.HasQueryFilter(r => !r.IsDeleted);

        // Relationships
        builder.HasMany(r => r.UserAssignments)
            .WithOne(ura => ura.Role)
            .HasForeignKey(ura => ura.RoleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
