using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;
using System.Text.Json;

namespace AICare.Infrastructure.Data.Configurations;

public class UILConnectorConfiguration : IEntityTypeConfiguration<UILConnector>
{
    public void Configure(EntityTypeBuilder<UILConnector> builder)
    {
        builder.ToTable("UILConnectors");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.ExternalId)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(c => c.ExternalId)
            .IsUnique();

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.ApiType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.BaseUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(c => c.Description)
            .HasMaxLength(1000);

        builder.Property(c => c.Provider)
            .HasMaxLength(200);

        builder.Property(c => c.AuthType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.EncryptedCredentials)
            .HasColumnType("text");

        builder.Property(c => c.TokenRefreshLogic)
            .HasColumnType("text");

        // Store Endpoints as JSON
        builder.Property(c => c.Endpoints)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null!),
                v => JsonSerializer.Deserialize<List<APIEndpoint>>(v, (JsonSerializerOptions)null!) ?? new List<APIEndpoint>()
            )
            .HasColumnType("jsonb");

        builder.Property(c => c.DefaultContentType)
            .HasMaxLength(100);

        builder.Property(c => c.RetryBackoffStrategy)
            .HasMaxLength(50);

        builder.Property(c => c.DataClassification)
            .HasMaxLength(50);

        builder.Property(c => c.TLSVersion)
            .HasMaxLength(20);

        // Store ComplianceTags as JSON
        builder.Property(c => c.ComplianceTags)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null!),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null!) ?? new List<string>()
            )
            .HasColumnType("jsonb");

        builder.Property(c => c.DocumentationSource)
            .HasMaxLength(50);

        builder.Property(c => c.OriginalSpecificationFile)
            .HasMaxLength(500);

        // Store AIConversationHistory as JSON
        builder.Property(c => c.AIConversationHistory)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null!),
                v => JsonSerializer.Deserialize<List<ChatMessage>>(v, (JsonSerializerOptions)null!) ?? new List<ChatMessage>()
            )
            .HasColumnType("jsonb");

        // Store MissingFields as JSON
        builder.Property(c => c.MissingFields)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null!),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null!) ?? new List<string>()
            )
            .HasColumnType("jsonb");

        // Store AISuggestions as JSON
        builder.Property(c => c.AISuggestions)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null!),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null!) ?? new List<string>()
            )
            .HasColumnType("jsonb");

        builder.Property(c => c.SampleRequest)
            .HasColumnType("text");

        builder.Property(c => c.SampleResponse)
            .HasColumnType("text");

        builder.Property(c => c.TestErrorMessage)
            .HasColumnType("text");

        builder.Property(c => c.Status)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.CreatedAt)
            .IsRequired();

        builder.Property(c => c.UpdatedAt);

        builder.Property(c => c.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.UpdatedBy)
            .HasMaxLength(100);

        // Query filter for soft delete
        builder.HasQueryFilter(c => !c.IsDeleted);

        // Indexes
        builder.HasIndex(c => c.Name);
        builder.HasIndex(c => c.ApiType);
        builder.HasIndex(c => c.Provider);
        builder.HasIndex(c => c.Status);
        builder.HasIndex(c => c.IsActive);
    }
}
