using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class PromptConfiguration : IEntityTypeConfiguration<Prompt>
{
    public void Configure(EntityTypeBuilder<Prompt> builder)
    {
        builder.ToTable("Prompts");

        // Primary key
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        // External identifier
        builder.HasIndex(e => e.PromptId).IsUnique();
        builder.Property(e => e.PromptId).IsRequired();

        builder.Property(e => e.FacilityId);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Description);
        builder.Property(e => e.Template).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Variables);
        builder.Property(e => e.Category);
        builder.Property(e => e.Language).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Version).IsRequired();
    }
}
