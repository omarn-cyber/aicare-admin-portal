using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class PromptConfiguration : IEntityTypeConfiguration<Prompt>
{
    public void Configure(EntityTypeBuilder<Prompt> builder)
    {
        builder.ToTable("prompts");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.PromptId).IsUnique();
        builder.Property(e => e.PromptId).IsRequired();

        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Description).HasMaxLength(500);
        builder.Property(e => e.PromptText).IsRequired().HasColumnType("text");
        builder.Property(e => e.Language).IsRequired().HasMaxLength(50);
        builder.Property(e => e.Version).IsRequired().HasMaxLength(20);
        builder.Property(e => e.IsActive).IsRequired();
        builder.Property(e => e.CreatedAt).IsRequired();

        builder.HasIndex(e => e.FacilityId);
        builder.HasIndex(e => e.Name);
        builder.HasIndex(e => new { e.Language, e.IsActive });
    }
}