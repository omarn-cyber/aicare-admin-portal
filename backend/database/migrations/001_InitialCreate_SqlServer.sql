-- =============================================
-- AI-Care Platform Core - Initial Database Schema
-- Database Provider: SQL Server
-- Version: 1.0
-- =============================================

-- Create Facilities table
CREATE TABLE Facilities (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FacilityId UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    Name NVARCHAR(200) NOT NULL,
    Location NVARCHAR(500),
    ContactEmail NVARCHAR(100),
    ContactPhone NVARCHAR(50),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2,
    INDEX IX_Facilities_FacilityId (FacilityId),
    INDEX IX_Facilities_IsActive (IsActive)
);

-- Create Users table
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    FacilityId UNIQUEIDENTIFIER NOT NULL,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    FullName NVARCHAR(200),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2,
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    INDEX IX_Users_UserId (UserId),
    INDEX IX_Users_FacilityId (FacilityId),
    INDEX IX_Users_Username (Username),
    INDEX IX_Users_Email (Email)
);

-- Create Roles table
CREATE TABLE Roles (
    Id INT PRIMARY KEY IDENTITY(1,1),
    RoleId UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    Name NVARCHAR(100) UNIQUE NOT NULL,
    Description NVARCHAR(500),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    INDEX IX_Roles_RoleId (RoleId),
    INDEX IX_Roles_Name (Name)
);

-- Create UserRoleAssignments table
CREATE TABLE UserRoleAssignments (
    Id INT PRIMARY KEY IDENTITY(1,1),
    AssignmentId UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    UserId UNIQUEIDENTIFIER NOT NULL,
    RoleId UNIQUEIDENTIFIER NOT NULL,
    AssignedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (RoleId) REFERENCES Roles(RoleId),
    INDEX IX_UserRoleAssignments_AssignmentId (AssignmentId),
    INDEX IX_UserRoleAssignments_UserId (UserId),
    INDEX IX_UserRoleAssignments_RoleId (RoleId)
);

-- Create ApiDefinitions table (UIL)
CREATE TABLE ApiDefinitions (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ApiDefinitionId UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    FacilityId UNIQUEIDENTIFIER NOT NULL,
    Name NVARCHAR(200) NOT NULL,
    BaseUrl NVARCHAR(500) NOT NULL,
    PathTemplate NVARCHAR(500),
    Method NVARCHAR(10) NOT NULL,
    AuthType NVARCHAR(50),
    Headers NVARCHAR(MAX),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2,
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    INDEX IX_ApiDefinitions_ApiDefinitionId (ApiDefinitionId),
    INDEX IX_ApiDefinitions_FacilityId (FacilityId),
    INDEX IX_ApiDefinitions_Name (Name)
);

-- Create IntegrationProfiles table (UIL)
CREATE TABLE IntegrationProfiles (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ProfileId UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    FacilityId UNIQUEIDENTIFIER NOT NULL,
    ApiDefinitionId UNIQUEIDENTIFIER NOT NULL,
    ActionType NVARCHAR(100) NOT NULL,
    DataType NVARCHAR(100),
    Configuration NVARCHAR(MAX),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2,
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    FOREIGN KEY (ApiDefinitionId) REFERENCES ApiDefinitions(ApiDefinitionId),
    INDEX IX_IntegrationProfiles_ProfileId (ProfileId),
    INDEX IX_IntegrationProfiles_FacilityId (FacilityId),
    INDEX IX_IntegrationProfiles_ApiDefinitionId (ApiDefinitionId)
);

-- Create FieldMappings table (UIL)
CREATE TABLE FieldMappings (
    Id INT PRIMARY KEY IDENTITY(1,1),
    MappingId UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    ProfileId UNIQUEIDENTIFIER NOT NULL,
    SourceField NVARCHAR(200) NOT NULL,
    TargetField NVARCHAR(200) NOT NULL,
    TransformationRule NVARCHAR(MAX),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY (ProfileId) REFERENCES IntegrationProfiles(ProfileId),
    INDEX IX_FieldMappings_MappingId (MappingId),
    INDEX IX_FieldMappings_ProfileId (ProfileId)
);

-- Create Prompts table (ACE)
CREATE TABLE Prompts (
    Id INT PRIMARY KEY IDENTITY(1,1),
    PromptId UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    FacilityId UNIQUEIDENTIFIER NOT NULL,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    Template NVARCHAR(MAX) NOT NULL,
    Language NVARCHAR(50),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2,
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    INDEX IX_Prompts_PromptId (PromptId),
    INDEX IX_Prompts_FacilityId (FacilityId),
    INDEX IX_Prompts_Name (Name)
);

-- Create Tools table (ACE)
CREATE TABLE Tools (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ToolId UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    FacilityId UNIQUEIDENTIFIER NOT NULL,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    FunctionSchema NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2,
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    INDEX IX_Tools_ToolId (ToolId),
    INDEX IX_Tools_FacilityId (FacilityId),
    INDEX IX_Tools_Name (Name)
);

-- Create Workflows table (ACE)
CREATE TABLE Workflows (
    Id INT PRIMARY KEY IDENTITY(1,1),
    WorkflowId UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    FacilityId UNIQUEIDENTIFIER NOT NULL,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    Definition NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2,
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    INDEX IX_Workflows_WorkflowId (WorkflowId),
    INDEX IX_Workflows_FacilityId (FacilityId),
    INDEX IX_Workflows_Name (Name)
);

-- Create WorkflowAssignments table (ACE)
CREATE TABLE WorkflowAssignments (
    Id INT PRIMARY KEY IDENTITY(1,1),
    AssignmentId UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    WorkflowId UNIQUEIDENTIFIER NOT NULL,
    FacilityId UNIQUEIDENTIFIER NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    AssignedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY (WorkflowId) REFERENCES Workflows(WorkflowId),
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    INDEX IX_WorkflowAssignments_AssignmentId (AssignmentId),
    INDEX IX_WorkflowAssignments_WorkflowId (WorkflowId),
    INDEX IX_WorkflowAssignments_FacilityId (FacilityId)
);

-- Create AuditLogs table
CREATE TABLE AuditLogs (
    Id INT PRIMARY KEY IDENTITY(1,1),
    LogId UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    UserId UNIQUEIDENTIFIER,
    FacilityId UNIQUEIDENTIFIER NOT NULL,
    ActionType NVARCHAR(100) NOT NULL,
    EntityType NVARCHAR(100),
    EntityId NVARCHAR(100),
    Details NVARCHAR(MAX),
    Timestamp DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    INDEX IX_AuditLogs_LogId (LogId),
    INDEX IX_AuditLogs_UserId (UserId),
    INDEX IX_AuditLogs_FacilityId (FacilityId),
    INDEX IX_AuditLogs_Timestamp (Timestamp),
    INDEX IX_AuditLogs_ActionType (ActionType)
);

-- Create IntegrationLogs table (UIL)
CREATE TABLE IntegrationLogs (
    Id INT PRIMARY KEY IDENTITY(1,1),
    LogId UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    FacilityId UNIQUEIDENTIFIER NOT NULL,
    ApiDefinitionId UNIQUEIDENTIFIER,
    RequestPayload NVARCHAR(MAX),
    ResponsePayload NVARCHAR(MAX),
    StatusCode INT,
    ExecutionTime INT,
    ErrorMessage NVARCHAR(MAX),
    Timestamp DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    FOREIGN KEY (ApiDefinitionId) REFERENCES ApiDefinitions(ApiDefinitionId),
    INDEX IX_IntegrationLogs_LogId (LogId),
    INDEX IX_IntegrationLogs_FacilityId (FacilityId),
    INDEX IX_IntegrationLogs_ApiDefinitionId (ApiDefinitionId),
    INDEX IX_IntegrationLogs_Timestamp (Timestamp)
);

-- Create AIProviders table
CREATE TABLE AIProviders (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ProviderId UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    FacilityId UNIQUEIDENTIFIER NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    ApiKey NVARCHAR(500),
    BaseUrl NVARCHAR(500),
    ModelName NVARCHAR(100),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2,
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    INDEX IX_AIProviders_ProviderId (ProviderId),
    INDEX IX_AIProviders_FacilityId (FacilityId),
    INDEX IX_AIProviders_Name (Name)
);

-- Create AIQuotas table
CREATE TABLE AIQuotas (
    Id INT PRIMARY KEY IDENTITY(1,1),
    QuotaId UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    FacilityId UNIQUEIDENTIFIER NOT NULL,
    ProviderId UNIQUEIDENTIFIER NOT NULL,
    MonthlyLimit INT NOT NULL,
    CurrentUsage INT NOT NULL DEFAULT 0,
    ResetDate DATETIME2 NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    FOREIGN KEY (ProviderId) REFERENCES AIProviders(ProviderId),
    INDEX IX_AIQuotas_QuotaId (QuotaId),
    INDEX IX_AIQuotas_FacilityId (FacilityId),
    INDEX IX_AIQuotas_ProviderId (ProviderId)
);

-- Create TokenUsageLogs table
CREATE TABLE TokenUsageLogs (
    Id INT PRIMARY KEY IDENTITY(1,1),
    LogId UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    FacilityId UNIQUEIDENTIFIER NOT NULL,
    ProviderId UNIQUEIDENTIFIER NOT NULL,
    UserId UNIQUEIDENTIFIER,
    PromptTokens INT NOT NULL,
    CompletionTokens INT NOT NULL,
    TotalTokens INT NOT NULL,
    Cost DECIMAL(18,6),
    Timestamp DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    FOREIGN KEY (ProviderId) REFERENCES AIProviders(ProviderId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    INDEX IX_TokenUsageLogs_LogId (LogId),
    INDEX IX_TokenUsageLogs_FacilityId (FacilityId),
    INDEX IX_TokenUsageLogs_ProviderId (ProviderId),
    INDEX IX_TokenUsageLogs_Timestamp (Timestamp)
);

PRINT 'AI-Care Platform Core database schema created successfully!';
