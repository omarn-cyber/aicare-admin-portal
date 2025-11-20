using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class WorkflowAssignmentConfiguration : IEntityTypeConfiguration<WorkflowAssignment>
{
    public void Configure(EntityTypeBuilder<WorkflowAssignment> builder)
    {
        builder.ToTable("WorkflowAssignments");

        // Primary key
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        // External identifier
        builder.HasIndex(e => e.AssignmentId).IsUnique();
        builder.Property(e => e.AssignmentId).IsRequired();

        builder.Property(e => e.WorkflowId).IsRequired();
        builder.Property(e => e.UserId);
        builder.Property(e => e.FacilityId);
        builder.Property(e => e.AssignedAt).IsRequired();
        builder.Property(e => e.AssignedBy);
    }
}
