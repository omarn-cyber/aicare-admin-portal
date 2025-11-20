using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class IntegrationLogConfiguration : IEntityTypeConfiguration<IntegrationLog>
{
    public void Configure(EntityTypeBuilder<IntegrationLog> builder)
    {
        builder.ToTable("integration_logs");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.LogId).IsUnique();
        builder.Property(e => e.LogId).IsRequired();

        builder.Property(e => e.ProfileId).IsRequired();
        builder.Property(e => e.ApiDefinitionId).IsRequired();
        builder.Property(e => e.RequestPayload).HasColumnType("text");
        builder.Property(e => e.ResponsePayload).HasColumnType("text");
        builder.Property(e => e.StatusCode).IsRequired();
        builder.Property(e => e.IsSuccess).IsRequired();
        builder.Property(e => e.ErrorMessage).HasColumnType("text");
        builder.Property(e => e.ExecutionTime).IsRequired();
        builder.Property(e => e.Timestamp).IsRequired();

        builder.HasIndex(e => e.ProfileId);
        builder.HasIndex(e => e.ApiDefinitionId);
        builder.HasIndex(e => e.IsSuccess);
        builder.HasIndex(e => e.Timestamp);
    }
}