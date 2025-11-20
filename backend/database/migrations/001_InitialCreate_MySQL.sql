-- =============================================
-- AI-Care Platform Core - Initial Database Schema
-- Database Provider: MySQL
-- Version: 1.0
-- =============================================

-- Create Facilities table
CREATE TABLE Facilities (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    FacilityId CHAR(36) UNIQUE NOT NULL,
    Name VARCHAR(200) NOT NULL,
    Location VARCHAR(500),
    ContactEmail VARCHAR(100),
    ContactPhone VARCHAR(50),
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME,
    INDEX IX_Facilities_FacilityId (FacilityId),
    INDEX IX_Facilities_IsActive (IsActive)
);

-- Create Users table
CREATE TABLE Users (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    UserId CHAR(36) UNIQUE NOT NULL,
    FacilityId CHAR(36) NOT NULL,
    Username VARCHAR(50) UNIQUE NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL,
    PasswordHash VARCHAR(500) NOT NULL,
    FullName VARCHAR(200),
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME,
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    INDEX IX_Users_UserId (UserId),
    INDEX IX_Users_FacilityId (FacilityId),
    INDEX IX_Users_Username (Username),
    INDEX IX_Users_Email (Email)
);

-- Create Roles table
CREATE TABLE Roles (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    RoleId CHAR(36) UNIQUE NOT NULL,
    Name VARCHAR(100) UNIQUE NOT NULL,
    Description VARCHAR(500),
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    INDEX IX_Roles_RoleId (RoleId),
    INDEX IX_Roles_Name (Name)
);

-- Create UserRoleAssignments table
CREATE TABLE UserRoleAssignments (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    AssignmentId CHAR(36) UNIQUE NOT NULL,
    UserId CHAR(36) NOT NULL,
    RoleId CHAR(36) NOT NULL,
    AssignedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (RoleId) REFERENCES Roles(RoleId),
    INDEX IX_UserRoleAssignments_AssignmentId (AssignmentId),
    INDEX IX_UserRoleAssignments_UserId (UserId),
    INDEX IX_UserRoleAssignments_RoleId (RoleId)
);

-- Create ApiDefinitions table (UIL)
CREATE TABLE ApiDefinitions (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    ApiDefinitionId CHAR(36) UNIQUE NOT NULL,
    FacilityId CHAR(36) NOT NULL,
    Name VARCHAR(200) NOT NULL,
    BaseUrl VARCHAR(500) NOT NULL,
    PathTemplate VARCHAR(500),
    Method VARCHAR(10) NOT NULL,
    AuthType VARCHAR(50),
    Headers TEXT,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME,
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    INDEX IX_ApiDefinitions_ApiDefinitionId (ApiDefinitionId),
    INDEX IX_ApiDefinitions_FacilityId (FacilityId),
    INDEX IX_ApiDefinitions_Name (Name)
);

-- Create IntegrationProfiles table (UIL)
CREATE TABLE IntegrationProfiles (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    ProfileId CHAR(36) UNIQUE NOT NULL,
    FacilityId CHAR(36) NOT NULL,
    ApiDefinitionId CHAR(36) NOT NULL,
    ActionType VARCHAR(100) NOT NULL,
    DataType VARCHAR(100),
    Configuration TEXT,
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME,
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    FOREIGN KEY (ApiDefinitionId) REFERENCES ApiDefinitions(ApiDefinitionId),
    INDEX IX_IntegrationProfiles_ProfileId (ProfileId),
    INDEX IX_IntegrationProfiles_FacilityId (FacilityId),
    INDEX IX_IntegrationProfiles_ApiDefinitionId (ApiDefinitionId)
);

-- Create FieldMappings table (UIL)
CREATE TABLE FieldMappings (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    MappingId CHAR(36) UNIQUE NOT NULL,
    ProfileId CHAR(36) NOT NULL,
    SourceField VARCHAR(200) NOT NULL,
    TargetField VARCHAR(200) NOT NULL,
    TransformationRule TEXT,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (ProfileId) REFERENCES IntegrationProfiles(ProfileId),
    INDEX IX_FieldMappings_MappingId (MappingId),
    INDEX IX_FieldMappings_ProfileId (ProfileId)
);

-- Create Prompts table (ACE)
CREATE TABLE Prompts (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    PromptId CHAR(36) UNIQUE NOT NULL,
    FacilityId CHAR(36) NOT NULL,
    Name VARCHAR(200) NOT NULL,
    Description TEXT,
    Template TEXT NOT NULL,
    Language VARCHAR(50),
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME,
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    INDEX IX_Prompts_PromptId (PromptId),
    INDEX IX_Prompts_FacilityId (FacilityId),
    INDEX IX_Prompts_Name (Name)
);

-- Create Tools table (ACE)
CREATE TABLE Tools (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    ToolId CHAR(36) UNIQUE NOT NULL,
    FacilityId CHAR(36) NOT NULL,
    Name VARCHAR(200) NOT NULL,
    Description TEXT,
    FunctionSchema TEXT NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME,
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    INDEX IX_Tools_ToolId (ToolId),
    INDEX IX_Tools_FacilityId (FacilityId),
    INDEX IX_Tools_Name (Name)
);

-- Create Workflows table (ACE)
CREATE TABLE Workflows (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    WorkflowId CHAR(36) UNIQUE NOT NULL,
    FacilityId CHAR(36) NOT NULL,
    Name VARCHAR(200) NOT NULL,
    Description TEXT,
    Definition TEXT NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME,
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    INDEX IX_Workflows_WorkflowId (WorkflowId),
    INDEX IX_Workflows_FacilityId (FacilityId),
    INDEX IX_Workflows_Name (Name)
);

-- Create WorkflowAssignments table (ACE)
CREATE TABLE WorkflowAssignments (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    AssignmentId CHAR(36) UNIQUE NOT NULL,
    WorkflowId CHAR(36) NOT NULL,
    FacilityId CHAR(36) NOT NULL,
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    AssignedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (WorkflowId) REFERENCES Workflows(WorkflowId),
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    INDEX IX_WorkflowAssignments_AssignmentId (AssignmentId),
    INDEX IX_WorkflowAssignments_WorkflowId (WorkflowId),
    INDEX IX_WorkflowAssignments_FacilityId (FacilityId)
);

-- Create AuditLogs table
CREATE TABLE AuditLogs (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    LogId CHAR(36) UNIQUE NOT NULL,
    UserId CHAR(36),
    FacilityId CHAR(36) NOT NULL,
    ActionType VARCHAR(100) NOT NULL,
    EntityType VARCHAR(100),
    EntityId VARCHAR(100),
    Details TEXT,
    Timestamp DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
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
    Id INT PRIMARY KEY AUTO_INCREMENT,
    LogId CHAR(36) UNIQUE NOT NULL,
    FacilityId CHAR(36) NOT NULL,
    ApiDefinitionId CHAR(36),
    RequestPayload TEXT,
    ResponsePayload TEXT,
    StatusCode INT,
    ExecutionTime INT,
    ErrorMessage TEXT,
    Timestamp DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    FOREIGN KEY (ApiDefinitionId) REFERENCES ApiDefinitions(ApiDefinitionId),
    INDEX IX_IntegrationLogs_LogId (LogId),
    INDEX IX_IntegrationLogs_FacilityId (FacilityId),
    INDEX IX_IntegrationLogs_ApiDefinitionId (ApiDefinitionId),
    INDEX IX_IntegrationLogs_Timestamp (Timestamp)
);

-- Create AIProviders table
CREATE TABLE AIProviders (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    ProviderId CHAR(36) UNIQUE NOT NULL,
    FacilityId CHAR(36) NOT NULL,
    Name VARCHAR(100) NOT NULL,
    ApiKey VARCHAR(500),
    BaseUrl VARCHAR(500),
    ModelName VARCHAR(100),
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME,
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    INDEX IX_AIProviders_ProviderId (ProviderId),
    INDEX IX_AIProviders_FacilityId (FacilityId),
    INDEX IX_AIProviders_Name (Name)
);

-- Create AIQuotas table
CREATE TABLE AIQuotas (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    QuotaId CHAR(36) UNIQUE NOT NULL,
    FacilityId CHAR(36) NOT NULL,
    ProviderId CHAR(36) NOT NULL,
    MonthlyLimit INT NOT NULL,
    CurrentUsage INT NOT NULL DEFAULT 0,
    ResetDate DATETIME NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    FOREIGN KEY (ProviderId) REFERENCES AIProviders(ProviderId),
    INDEX IX_AIQuotas_QuotaId (QuotaId),
    INDEX IX_AIQuotas_FacilityId (FacilityId),
    INDEX IX_AIQuotas_ProviderId (ProviderId)
);

-- Create TokenUsageLogs table
CREATE TABLE TokenUsageLogs (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    LogId CHAR(36) UNIQUE NOT NULL,
    FacilityId CHAR(36) NOT NULL,
    ProviderId CHAR(36) NOT NULL,
    UserId CHAR(36),
    PromptTokens INT NOT NULL,
    CompletionTokens INT NOT NULL,
    TotalTokens INT NOT NULL,
    Cost DECIMAL(18,6),
    Timestamp DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (FacilityId) REFERENCES Facilities(FacilityId),
    FOREIGN KEY (ProviderId) REFERENCES AIProviders(ProviderId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    INDEX IX_TokenUsageLogs_LogId (LogId),
    INDEX IX_TokenUsageLogs_FacilityId (FacilityId),
    INDEX IX_TokenUsageLogs_ProviderId (ProviderId),
    INDEX IX_TokenUsageLogs_Timestamp (Timestamp)
);

SELECT 'AI-Care Platform Core database schema created successfully!' AS Message;
