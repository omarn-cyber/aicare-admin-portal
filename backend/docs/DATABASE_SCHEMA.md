# AI-Care Platform Core v1.0 - Database Schema Design

## Overview

This document defines the complete database schema for the AI-Care Platform Core, supporting multi-tenancy, audit trails, and all core entities.

**Design Principles:**
- **Dual-Identifier Pattern**: Each table has both INT (internal PK) and GUID (external identifier)
- **Multi-Tenant**: Facility-based isolation with `FacilityId` foreign keys
- **Vendor-Agnostic**: Compatible with SQL Server, MySQL, and PostgreSQL
- **Normalized**: 3NF with strategic denormalization for performance
- **Auditable**: Complete audit trail for all critical operations
- **Scalable**: Indexed for common query patterns

---

## Dual-Identifier Pattern

**Every table follows this standard pattern:**

```sql
CREATE TABLE example_table (
    -- Internal database key (auto-increment, clustered index)
    id                 INT PRIMARY KEY IDENTITY(1,1),
    
    -- External identifier (GUID, exposed in APIs)
    exampleId          UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    
    -- Foreign keys reference GUIDs (not INT ids)
    facilityId         UNIQUEIDENTIFIER NOT NULL,
    
    -- Other fields...
    ...
);
```

**Why Dual Identifiers?**

1. **Performance**: INT primary keys provide faster joins and smaller indexes
2. **Security**: GUIDs prevent enumeration attacks (can't guess IDs)
3. **Distribution**: GUIDs work across distributed systems without coordination
4. **API Design**: GUIDs in URLs are more secure and professional
5. **Database Efficiency**: INT clustering provides better page density

**Key Rules:**
- ✅ `id` (INT) = Primary Key, clustered index, internal use only
- ✅ `entityId` (GUID) = Unique constraint, exposed in all APIs
- ✅ Foreign keys always reference GUIDs (e.g., `facilityId` → `facilities.facilityId`)
- ✅ APIs never expose the internal `id` field
- ✅ EF Core entities use GUID properties, INT is hidden

---

## Entity Relationship Diagram

```
┌──────────────┐         ┌──────────────┐         ┌──────────────┐
│  facilities  │◄────────┤    users     │────────►│    roles     │
│              │ 1     * │              │ *     * │              │
│ facilityId PK│         │ userId PK    │         │ roleId PK    │
│ name         │         │ facilityId FK│         │ name         │
│ location     │         │ username     │         │ description  │
│ contactEmail │         │ email        │         │ permissions  │
│ isActive     │         │ passwordHash │         └──────────────┘
└──────────────┘         │ isActive     │                │
       │                 └──────────────┘                │
       │                        │                        │
       │                        │                        │
       │                        └────────────────────────┘
       │                                 │
       │                                 │
       │                        ┌────────▼──────────┐
       │                        │ user_role_assign  │
       │                        │                   │
       │                        │ assignmentId PK   │
       │                        │ userId FK         │
       │                        │ roleId FK         │
       │                        └───────────────────┘
       │
       ├────────────────────────────────────────────────────┐
       │                                                     │
       ▼                                                     ▼
┌──────────────┐                                    ┌──────────────┐
│  workflows   │                                    │ api_defs     │
│              │                                    │              │
│ workflowId PK│                                    │ apiDefId PK  │
│ facilityId FK│                                    │ facilityId FK│
│ name         │                                    │ name         │
│ description  │                                    │ baseUrl      │
│ definition   │                                    │ pathTemplate │
│ isActive     │                                    │ method       │
└──────────────┘                                    └──────────────┘
       │                                                     │
       │                                                     │
       ▼                                                     ▼
┌──────────────┐                                    ┌──────────────┐
│ workflow_    │                                    │ integration_ │
│ assignments  │                                    │ profiles     │
│              │                                    │              │
│ assignmentId │                                    │ profileId PK │
│ workflowId FK│                                    │ facilityId FK│
│ userId FK    │                                    │ actionType   │
│ facilityId FK│                                    │ dataType     │
│ isActive     │                                    │ endpoint     │
└──────────────┘                                    │ method       │
                                                    │ authType     │
┌──────────────┐                                    │ headers      │
│   prompts    │                                    │ timeoutMs    │
│              │                                    │ retryPolicy  │
│ promptId PK  │                                    └──────────────┘
│ facilityId FK│                                            │
│ name         │                                            │
│ description  │                                            ▼
│ template     │                                    ┌──────────────┐
│ variables    │                                    │ field_       │
│ category     │                                    │ mappings     │
│ language     │                                    │              │
└──────────────┘                                    │ mappingId PK │
                                                    │ profileId FK │
┌──────────────┐                                    │ sourceField  │
│    tools     │                                    │ targetField  │
│              │                                    │ transform    │
│ toolId PK    │                                    │ required     │
│ facilityId FK│                                    └──────────────┘
│ name         │
│ description  │                                    ┌──────────────┐
│ type         │                                    │ integration_ │
│ config       │                                    │ logs         │
└──────────────┘                                    │              │
                                                    │ logId PK     │
┌──────────────┐                                    │ profileId FK │
│ audit_logs   │                                    │ correlationId│
│              │                                    │ request      │
│ logId PK     │                                    │ response     │
│ timestamp    │                                    │ statusCode   │
│ userId FK    │                                    │ duration     │
│ facilityId FK│                                    │ timestamp    │
│ actionType   │                                    └──────────────┘
│ entityType   │
│ entityId     │
│ oldValue     │
│ newValue     │
│ ipAddress    │
└──────────────┘
```

---

## Table Definitions

### 1. facilities (Tenant Registry)

**Purpose**: Represents healthcare facilities (tenants) in the system.

```sql
CREATE TABLE facilities (
    -- Internal database key
    id                 INT PRIMARY KEY IDENTITY(1,1),
    
    -- External identifier (exposed in APIs)
    facilityId         UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    name               NVARCHAR(200) NOT NULL,
    location           NVARCHAR(500) NOT NULL,
    contactEmail       NVARCHAR(100) NOT NULL,
    contactPhone       NVARCHAR(50),
    isActive           BIT NOT NULL DEFAULT 1,
    createdAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    updatedAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    createdBy          UNIQUEIDENTIFIER,
    updatedBy          UNIQUEIDENTIFIER,
    
    CONSTRAINT UK_facilities_name UNIQUE (name),
    INDEX IX_facilities_isActive (isActive),
    INDEX IX_facilities_name (name)
);
```

**Fields:**
- `facilityId`: Primary key (GUID)
- `name`: Facility name (unique)
- `location`: Physical address
- `contactEmail`: Primary contact email
- `contactPhone`: Primary contact phone
- `isActive`: Soft delete flag
- Audit fields: `createdAt`, `updatedAt`, `createdBy`, `updatedBy`

---

### 2. users

**Purpose**: System users with authentication credentials.

```sql
CREATE TABLE users (
    -- Internal database key
    id                 INT PRIMARY KEY IDENTITY(1,1),
    
    -- External identifier (exposed in APIs)
    userId             UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    facilityId         UNIQUEIDENTIFIER NOT NULL,
    username           NVARCHAR(50) NOT NULL,
    email              NVARCHAR(100) NOT NULL,
    passwordHash       NVARCHAR(255) NOT NULL,
    fullName           NVARCHAR(200) NOT NULL,
    isActive           BIT NOT NULL DEFAULT 1,
    lastLoginAt        DATETIME2,
    createdAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    updatedAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    createdBy          UNIQUEIDENTIFIER,
    updatedBy          UNIQUEIDENTIFIER,
    
    CONSTRAINT FK_users_facilityId FOREIGN KEY (facilityId) 
        REFERENCES facilities(facilityId) ON DELETE CASCADE,
    CONSTRAINT UK_users_username UNIQUE (username),
    CONSTRAINT UK_users_email UNIQUE (email),
    INDEX IX_users_facilityId (facilityId),
    INDEX IX_users_email (email),
    INDEX IX_users_isActive (isActive)
);
```

**Fields:**
- `userId`: Primary key (GUID)
- `facilityId`: Foreign key to facilities (tenant isolation)
- `username`: Unique username for login
- `email`: Unique email address
- `passwordHash`: BCrypt hashed password
- `fullName`: User's full name
- `isActive`: Account status
- `lastLoginAt`: Last successful login timestamp

---

### 3. roles

**Purpose**: Role definitions for RBAC.

```sql
CREATE TABLE roles (
    -- Internal database key
    id                 INT PRIMARY KEY IDENTITY(1,1),
    
    -- External identifier (exposed in APIs)
    roleId             UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    name               NVARCHAR(100) NOT NULL,
    description        NVARCHAR(500),
    permissions        NVARCHAR(MAX), -- JSON array of permission strings
    isSystem           BIT NOT NULL DEFAULT 0, -- System roles cannot be deleted
    createdAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    updatedAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    createdBy          UNIQUEIDENTIFIER,
    updatedBy          UNIQUEIDENTIFIER,
    
    CONSTRAINT UK_roles_name UNIQUE (name),
    INDEX IX_roles_name (name)
);
```

**Fields:**
- `roleId`: Primary key (GUID)
- `name`: Role name (e.g., "GlobalAdmin", "Doctor", "Nurse")
- `description`: Role description
- `permissions`: JSON array of permission strings (e.g., `["users.read", "users.write"]`)
- `isSystem`: System roles (cannot be deleted)

**Predefined Roles:**
- `GlobalAdmin`: Full system access
- `FacilityAdmin`: Facility-level administration
- `Doctor`: Clinical user with patient access
- `Nurse`: Clinical user with limited access
- `Viewer`: Read-only access

---

### 4. user_role_assignments

**Purpose**: Many-to-many mapping between users and roles.

```sql
CREATE TABLE user_role_assignments (
    -- Internal database key
    id                 INT PRIMARY KEY IDENTITY(1,1),
    
    -- External identifier (exposed in APIs)
    assignmentId       UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    userId             UNIQUEIDENTIFIER NOT NULL,
    roleId             UNIQUEIDENTIFIER NOT NULL,
    assignedAt         DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    assignedBy         UNIQUEIDENTIFIER,
    
    CONSTRAINT FK_user_role_userId FOREIGN KEY (userId) 
        REFERENCES users(userId) ON DELETE CASCADE,
    CONSTRAINT FK_user_role_roleId FOREIGN KEY (roleId) 
        REFERENCES roles(roleId) ON DELETE CASCADE,
    CONSTRAINT UK_user_role UNIQUE (userId, roleId),
    INDEX IX_user_role_userId (userId),
    INDEX IX_user_role_roleId (roleId)
);
```

---

### 5. api_definitions (UIL API Catalog)

**Purpose**: Catalog of available APIs in the UIL.

```sql
CREATE TABLE api_definitions (
    -- Internal database key
    id                 INT PRIMARY KEY IDENTITY(1,1),
    
    -- External identifier (exposed in APIs)
    apiDefinitionId    UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    facilityId         UNIQUEIDENTIFIER, -- NULL = global
    name               NVARCHAR(200) NOT NULL,
    description        NVARCHAR(1000),
    baseUrl            NVARCHAR(500) NOT NULL,
    pathTemplate       NVARCHAR(500) NOT NULL,
    method             NVARCHAR(10) NOT NULL, -- GET, POST, PUT, DELETE
    requestSchema      NVARCHAR(MAX), -- JSON schema
    responseSchema     NVARCHAR(MAX), -- JSON schema
    authType           NVARCHAR(50), -- Bearer, ApiKey, Basic
    isActive           BIT NOT NULL DEFAULT 1,
    createdAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    updatedAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    createdBy          UNIQUEIDENTIFIER,
    updatedBy          UNIQUEIDENTIFIER,
    
    CONSTRAINT FK_api_defs_facilityId FOREIGN KEY (facilityId) 
        REFERENCES facilities(facilityId) ON DELETE SET NULL,
    INDEX IX_api_defs_facilityId (facilityId),
    INDEX IX_api_defs_name (name),
    INDEX IX_api_defs_method (method)
);
```

**Fields:**
- `apiDefinitionId`: Primary key (GUID)
- `facilityId`: NULL for global APIs, facility-specific otherwise
- `name`: API name (e.g., "Get Patient Demographics")
- `baseUrl`: Base URL (e.g., "https://api.example.com")
- `pathTemplate`: Path template with variables (e.g., "/patients/{patientId}")
- `method`: HTTP method
- `requestSchema`: JSON schema for request validation
- `responseSchema`: JSON schema for response validation
- `authType`: Authentication method

---

### 6. integration_profiles

**Purpose**: Configuration for UIL integrations.

```sql
CREATE TABLE integration_profiles (
    -- Internal database key
    id                 INT PRIMARY KEY IDENTITY(1,1),
    
    -- External identifier (exposed in APIs)
    profileId          UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    facilityId         UNIQUEIDENTIFIER, -- NULL = global
    actionType         NVARCHAR(100) NOT NULL, -- e.g., "clinical_note_save"
    dataType           NVARCHAR(100) NOT NULL, -- e.g., "ClinicalNote"
    endpoint           NVARCHAR(500) NOT NULL,
    method             NVARCHAR(10) NOT NULL,
    authType           NVARCHAR(50) NOT NULL,
    headers            NVARCHAR(MAX), -- JSON object
    timeoutMs          INT NOT NULL DEFAULT 30000,
    retryPolicy        NVARCHAR(MAX), -- JSON object
    isActive           BIT NOT NULL DEFAULT 1,
    createdAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    updatedAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    createdBy          UNIQUEIDENTIFIER,
    updatedBy          UNIQUEIDENTIFIER,
    
    CONSTRAINT FK_int_profiles_facilityId FOREIGN KEY (facilityId) 
        REFERENCES facilities(facilityId) ON DELETE SET NULL,
    INDEX IX_int_profiles_facilityId (facilityId),
    INDEX IX_int_profiles_actionType (actionType),
    INDEX IX_int_profiles_dataType (dataType)
);
```

**Fields:**
- `profileId`: Primary key (GUID)
- `facilityId`: NULL for global profiles
- `actionType`: Action identifier (e.g., "clinical_note_save")
- `dataType`: Data type being integrated
- `endpoint`: Target endpoint URL
- `method`: HTTP method
- `authType`: Authentication type
- `headers`: Additional headers (JSON)
- `timeoutMs`: Request timeout in milliseconds
- `retryPolicy`: Retry configuration (JSON)

---

### 7. field_mappings

**Purpose**: Field-level data transformations for integrations.

```sql
CREATE TABLE field_mappings (
    -- Internal database key
    id                 INT PRIMARY KEY IDENTITY(1,1),
    
    -- External identifier (exposed in APIs)
    mappingId          UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    profileId          UNIQUEIDENTIFIER NOT NULL,
    sourceField        NVARCHAR(200) NOT NULL,
    targetField        NVARCHAR(200) NOT NULL,
    transformation     NVARCHAR(500), -- e.g., "formatDate(yyyy-MM-dd)"
    required           BIT NOT NULL DEFAULT 0,
    defaultValue       NVARCHAR(500),
    createdAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    
    CONSTRAINT FK_field_mappings_profileId FOREIGN KEY (profileId) 
        REFERENCES integration_profiles(profileId) ON DELETE CASCADE,
    INDEX IX_field_mappings_profileId (profileId)
);
```

---

### 8. prompts (ACE Registry)

**Purpose**: AI prompt templates.

```sql
CREATE TABLE prompts (
    -- Internal database key
    id                 INT PRIMARY KEY IDENTITY(1,1),
    
    -- External identifier (exposed in APIs)
    promptId           UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    facilityId         UNIQUEIDENTIFIER, -- NULL = global
    name               NVARCHAR(200) NOT NULL,
    description        NVARCHAR(1000),
    template           NVARCHAR(MAX) NOT NULL, -- Prompt template with {{variables}}
    variables          NVARCHAR(MAX), -- JSON array of variable definitions
    category           NVARCHAR(100), -- e.g., "Clinical", "Administrative"
    language           NVARCHAR(10) DEFAULT 'en',
    version            INT NOT NULL DEFAULT 1,
    isActive           BIT NOT NULL DEFAULT 1,
    createdAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    updatedAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    createdBy          UNIQUEIDENTIFIER,
    updatedBy          UNIQUEIDENTIFIER,
    
    CONSTRAINT FK_prompts_facilityId FOREIGN KEY (facilityId) 
        REFERENCES facilities(facilityId) ON DELETE SET NULL,
    INDEX IX_prompts_facilityId (facilityId),
    INDEX IX_prompts_category (category),
    INDEX IX_prompts_language (language)
);
```

**Fields:**
- `promptId`: Primary key (GUID)
- `facilityId`: NULL for global prompts
- `name`: Prompt name
- `template`: Prompt template with variables (e.g., "Summarize {{patientName}}'s condition")
- `variables`: JSON array of variable definitions
- `category`: Categorization for organization
- `language`: Language code (ISO 639-1)
- `version`: Version number for tracking changes

---

### 9. tools

**Purpose**: AI tool/function definitions.

```sql
CREATE TABLE tools (
    -- Internal database key
    id                 INT PRIMARY KEY IDENTITY(1,1),
    
    -- External identifier (exposed in APIs)
    toolId             UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    facilityId         UNIQUEIDENTIFIER, -- NULL = global
    name               NVARCHAR(200) NOT NULL,
    description        NVARCHAR(1000),
    type               NVARCHAR(50) NOT NULL, -- e.g., "API", "Function", "Integration"
    config             NVARCHAR(MAX), -- JSON configuration
    isActive           BIT NOT NULL DEFAULT 1,
    createdAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    updatedAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    createdBy          UNIQUEIDENTIFIER,
    updatedBy          UNIQUEIDENTIFIER,
    
    CONSTRAINT FK_tools_facilityId FOREIGN KEY (facilityId) 
        REFERENCES facilities(facilityId) ON DELETE SET NULL,
    INDEX IX_tools_facilityId (facilityId),
    INDEX IX_tools_type (type)
);
```

---

### 10. workflows

**Purpose**: Workflow definitions.

```sql
CREATE TABLE workflows (
    -- Internal database key
    id                 INT PRIMARY KEY IDENTITY(1,1),
    
    -- External identifier (exposed in APIs)
    workflowId         UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    facilityId         UNIQUEIDENTIFIER, -- NULL = global
    name               NVARCHAR(200) NOT NULL,
    description        NVARCHAR(1000),
    definition         NVARCHAR(MAX), -- JSON workflow definition (nodes, edges)
    category           NVARCHAR(100),
    isActive           BIT NOT NULL DEFAULT 1,
    createdAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    updatedAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    createdBy          UNIQUEIDENTIFIER,
    updatedBy          UNIQUEIDENTIFIER,
    
    CONSTRAINT FK_workflows_facilityId FOREIGN KEY (facilityId) 
        REFERENCES facilities(facilityId) ON DELETE SET NULL,
    INDEX IX_workflows_facilityId (facilityId),
    INDEX IX_workflows_category (category)
);
```

---

### 11. workflow_assignments

**Purpose**: Assign workflows to users/facilities.

```sql
CREATE TABLE workflow_assignments (
    -- Internal database key
    id                 INT PRIMARY KEY IDENTITY(1,1),
    
    -- External identifier (exposed in APIs)
    assignmentId       UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    workflowId         UNIQUEIDENTIFIER NOT NULL,
    userId             UNIQUEIDENTIFIER,
    facilityId         UNIQUEIDENTIFIER,
    isActive           BIT NOT NULL DEFAULT 1,
    assignedAt         DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    assignedBy         UNIQUEIDENTIFIER,
    
    CONSTRAINT FK_wf_assign_workflowId FOREIGN KEY (workflowId) 
        REFERENCES workflows(workflowId) ON DELETE CASCADE,
    CONSTRAINT FK_wf_assign_userId FOREIGN KEY (userId) 
        REFERENCES users(userId) ON DELETE CASCADE,
    CONSTRAINT FK_wf_assign_facilityId FOREIGN KEY (facilityId) 
        REFERENCES facilities(facilityId) ON DELETE CASCADE,
    INDEX IX_wf_assign_workflowId (workflowId),
    INDEX IX_wf_assign_userId (userId),
    INDEX IX_wf_assign_facilityId (facilityId)
);
```

---

### 12. audit_logs

**Purpose**: Complete audit trail for compliance.

```sql
CREATE TABLE audit_logs (
    -- Internal database key
    id                 BIGINT PRIMARY KEY IDENTITY(1,1),
    
    -- External identifier (exposed in APIs)
    logId              UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    timestamp          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    userId             UNIQUEIDENTIFIER,
    facilityId         UNIQUEIDENTIFIER,
    actionType         NVARCHAR(50) NOT NULL, -- CREATE, UPDATE, DELETE, LOGIN, etc.
    entityType         NVARCHAR(100) NOT NULL, -- User, Facility, Workflow, etc.
    entityId           UNIQUEIDENTIFIER,
    oldValue           NVARCHAR(MAX), -- JSON before state
    newValue           NVARCHAR(MAX), -- JSON after state
    ipAddress          NVARCHAR(50),
    userAgent          NVARCHAR(500),
    correlationId      UNIQUEIDENTIFIER, -- For tracing related operations
    
    CONSTRAINT FK_audit_userId FOREIGN KEY (userId) 
        REFERENCES users(userId) ON DELETE SET NULL,
    CONSTRAINT FK_audit_facilityId FOREIGN KEY (facilityId) 
        REFERENCES facilities(facilityId) ON DELETE SET NULL,
    INDEX IX_audit_timestamp (timestamp DESC),
    INDEX IX_audit_userId (userId),
    INDEX IX_audit_facilityId (facilityId),
    INDEX IX_audit_actionType (actionType),
    INDEX IX_audit_entityType (entityType),
    INDEX IX_audit_correlationId (correlationId)
);
```

**Fields:**
- `logId`: Primary key (GUID)
- `timestamp`: When the action occurred
- `userId`: Who performed the action
- `facilityId`: Tenant context
- `actionType`: Type of action (CREATE, UPDATE, DELETE, etc.)
- `entityType`: Type of entity affected
- `entityId`: ID of the affected entity
- `oldValue`: State before change (JSON)
- `newValue`: State after change (JSON)
- `ipAddress`: Client IP address
- `userAgent`: Client user agent
- `correlationId`: For tracing related operations

---

### 13. integration_logs

**Purpose**: UIL execution logs.

```sql
CREATE TABLE integration_logs (
    -- Internal database key
    id                 BIGINT PRIMARY KEY IDENTITY(1,1),
    
    -- External identifier (exposed in APIs)
    logId              UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    profileId          UNIQUEIDENTIFIER,
    correlationId      UNIQUEIDENTIFIER NOT NULL,
    actionType         NVARCHAR(100) NOT NULL,
    request            NVARCHAR(MAX), -- JSON request payload
    response           NVARCHAR(MAX), -- JSON response payload
    statusCode         INT,
    duration           INT, -- Milliseconds
    success            BIT NOT NULL,
    errorMessage       NVARCHAR(MAX),
    timestamp          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    userId             UNIQUEIDENTIFIER,
    facilityId         UNIQUEIDENTIFIER,
    
    CONSTRAINT FK_int_logs_profileId FOREIGN KEY (profileId) 
        REFERENCES integration_profiles(profileId) ON DELETE SET NULL,
    INDEX IX_int_logs_correlationId (correlationId),
    INDEX IX_int_logs_timestamp (timestamp DESC),
    INDEX IX_int_logs_actionType (actionType),
    INDEX IX_int_logs_facilityId (facilityId)
);
```

---

## Supporting Tables

### 14. ai_providers

**Purpose**: LLM provider configurations.

```sql
CREATE TABLE ai_providers (
    -- Internal database key
    id                 INT PRIMARY KEY IDENTITY(1,1),
    
    -- External identifier (exposed in APIs)
    providerId         UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    facilityId         UNIQUEIDENTIFIER, -- NULL = global
    name               NVARCHAR(100) NOT NULL, -- OpenAI, Google, Azure, etc.
    apiKeyEncrypted    NVARCHAR(500) NOT NULL,
    endpoint           NVARCHAR(500),
    model              NVARCHAR(100),
    temperature        DECIMAL(3,2) DEFAULT 0.7,
    maxTokens          INT DEFAULT 1000,
    isActive           BIT NOT NULL DEFAULT 1,
    createdAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    updatedAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    
    CONSTRAINT FK_ai_providers_facilityId FOREIGN KEY (facilityId) 
        REFERENCES facilities(facilityId) ON DELETE SET NULL,
    INDEX IX_ai_providers_facilityId (facilityId)
);
```

### 15. ai_quotas

**Purpose**: Usage quotas for LLM consumption.

```sql
CREATE TABLE ai_quotas (
    -- Internal database key
    id                 INT PRIMARY KEY IDENTITY(1,1),
    
    -- External identifier (exposed in APIs)
    quotaId            UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    facilityId         UNIQUEIDENTIFIER,
    userId             UNIQUEIDENTIFIER,
    quotaType          NVARCHAR(50) NOT NULL, -- Daily, Monthly, Total
    maxTokens          BIGINT NOT NULL,
    usedTokens         BIGINT NOT NULL DEFAULT 0,
    resetAt            DATETIME2,
    createdAt          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    
    CONSTRAINT FK_ai_quotas_facilityId FOREIGN KEY (facilityId) 
        REFERENCES facilities(facilityId) ON DELETE CASCADE,
    CONSTRAINT FK_ai_quotas_userId FOREIGN KEY (userId) 
        REFERENCES users(userId) ON DELETE CASCADE,
    INDEX IX_ai_quotas_facilityId (facilityId),
    INDEX IX_ai_quotas_userId (userId)
);
```

### 16. token_usage_logs

**Purpose**: Track LLM token consumption.

```sql
CREATE TABLE token_usage_logs (
    -- Internal database key
    id                 BIGINT PRIMARY KEY IDENTITY(1,1),
    
    -- External identifier (exposed in APIs)
    logId              UNIQUEIDENTIFIER UNIQUE NOT NULL DEFAULT NEWID(),
    userId             UNIQUEIDENTIFIER NOT NULL,
    facilityId         UNIQUEIDENTIFIER NOT NULL,
    providerId         UNIQUEIDENTIFIER NOT NULL,
    model              NVARCHAR(100) NOT NULL,
    promptTokens       INT NOT NULL,
    completionTokens   INT NOT NULL,
    totalTokens        INT NOT NULL,
    cost               DECIMAL(10,4), -- Estimated cost
    timestamp          DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    correlationId      UNIQUEIDENTIFIER,
    
    CONSTRAINT FK_token_logs_userId FOREIGN KEY (userId) 
        REFERENCES users(userId) ON DELETE CASCADE,
    CONSTRAINT FK_token_logs_facilityId FOREIGN KEY (facilityId) 
        REFERENCES facilities(facilityId) ON DELETE CASCADE,
    CONSTRAINT FK_token_logs_providerId FOREIGN KEY (providerId) 
        REFERENCES ai_providers(providerId) ON DELETE CASCADE,
    INDEX IX_token_logs_timestamp (timestamp DESC),
    INDEX IX_token_logs_userId (userId),
    INDEX IX_token_logs_facilityId (facilityId)
);
```

---

## Database Vendor Compatibility

### SQL Server
- Use `UNIQUEIDENTIFIER` for GUIDs
- Use `NVARCHAR(MAX)` for JSON
- Use `DATETIME2` for timestamps
- Use `NEWID()` for default GUIDs
- Use `GETUTCDATE()` for timestamps

### MySQL
- Use `CHAR(36)` for GUIDs
- Use `JSON` type for JSON columns
- Use `DATETIME` for timestamps
- Use `UUID()` for default GUIDs
- Use `UTC_TIMESTAMP()` for timestamps

### PostgreSQL
- Use `UUID` for GUIDs
- Use `JSONB` for JSON columns
- Use `TIMESTAMP WITH TIME ZONE` for timestamps
- Use `gen_random_uuid()` for default GUIDs
- Use `NOW()` for timestamps

---

## Indexing Strategy

### Primary Indexes
- All primary keys (clustered indexes)
- All foreign keys (non-clustered indexes)

### Search Indexes
- `users.email`, `users.username` (unique)
- `facilities.name` (unique)
- `roles.name` (unique)
- `api_definitions.name`, `api_definitions.method`
- `prompts.category`, `prompts.language`
- `workflows.category`

### Query Optimization Indexes
- `audit_logs.timestamp DESC` (for recent logs)
- `integration_logs.timestamp DESC` (for recent integrations)
- `audit_logs.correlationId` (for tracing)
- Composite indexes for common filter combinations

---

## Multi-Tenancy Implementation

### Tenant Isolation Query Pattern

```csharp
// Automatic tenant filtering in repository
public async Task<List<User>> GetUsersAsync(Guid facilityId)
{
    return await _context.Users
        .Where(u => u.FacilityId == facilityId)
        .ToListAsync();
}
```

### Global Query Filter (EF Core)

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // Apply global filter for tenant isolation
    modelBuilder.Entity<User>()
        .HasQueryFilter(u => u.FacilityId == _currentFacilityId);
}
```

---

## Data Seeding

### Initial Data Requirements

1. **System Roles**
   - GlobalAdmin
   - FacilityAdmin
   - Doctor
   - Nurse
   - Viewer

2. **Sample Facility**
   - Test Hospital (for development)

3. **Admin User**
   - Username: admin
   - Email: admin@aicare.local
   - Password: (hashed)
   - Role: GlobalAdmin

4. **Sample Integration Profiles**
   - Global defaults for common actions

---

*This database schema serves as the foundation for all data persistence in AI-Care Platform Core v1.0.*
