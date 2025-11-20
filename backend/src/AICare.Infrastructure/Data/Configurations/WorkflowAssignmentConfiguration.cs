using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class WorkflowAssignmentConfiguration : IEntityTypeConfiguration<WorkflowAssignment>
{
    public void Configure(EntityTypeBuilder<WorkflowAssignment> builder)
    {
        builder.ToTable("workflow_assignments");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.AssignmentId).IsUnique();
        builder.Property(e => e.AssignmentId).IsRequired();

        builder.Property(e => e.WorkflowId).IsRequired();
        builder.Property(e => e.IsActive).IsRequired();
        builder.Property(e => e.AssignedAt).IsRequired();

        builder.HasIndex(e => e.WorkflowId);
        builder.HasIndex(e => e.UserId);
        builder.HasIndex(e => e.FacilityId);
        builder.HasIndex(e => new { e.WorkflowId, e.UserId });

        builder.HasOne<Workflow>()
            .WithMany()
            .HasForeignKey(e => e.WorkflowId)
            .HasPrincipalKey(w => w.WorkflowId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}