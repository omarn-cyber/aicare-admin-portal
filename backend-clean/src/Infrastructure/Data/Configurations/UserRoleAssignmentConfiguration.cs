using AICare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AICare.Infrastructure.Data.Configurations;

public class UserRoleAssignmentConfiguration : IEntityTypeConfiguration<UserRoleAssignment>
{
    public void Configure(EntityTypeBuilder<UserRoleAssignment> builder)
    {
        builder.ToTable("UserRoleAssignments");

        builder.HasKey(ura => ura.Id);

        builder.Property(ura => ura.UserId)
            .IsRequired();

        builder.Property(ura => ura.RoleId)
            .IsRequired();

        builder.Property(ura => ura.CreatedAt)
            .IsRequired();

        builder.Property(ura => ura.UpdatedAt)
            .IsRequired();

        builder.Property(ura => ura.CreatedBy)
            .HasMaxLength(100);

        builder.Property(ura => ura.UpdatedBy)
            .HasMaxLength(100);

        builder.Property(ura => ura.IsDeleted)
            .IsRequired();

        // Indexes
        builder.HasIndex(ura => new { ura.UserId, ura.RoleId }).IsUnique();

        // Query filter for soft delete
        builder.HasQueryFilter(ura => !ura.IsDeleted);

        // Relationships configured in User and Role configurations
    }
}
