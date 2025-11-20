using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");

        // Primary key
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        // External identifier
        builder.HasIndex(e => e.RoleId).IsUnique();
        builder.Property(e => e.RoleId).IsRequired();

        builder.Property(e => e.Name).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Description);
        builder.Property(e => e.Permissions);
        builder.Property(e => e.IsSystem).IsRequired();
    }
}
