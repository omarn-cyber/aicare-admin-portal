using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class FacilityConfiguration : IEntityTypeConfiguration<Facility>
{
    public void Configure(EntityTypeBuilder<Facility> builder)
    {
        builder.ToTable("Facilitys");

        // Primary key
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        // External identifier
        builder.HasIndex(e => e.FacilityId).IsUnique();
        builder.Property(e => e.FacilityId).IsRequired();

        builder.Property(e => e.Name).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Location).IsRequired().HasMaxLength(500);
        builder.Property(e => e.ContactEmail).IsRequired().HasMaxLength(500);
        builder.Property(e => e.ContactPhone);
    }
}
