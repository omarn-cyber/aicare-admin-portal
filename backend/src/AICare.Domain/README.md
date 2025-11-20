# AICare.Domain - Domain Layer

This project contains the core business entities, value objects, and domain interfaces for the AI-Care Platform Core.

## Project Structure

```
AICare.Domain/
├── Common/
│   ├── BaseEntity.cs           # Base class with dual-identifier pattern
│   └── AuditableEntity.cs      # Base class with soft delete support
├── Entities/
│   ├── Facility.cs             # Healthcare facility (tenant)
│   ├── User.cs                 # System user with authentication
│   ├── Role.cs                 # Role definition for RBAC
│   ├── UserRoleAssignment.cs   # User-role mapping
│   ├── ApiDefinition.cs        # UIL API catalog entry
│   ├── IntegrationProfile.cs   # UIL integration configuration
│   ├── FieldMapping.cs         # Data transformation rules
│   ├── Prompt.cs               # AI prompt template
│   ├── Tool.cs                 # AI tool/function definition
│   ├── Workflow.cs             # Workflow definition
│   ├── WorkflowAssignment.cs   # Workflow assignment
│   ├── AuditLog.cs             # Audit trail entry
│   ├── IntegrationLog.cs       # UIL execution log
│   ├── AIProvider.cs           # LLM provider configuration
│   ├── AIQuota.cs              # Usage quota
│   └── TokenUsageLog.cs        # LLM token consumption log
├── Enums/
│   ├── HttpMethod.cs           # HTTP methods
│   ├── AuthType.cs             # Authentication types
│   ├── ActionType.cs           # UIL action types
│   └── AuditActionType.cs      # Audit action types
└── Interfaces/
    ├── IRepository.cs          # Generic repository interface
    └── IUnitOfWork.cs          # Unit of work pattern interface
```

## Dual-Identifier Pattern

All entities follow the dual-identifier pattern:

- **`Id` (int)**: Internal database primary key (auto-increment, clustered index)
- **`EntityId` (Guid)**: External identifier exposed in APIs

**Example:**
```csharp
public class User : AuditableEntity
{
    public int Id { get; set; }              // Internal PK
    public Guid UserId { get; set; }         // External identifier
    public Guid FacilityId { get; set; }     // FK (references GUID)
    // ... other properties
}
```

## Base Classes

### BaseEntity
Provides common properties for all entities:
- `Id` (int) - Internal primary key
- `ExternalId` (Guid) - External identifier
- `CreatedAt` (DateTime) - Creation timestamp
- `UpdatedAt` (DateTime) - Last update timestamp
- `CreatedBy` (Guid?) - Creator user ID
- `UpdatedBy` (Guid?) - Last updater user ID

### AuditableEntity
Extends `BaseEntity` with:
- `IsActive` (bool) - Soft delete flag

## Entity Relationships

### Multi-Tenancy
- All tenant-scoped entities have `FacilityId` foreign key
- Facility is the root tenant entity
- Global entities (e.g., system roles) have `FacilityId = null`

### Key Relationships
- **Facility** → Users, Workflows, ApiDefinitions, IntegrationProfiles, Prompts, Tools
- **User** → Facility, RoleAssignments, WorkflowAssignments
- **Role** → UserAssignments
- **Workflow** → Facility, Assignments
- **IntegrationProfile** → Facility, FieldMappings

## Dependencies

This project has **zero external dependencies** (pure domain logic).

## Usage

Entities are used by:
- **Application Layer**: Business logic and use cases
- **Infrastructure Layer**: EF Core mapping and database persistence
- **API Layer**: Mapped to DTOs for external communication

---

*Part of AI-Care Platform Core v1.0 - Clean Architecture Implementation*
