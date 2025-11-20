#!/usr/bin/env python3
"""
AI-Care Platform Core - Entity Configuration Generator

Generates EF Core entity configurations for all entities.
"""

from pathlib import Path

CONFIGURATIONS = {
    "User": """using Microsoft.EntityFrameworkCore;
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
}""",
    
    "Facility": """using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class FacilityConfiguration : IEntityTypeConfiguration<Facility>
{
    public void Configure(EntityTypeBuilder<Facility> builder)
    {
        builder.ToTable("facilities");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.FacilityId).IsUnique();
        builder.Property(e => e.FacilityId).IsRequired();

        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Location).HasMaxLength(500);
        builder.Property(e => e.ContactEmail).HasMaxLength(100);
        builder.Property(e => e.ContactPhone).HasMaxLength(20);
        builder.Property(e => e.IsActive).IsRequired();
        builder.Property(e => e.CreatedAt).IsRequired();

        builder.HasIndex(e => e.Name);
        builder.HasIndex(e => e.IsActive);
    }
}""",

    "Role": """using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("roles");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.RoleId).IsUnique();
        builder.Property(e => e.RoleId).IsRequired();

        builder.Property(e => e.Name).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Description).HasMaxLength(500);
        builder.Property(e => e.Permissions).HasColumnType("text");
        builder.Property(e => e.IsActive).IsRequired();
        builder.Property(e => e.CreatedAt).IsRequired();

        builder.HasIndex(e => e.Name).IsUnique();
        builder.HasIndex(e => e.IsActive);
    }
}""",

    "UserRoleAssignment": """using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class UserRoleAssignmentConfiguration : IEntityTypeConfiguration<UserRoleAssignment>
{
    public void Configure(EntityTypeBuilder<UserRoleAssignment> builder)
    {
        builder.ToTable("user_role_assignments");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.AssignmentId).IsUnique();
        builder.Property(e => e.AssignmentId).IsRequired();

        builder.Property(e => e.UserId).IsRequired();
        builder.Property(e => e.RoleId).IsRequired();
        builder.Property(e => e.AssignedAt).IsRequired();
        builder.Property(e => e.AssignedBy).IsRequired();

        builder.HasIndex(e => e.UserId);
        builder.HasIndex(e => e.RoleId);
        builder.HasIndex(e => new { e.UserId, e.RoleId }).IsUnique();

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .HasPrincipalKey(u => u.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Role>()
            .WithMany()
            .HasForeignKey(e => e.RoleId)
            .HasPrincipalKey(r => r.RoleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}""",

    "ApiDefinition": """using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class ApiDefinitionConfiguration : IEntityTypeConfiguration<ApiDefinition>
{
    public void Configure(EntityTypeBuilder<ApiDefinition> builder)
    {
        builder.ToTable("api_definitions");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.ApiDefinitionId).IsUnique();
        builder.Property(e => e.ApiDefinitionId).IsRequired();

        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.Property(e => e.BaseUrl).IsRequired().HasMaxLength(500);
        builder.Property(e => e.PathTemplate).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Method).IsRequired();
        builder.Property(e => e.AuthType).IsRequired();
        builder.Property(e => e.AuthConfig).HasColumnType("text");
        builder.Property(e => e.Headers).HasColumnType("text");
        builder.Property(e => e.IsActive).IsRequired();
        builder.Property(e => e.CreatedAt).IsRequired();

        builder.HasIndex(e => e.FacilityId);
        builder.HasIndex(e => e.Name);
        builder.HasIndex(e => new { e.Method, e.IsActive });
    }
}""",

    "IntegrationProfile": """using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class IntegrationProfileConfiguration : IEntityTypeConfiguration<IntegrationProfile>
{
    public void Configure(EntityTypeBuilder<IntegrationProfile> builder)
    {
        builder.ToTable("integration_profiles");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.ProfileId).IsUnique();
        builder.Property(e => e.ProfileId).IsRequired();

        builder.Property(e => e.ActionType).IsRequired().HasMaxLength(100);
        builder.Property(e => e.DataType).IsRequired().HasMaxLength(100);
        builder.Property(e => e.ApiDefinitionId).IsRequired();
        builder.Property(e => e.IsActive).IsRequired();
        builder.Property(e => e.CreatedAt).IsRequired();

        builder.HasIndex(e => e.FacilityId);
        builder.HasIndex(e => e.ApiDefinitionId);
        builder.HasIndex(e => new { e.ActionType, e.DataType });

        builder.HasOne<ApiDefinition>()
            .WithMany()
            .HasForeignKey(e => e.ApiDefinitionId)
            .HasPrincipalKey(a => a.ApiDefinitionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}""",

    "FieldMapping": """using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class FieldMappingConfiguration : IEntityTypeConfiguration<FieldMapping>
{
    public void Configure(EntityTypeBuilder<FieldMapping> builder)
    {
        builder.ToTable("field_mappings");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.MappingId).IsUnique();
        builder.Property(e => e.MappingId).IsRequired();

        builder.Property(e => e.ProfileId).IsRequired();
        builder.Property(e => e.SourceField).IsRequired().HasMaxLength(200);
        builder.Property(e => e.TargetField).IsRequired().HasMaxLength(200);
        builder.Property(e => e.TransformationRule).HasColumnType("text");
        builder.Property(e => e.IsRequired).IsRequired();

        builder.HasIndex(e => e.ProfileId);
        builder.HasIndex(e => new { e.ProfileId, e.SourceField });

        builder.HasOne<IntegrationProfile>()
            .WithMany()
            .HasForeignKey(e => e.ProfileId)
            .HasPrincipalKey(p => p.ProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}""",

    "Prompt": """using Microsoft.EntityFrameworkCore;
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
}""",

    "Tool": """using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class ToolConfiguration : IEntityTypeConfiguration<Tool>
{
    public void Configure(EntityTypeBuilder<Tool> builder)
    {
        builder.ToTable("tools");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.ToolId).IsUnique();
        builder.Property(e => e.ToolId).IsRequired();

        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Description).HasMaxLength(500);
        builder.Property(e => e.FunctionSchema).IsRequired().HasColumnType("text");
        builder.Property(e => e.IsActive).IsRequired();
        builder.Property(e => e.CreatedAt).IsRequired();

        builder.HasIndex(e => e.FacilityId);
        builder.HasIndex(e => e.Name);
        builder.HasIndex(e => e.IsActive);
    }
}""",

    "Workflow": """using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class WorkflowConfiguration : IEntityTypeConfiguration<Workflow>
{
    public void Configure(EntityTypeBuilder<Workflow> builder)
    {
        builder.ToTable("workflows");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.WorkflowId).IsUnique();
        builder.Property(e => e.WorkflowId).IsRequired();

        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Description).HasMaxLength(500);
        builder.Property(e => e.Steps).IsRequired().HasColumnType("text");
        builder.Property(e => e.IsActive).IsRequired();
        builder.Property(e => e.CreatedAt).IsRequired();

        builder.HasIndex(e => e.FacilityId);
        builder.HasIndex(e => e.Name);
        builder.HasIndex(e => e.IsActive);
    }
}""",

    "WorkflowAssignment": """using Microsoft.EntityFrameworkCore;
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
}""",

    "AuditLog": """using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("audit_logs");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.LogId).IsUnique();
        builder.Property(e => e.LogId).IsRequired();

        builder.Property(e => e.ActionType).IsRequired();
        builder.Property(e => e.EntityType).IsRequired().HasMaxLength(100);
        builder.Property(e => e.EntityId).IsRequired();
        builder.Property(e => e.UserId).IsRequired();
        builder.Property(e => e.FacilityId).IsRequired();
        builder.Property(e => e.Changes).HasColumnType("text");
        builder.Property(e => e.Timestamp).IsRequired();

        builder.HasIndex(e => e.EntityType);
        builder.HasIndex(e => e.EntityId);
        builder.HasIndex(e => e.UserId);
        builder.HasIndex(e => e.FacilityId);
        builder.HasIndex(e => e.Timestamp);
        builder.HasIndex(e => new { e.EntityType, e.EntityId });
    }
}""",

    "IntegrationLog": """using Microsoft.EntityFrameworkCore;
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
}""",

    "AIProvider": """using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class AIProviderConfiguration : IEntityTypeConfiguration<AIProvider>
{
    public void Configure(EntityTypeBuilder<AIProvider> builder)
    {
        builder.ToTable("ai_providers");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.ProviderId).IsUnique();
        builder.Property(e => e.ProviderId).IsRequired();

        builder.Property(e => e.ProviderName).IsRequired().HasMaxLength(100);
        builder.Property(e => e.ApiKey).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Model).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Temperature).HasPrecision(3, 2);
        builder.Property(e => e.IsActive).IsRequired();
        builder.Property(e => e.CreatedAt).IsRequired();

        builder.HasIndex(e => e.FacilityId);
        builder.HasIndex(e => e.UserId);
        builder.HasIndex(e => e.ProviderName);
        builder.HasIndex(e => e.IsActive);
    }
}""",

    "AIQuota": """using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class AIQuotaConfiguration : IEntityTypeConfiguration<AIQuota>
{
    public void Configure(EntityTypeBuilder<AIQuota> builder)
    {
        builder.ToTable("ai_quotas");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.QuotaId).IsUnique();
        builder.Property(e => e.QuotaId).IsRequired();

        builder.Property(e => e.TokenLimit).IsRequired();
        builder.Property(e => e.TokensUsed).IsRequired();
        builder.Property(e => e.ResetPeriod).IsRequired().HasMaxLength(50);
        builder.Property(e => e.LastReset).IsRequired();

        builder.HasIndex(e => e.FacilityId);
        builder.HasIndex(e => e.UserId);
        builder.HasIndex(e => new { e.FacilityId, e.UserId });
    }
}""",

    "TokenUsageLog": """using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class TokenUsageLogConfiguration : IEntityTypeConfiguration<TokenUsageLog>
{
    public void Configure(EntityTypeBuilder<TokenUsageLog> builder)
    {
        builder.ToTable("token_usage_logs");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();

        builder.HasIndex(e => e.LogId).IsUnique();
        builder.Property(e => e.LogId).IsRequired();

        builder.Property(e => e.UserId).IsRequired();
        builder.Property(e => e.FacilityId).IsRequired();
        builder.Property(e => e.ProviderId).IsRequired();
        builder.Property(e => e.PromptTokens).IsRequired();
        builder.Property(e => e.CompletionTokens).IsRequired();
        builder.Property(e => e.TotalTokens).IsRequired();
        builder.Property(e => e.Cost).HasPrecision(10, 4);
        builder.Property(e => e.Timestamp).IsRequired();

        builder.HasIndex(e => e.UserId);
        builder.HasIndex(e => e.FacilityId);
        builder.HasIndex(e => e.ProviderId);
        builder.HasIndex(e => e.Timestamp);
        builder.HasIndex(e => new { e.FacilityId, e.Timestamp });
    }
}"""
}


def main():
    """Generate all entity configurations"""
    base_path = Path(__file__).parent.parent / "src" / "AICare.Infrastructure" / "Data" / "Configurations"
    base_path.mkdir(parents=True, exist_ok=True)
    
    print("🚀 AI-Care Platform Core - Entity Configuration Generator")
    print("=" * 60)
    
    for entity_name, config_code in CONFIGURATIONS.items():
        file_path = base_path / f"{entity_name}Configuration.cs"
        file_path.write_text(config_code)
        print(f"✅ {entity_name}Configuration.cs")
    
    print("=" * 60)
    print(f"✨ Generated {len(CONFIGURATIONS)} entity configurations!")


if __name__ == "__main__":
    main()
