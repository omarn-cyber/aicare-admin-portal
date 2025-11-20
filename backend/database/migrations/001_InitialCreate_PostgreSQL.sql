-- =============================================
-- AI-Care Platform Core - Initial Database Schema
-- Database Provider: PostgreSQL
-- Version: 1.0
-- =============================================

-- Create Facilities table
CREATE TABLE "Facilities" (
    "Id" SERIAL PRIMARY KEY,
    "FacilityId" UUID UNIQUE NOT NULL DEFAULT gen_random_uuid(),
    "Name" VARCHAR(200) NOT NULL,
    "Location" VARCHAR(500),
    "ContactEmail" VARCHAR(100),
    "ContactPhone" VARCHAR(50),
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP
);
CREATE INDEX "IX_Facilities_FacilityId" ON "Facilities"("FacilityId");
CREATE INDEX "IX_Facilities_IsActive" ON "Facilities"("IsActive");

-- Create Users table
CREATE TABLE "Users" (
    "Id" SERIAL PRIMARY KEY,
    "UserId" UUID UNIQUE NOT NULL DEFAULT gen_random_uuid(),
    "FacilityId" UUID NOT NULL,
    "Username" VARCHAR(50) UNIQUE NOT NULL,
    "Email" VARCHAR(100) UNIQUE NOT NULL,
    "PasswordHash" VARCHAR(500) NOT NULL,
    "FullName" VARCHAR(200),
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP,
    FOREIGN KEY ("FacilityId") REFERENCES "Facilities"("FacilityId")
);
CREATE INDEX "IX_Users_UserId" ON "Users"("UserId");
CREATE INDEX "IX_Users_FacilityId" ON "Users"("FacilityId");
CREATE INDEX "IX_Users_Username" ON "Users"("Username");
CREATE INDEX "IX_Users_Email" ON "Users"("Email");

-- Create Roles table
CREATE TABLE "Roles" (
    "Id" SERIAL PRIMARY KEY,
    "RoleId" UUID UNIQUE NOT NULL DEFAULT gen_random_uuid(),
    "Name" VARCHAR(100) UNIQUE NOT NULL,
    "Description" VARCHAR(500),
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);
CREATE INDEX "IX_Roles_RoleId" ON "Roles"("RoleId");
CREATE INDEX "IX_Roles_Name" ON "Roles"("Name");

-- Create UserRoleAssignments table
CREATE TABLE "UserRoleAssignments" (
    "Id" SERIAL PRIMARY KEY,
    "AssignmentId" UUID UNIQUE NOT NULL DEFAULT gen_random_uuid(),
    "UserId" UUID NOT NULL,
    "RoleId" UUID NOT NULL,
    "AssignedAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY ("UserId") REFERENCES "Users"("UserId"),
    FOREIGN KEY ("RoleId") REFERENCES "Roles"("RoleId")
);
CREATE INDEX "IX_UserRoleAssignments_AssignmentId" ON "UserRoleAssignments"("AssignmentId");
CREATE INDEX "IX_UserRoleAssignments_UserId" ON "UserRoleAssignments"("UserId");
CREATE INDEX "IX_UserRoleAssignments_RoleId" ON "UserRoleAssignments"("RoleId");

-- Create ApiDefinitions table (UIL)
CREATE TABLE "ApiDefinitions" (
    "Id" SERIAL PRIMARY KEY,
    "ApiDefinitionId" UUID UNIQUE NOT NULL DEFAULT gen_random_uuid(),
    "FacilityId" UUID NOT NULL,
    "Name" VARCHAR(200) NOT NULL,
    "BaseUrl" VARCHAR(500) NOT NULL,
    "PathTemplate" VARCHAR(500),
    "Method" VARCHAR(10) NOT NULL,
    "AuthType" VARCHAR(50),
    "Headers" TEXT,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP,
    FOREIGN KEY ("FacilityId") REFERENCES "Facilities"("FacilityId")
);
CREATE INDEX "IX_ApiDefinitions_ApiDefinitionId" ON "ApiDefinitions"("ApiDefinitionId");
CREATE INDEX "IX_ApiDefinitions_FacilityId" ON "ApiDefinitions"("FacilityId");
CREATE INDEX "IX_ApiDefinitions_Name" ON "ApiDefinitions"("Name");

-- Create IntegrationProfiles table (UIL)
CREATE TABLE "IntegrationProfiles" (
    "Id" SERIAL PRIMARY KEY,
    "ProfileId" UUID UNIQUE NOT NULL DEFAULT gen_random_uuid(),
    "FacilityId" UUID NOT NULL,
    "ApiDefinitionId" UUID NOT NULL,
    "ActionType" VARCHAR(100) NOT NULL,
    "DataType" VARCHAR(100),
    "Configuration" TEXT,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP,
    FOREIGN KEY ("FacilityId") REFERENCES "Facilities"("FacilityId"),
    FOREIGN KEY ("ApiDefinitionId") REFERENCES "ApiDefinitions"("ApiDefinitionId")
);
CREATE INDEX "IX_IntegrationProfiles_ProfileId" ON "IntegrationProfiles"("ProfileId");
CREATE INDEX "IX_IntegrationProfiles_FacilityId" ON "IntegrationProfiles"("FacilityId");
CREATE INDEX "IX_IntegrationProfiles_ApiDefinitionId" ON "IntegrationProfiles"("ApiDefinitionId");

-- Create FieldMappings table (UIL)
CREATE TABLE "FieldMappings" (
    "Id" SERIAL PRIMARY KEY,
    "MappingId" UUID UNIQUE NOT NULL DEFAULT gen_random_uuid(),
    "ProfileId" UUID NOT NULL,
    "SourceField" VARCHAR(200) NOT NULL,
    "TargetField" VARCHAR(200) NOT NULL,
    "TransformationRule" TEXT,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY ("ProfileId") REFERENCES "IntegrationProfiles"("ProfileId")
);
CREATE INDEX "IX_FieldMappings_MappingId" ON "FieldMappings"("MappingId");
CREATE INDEX "IX_FieldMappings_ProfileId" ON "FieldMappings"("ProfileId");

-- Create Prompts table (ACE)
CREATE TABLE "Prompts" (
    "Id" SERIAL PRIMARY KEY,
    "PromptId" UUID UNIQUE NOT NULL DEFAULT gen_random_uuid(),
    "FacilityId" UUID NOT NULL,
    "Name" VARCHAR(200) NOT NULL,
    "Description" TEXT,
    "Template" TEXT NOT NULL,
    "Language" VARCHAR(50),
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP,
    FOREIGN KEY ("FacilityId") REFERENCES "Facilities"("FacilityId")
);
CREATE INDEX "IX_Prompts_PromptId" ON "Prompts"("PromptId");
CREATE INDEX "IX_Prompts_FacilityId" ON "Prompts"("FacilityId");
CREATE INDEX "IX_Prompts_Name" ON "Prompts"("Name");

-- Create Tools table (ACE)
CREATE TABLE "Tools" (
    "Id" SERIAL PRIMARY KEY,
    "ToolId" UUID UNIQUE NOT NULL DEFAULT gen_random_uuid(),
    "FacilityId" UUID NOT NULL,
    "Name" VARCHAR(200) NOT NULL,
    "Description" TEXT,
    "FunctionSchema" TEXT NOT NULL,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP,
    FOREIGN KEY ("FacilityId") REFERENCES "Facilities"("FacilityId")
);
CREATE INDEX "IX_Tools_ToolId" ON "Tools"("ToolId");
CREATE INDEX "IX_Tools_FacilityId" ON "Tools"("FacilityId");
CREATE INDEX "IX_Tools_Name" ON "Tools"("Name");

-- Create Workflows table (ACE)
CREATE TABLE "Workflows" (
    "Id" SERIAL PRIMARY KEY,
    "WorkflowId" UUID UNIQUE NOT NULL DEFAULT gen_random_uuid(),
    "FacilityId" UUID NOT NULL,
    "Name" VARCHAR(200) NOT NULL,
    "Description" TEXT,
    "Definition" TEXT NOT NULL,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP,
    FOREIGN KEY ("FacilityId") REFERENCES "Facilities"("FacilityId")
);
CREATE INDEX "IX_Workflows_WorkflowId" ON "Workflows"("WorkflowId");
CREATE INDEX "IX_Workflows_FacilityId" ON "Workflows"("FacilityId");
CREATE INDEX "IX_Workflows_Name" ON "Workflows"("Name");

-- Create WorkflowAssignments table (ACE)
CREATE TABLE "WorkflowAssignments" (
    "Id" SERIAL PRIMARY KEY,
    "AssignmentId" UUID UNIQUE NOT NULL DEFAULT gen_random_uuid(),
    "WorkflowId" UUID NOT NULL,
    "FacilityId" UUID NOT NULL,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "AssignedAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY ("WorkflowId") REFERENCES "Workflows"("WorkflowId"),
    FOREIGN KEY ("FacilityId") REFERENCES "Facilities"("FacilityId")
);
CREATE INDEX "IX_WorkflowAssignments_AssignmentId" ON "WorkflowAssignments"("AssignmentId");
CREATE INDEX "IX_WorkflowAssignments_WorkflowId" ON "WorkflowAssignments"("WorkflowId");
CREATE INDEX "IX_WorkflowAssignments_FacilityId" ON "WorkflowAssignments"("FacilityId");

-- Create AuditLogs table
CREATE TABLE "AuditLogs" (
    "Id" SERIAL PRIMARY KEY,
    "LogId" UUID UNIQUE NOT NULL DEFAULT gen_random_uuid(),
    "UserId" UUID,
    "FacilityId" UUID NOT NULL,
    "ActionType" VARCHAR(100) NOT NULL,
    "EntityType" VARCHAR(100),
    "EntityId" VARCHAR(100),
    "Details" TEXT,
    "Timestamp" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY ("UserId") REFERENCES "Users"("UserId"),
    FOREIGN KEY ("FacilityId") REFERENCES "Facilities"("FacilityId")
);
CREATE INDEX "IX_AuditLogs_LogId" ON "AuditLogs"("LogId");
CREATE INDEX "IX_AuditLogs_UserId" ON "AuditLogs"("UserId");
CREATE INDEX "IX_AuditLogs_FacilityId" ON "AuditLogs"("FacilityId");
CREATE INDEX "IX_AuditLogs_Timestamp" ON "AuditLogs"("Timestamp");
CREATE INDEX "IX_AuditLogs_ActionType" ON "AuditLogs"("ActionType");

-- Create IntegrationLogs table (UIL)
CREATE TABLE "IntegrationLogs" (
    "Id" SERIAL PRIMARY KEY,
    "LogId" UUID UNIQUE NOT NULL DEFAULT gen_random_uuid(),
    "FacilityId" UUID NOT NULL,
    "ApiDefinitionId" UUID,
    "RequestPayload" TEXT,
    "ResponsePayload" TEXT,
    "StatusCode" INT,
    "ExecutionTime" INT,
    "ErrorMessage" TEXT,
    "Timestamp" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY ("FacilityId") REFERENCES "Facilities"("FacilityId"),
    FOREIGN KEY ("ApiDefinitionId") REFERENCES "ApiDefinitions"("ApiDefinitionId")
);
CREATE INDEX "IX_IntegrationLogs_LogId" ON "IntegrationLogs"("LogId");
CREATE INDEX "IX_IntegrationLogs_FacilityId" ON "IntegrationLogs"("FacilityId");
CREATE INDEX "IX_IntegrationLogs_ApiDefinitionId" ON "IntegrationLogs"("ApiDefinitionId");
CREATE INDEX "IX_IntegrationLogs_Timestamp" ON "IntegrationLogs"("Timestamp");

-- Create AIProviders table
CREATE TABLE "AIProviders" (
    "Id" SERIAL PRIMARY KEY,
    "ProviderId" UUID UNIQUE NOT NULL DEFAULT gen_random_uuid(),
    "FacilityId" UUID NOT NULL,
    "Name" VARCHAR(100) NOT NULL,
    "ApiKey" VARCHAR(500),
    "BaseUrl" VARCHAR(500),
    "ModelName" VARCHAR(100),
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP,
    FOREIGN KEY ("FacilityId") REFERENCES "Facilities"("FacilityId")
);
CREATE INDEX "IX_AIProviders_ProviderId" ON "AIProviders"("ProviderId");
CREATE INDEX "IX_AIProviders_FacilityId" ON "AIProviders"("FacilityId");
CREATE INDEX "IX_AIProviders_Name" ON "AIProviders"("Name");

-- Create AIQuotas table
CREATE TABLE "AIQuotas" (
    "Id" SERIAL PRIMARY KEY,
    "QuotaId" UUID UNIQUE NOT NULL DEFAULT gen_random_uuid(),
    "FacilityId" UUID NOT NULL,
    "ProviderId" UUID NOT NULL,
    "MonthlyLimit" INT NOT NULL,
    "CurrentUsage" INT NOT NULL DEFAULT 0,
    "ResetDate" TIMESTAMP NOT NULL,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY ("FacilityId") REFERENCES "Facilities"("FacilityId"),
    FOREIGN KEY ("ProviderId") REFERENCES "AIProviders"("ProviderId")
);
CREATE INDEX "IX_AIQuotas_QuotaId" ON "AIQuotas"("QuotaId");
CREATE INDEX "IX_AIQuotas_FacilityId" ON "AIQuotas"("FacilityId");
CREATE INDEX "IX_AIQuotas_ProviderId" ON "AIQuotas"("ProviderId");

-- Create TokenUsageLogs table
CREATE TABLE "TokenUsageLogs" (
    "Id" SERIAL PRIMARY KEY,
    "LogId" UUID UNIQUE NOT NULL DEFAULT gen_random_uuid(),
    "FacilityId" UUID NOT NULL,
    "ProviderId" UUID NOT NULL,
    "UserId" UUID,
    "PromptTokens" INT NOT NULL,
    "CompletionTokens" INT NOT NULL,
    "TotalTokens" INT NOT NULL,
    "Cost" DECIMAL(18,6),
    "Timestamp" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY ("FacilityId") REFERENCES "Facilities"("FacilityId"),
    FOREIGN KEY ("ProviderId") REFERENCES "AIProviders"("ProviderId"),
    FOREIGN KEY ("UserId") REFERENCES "Users"("UserId")
);
CREATE INDEX "IX_TokenUsageLogs_LogId" ON "TokenUsageLogs"("LogId");
CREATE INDEX "IX_TokenUsageLogs_FacilityId" ON "TokenUsageLogs"("FacilityId");
CREATE INDEX "IX_TokenUsageLogs_ProviderId" ON "TokenUsageLogs"("ProviderId");
CREATE INDEX "IX_TokenUsageLogs_Timestamp" ON "TokenUsageLogs"("Timestamp");

SELECT 'AI-Care Platform Core database schema created successfully!' AS message;
