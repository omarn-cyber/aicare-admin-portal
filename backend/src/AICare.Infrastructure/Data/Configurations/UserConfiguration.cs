using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        // Primary key
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        // External ID (GUID)
        builder.HasIndex(e => e.UserId).IsUnique();
        builder.Property(e => e.UserId).IsRequired();

        // Properties
        builder.Property(e => e.Username).IsRequired().HasMaxLength(50);
        builder.Property(e => e.Email).IsRequired().HasMaxLength(100);
        builder.Property(e => e.PasswordHash).IsRequired().HasMaxLength(255);
        builder.Property(e => e.FullName).HasMaxLength(100);
        builder.Property(e => e.IsActive).IsRequired();
        builder.Property(e => e.CreatedAt).IsRequired();

        // Indexes
        builder.HasIndex(e => e.Username).IsUnique();
        builder.HasIndex(e => e.Email).IsUnique();
        builder.HasIndex(e => e.FacilityId);
        builder.HasIndex(e => new { e.FacilityId, e.IsActive });

        // Relationships
        builder.HasOne<Facility>()
            .WithMany()
            .HasForeignKey(e => e.FacilityId)
            .HasPrincipalKey(f => f.FacilityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}