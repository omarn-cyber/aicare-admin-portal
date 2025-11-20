using AICare.Domain.Entities;
using AICare.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AICare.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Check if database is already seeded
        if (await context.Facilities.AnyAsync())
        {
            return; // Database already seeded
        }

        // Seed Facilities
        var facility1 = new Facility
        {
            FacilityId = Guid.NewGuid(),
            Name = "AI-Care Global HQ",
            Location = "San Francisco, CA",
            ContactEmail = "admin@aicare.global",
            ContactPhone = "+1-415-555-0100",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var facility2 = new Facility
        {
            FacilityId = Guid.NewGuid(),
            Name = "AI-Care EMEA",
            Location = "London, UK",
            ContactEmail = "emea@aicare.global",
            ContactPhone = "+44-20-7946-0958",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await context.Facilities.AddRangeAsync(facility1, facility2);
        await context.SaveChangesAsync();

        // Seed Roles
        var adminRole = new Role
        {
            RoleId = Guid.NewGuid(),
            Name = "Administrator",
            Description = "Full system access with all permissions",
            Permissions = "{\"users\":\"*\",\"facilities\":\"*\",\"workflows\":\"*\",\"ai\":\"*\"}",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var managerRole = new Role
        {
            RoleId = Guid.NewGuid(),
            Name = "Manager",
            Description = "Manage users and workflows within facility",
            Permissions = "{\"users\":\"read,create,update\",\"workflows\":\"*\"}",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var viewerRole = new Role
        {
            RoleId = Guid.NewGuid(),
            Name = "Viewer",
            Description = "Read-only access to system data",
            Permissions = "{\"users\":\"read\",\"workflows\":\"read\"}",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await context.Roles.AddRangeAsync(adminRole, managerRole, viewerRole);
        await context.SaveChangesAsync();

        // Seed Users (password: Admin@123)
        var adminUser = new User
        {
            UserId = Guid.NewGuid(),
            FacilityId = facility1.FacilityId,
            Username = "admin",
            Email = "admin@aicare.global",
            PasswordHash = "$2a$11$YourHashedPasswordHere", // Use proper password hashing
            FullName = "System Administrator",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var managerUser = new User
        {
            UserId = Guid.NewGuid(),
            FacilityId = facility1.FacilityId,
            Username = "manager",
            Email = "manager@aicare.global",
            PasswordHash = "$2a$11$YourHashedPasswordHere",
            FullName = "Facility Manager",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await context.Users.AddRangeAsync(adminUser, managerUser);
        await context.SaveChangesAsync();

        // Seed User Role Assignments
        var adminAssignment = new UserRoleAssignment
        {
            AssignmentId = Guid.NewGuid(),
            UserId = adminUser.UserId,
            RoleId = adminRole.RoleId,
            AssignedAt = DateTime.UtcNow,
            AssignedBy = adminUser.UserId
        };

        var managerAssignment = new UserRoleAssignment
        {
            AssignmentId = Guid.NewGuid(),
            UserId = managerUser.UserId,
            RoleId = managerRole.RoleId,
            AssignedAt = DateTime.UtcNow,
            AssignedBy = adminUser.UserId
        };

        await context.UserRoleAssignments.AddRangeAsync(adminAssignment, managerAssignment);
        await context.SaveChangesAsync();

        // Seed API Definitions
        var openAiApi = new ApiDefinition
        {
            ApiDefinitionId = Guid.NewGuid(),
            FacilityId = null, // Global
            Name = "OpenAI Chat Completion",
            BaseUrl = "https://api.openai.com",
            PathTemplate = "/v1/chat/completions",
            Method = HttpMethod.POST,
            AuthType = AuthType.Bearer,
            AuthConfig = "{\"headerName\":\"Authorization\",\"prefix\":\"Bearer\"}",
            Headers = "{\"Content-Type\":\"application/json\"}",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await context.ApiDefinitions.AddAsync(openAiApi);
        await context.SaveChangesAsync();

        // Seed Integration Profile
        var chatProfile = new IntegrationProfile
        {
            ProfileId = Guid.NewGuid(),
            FacilityId = null,
            ActionType = "chat.completion",
            DataType = "conversation",
            ApiDefinitionId = openAiApi.ApiDefinitionId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await context.IntegrationProfiles.AddAsync(chatProfile);
        await context.SaveChangesAsync();

        // Seed Field Mappings
        var messageMapping = new FieldMapping
        {
            MappingId = Guid.NewGuid(),
            ProfileId = chatProfile.ProfileId,
            SourceField = "userMessage",
            TargetField = "messages[0].content",
            TransformationRule = "direct",
            IsRequired = true
        };

        await context.FieldMappings.AddAsync(messageMapping);
        await context.SaveChangesAsync();

        // Seed Prompts
        var systemPrompt = new Prompt
        {
            PromptId = Guid.NewGuid(),
            FacilityId = null,
            Name = "Healthcare Assistant System Prompt",
            Description = "Base system prompt for healthcare AI assistant",
            PromptText = "You are a helpful AI healthcare assistant. Provide accurate, empathetic responses while maintaining patient privacy.",
            Language = "en",
            Version = "1.0",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await context.Prompts.AddAsync(systemPrompt);
        await context.SaveChangesAsync();

        // Seed Tools
        var appointmentTool = new Tool
        {
            ToolId = Guid.NewGuid(),
            FacilityId = null,
            Name = "Schedule Appointment",
            Description = "Schedule a patient appointment",
            FunctionSchema = "{\"name\":\"schedule_appointment\",\"parameters\":{\"type\":\"object\",\"properties\":{\"date\":{\"type\":\"string\"},\"time\":{\"type\":\"string\"}}}}",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await context.Tools.AddAsync(appointmentTool);
        await context.SaveChangesAsync();

        // Seed Workflows
        var triageWorkflow = new Workflow
        {
            WorkflowId = Guid.NewGuid(),
            FacilityId = null,
            Name = "Patient Triage Workflow",
            Description = "AI-powered patient triage and routing",
            Steps = "[{\"step\":1,\"action\":\"collect_symptoms\"},{\"step\":2,\"action\":\"assess_urgency\"},{\"step\":3,\"action\":\"route_to_provider\"}]",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await context.Workflows.AddAsync(triageWorkflow);
        await context.SaveChangesAsync();

        // Seed Workflow Assignment
        var workflowAssignment = new WorkflowAssignment
        {
            AssignmentId = Guid.NewGuid(),
            WorkflowId = triageWorkflow.WorkflowId,
            UserId = managerUser.UserId,
            FacilityId = facility1.FacilityId,
            IsActive = true,
            AssignedAt = DateTime.UtcNow
        };

        await context.WorkflowAssignments.AddAsync(workflowAssignment);
        await context.SaveChangesAsync();

        // Seed AI Providers
        var openAiProvider = new AIProvider
        {
            ProviderId = Guid.NewGuid(),
            FacilityId = facility1.FacilityId,
            UserId = null,
            ProviderName = "OpenAI",
            ApiKey = "sk-placeholder-key",
            Model = "gpt-4",
            Temperature = 0.7m,
            MaxTokens = 2000,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await context.AIProviders.AddAsync(openAiProvider);
        await context.SaveChangesAsync();

        // Seed AI Quota
        var quota = new AIQuota
        {
            QuotaId = Guid.NewGuid(),
            FacilityId = facility1.FacilityId,
            UserId = null,
            TokenLimit = 1000000,
            TokensUsed = 0,
            ResetPeriod = "monthly",
            LastReset = DateTime.UtcNow
        };

        await context.AIQuotas.AddAsync(quota);
        await context.SaveChangesAsync();

        // Seed Audit Log
        var auditLog = new AuditLog
        {
            LogId = Guid.NewGuid(),
            ActionType = AuditActionType.Create,
            EntityType = "User",
            EntityId = adminUser.UserId,
            UserId = adminUser.UserId,
            FacilityId = facility1.FacilityId,
            Changes = "{\"action\":\"initial_seed\",\"user\":\"admin\"}",
            Timestamp = DateTime.UtcNow
        };

        await context.AuditLogs.AddAsync(auditLog);
        await context.SaveChangesAsync();

        Console.WriteLine("✅ Database seeded successfully!");
    }
}
