# AI-Care Platform Core - Architecture Foundation

**Version:** 1.0  
**Date:** November 20, 2025  
**Status:** Foundation Document

---

## Executive Summary

The **AI-Care Platform Core** is an enterprise-grade, multi-tenant SaaS platform that provides:

1. **Universal Integration Layer (UIL)** - API catalog and integration management
2. **ACE Registry** - AI/LLM provider configuration and governance
3. **Workflow Catalog** - Reusable AI workflow templates
4. **Global Admin Portal** - Centralized tenant, user, and platform management
5. **Audit & Logging Spine** - Comprehensive compliance and observability

---

## Core Architectural Principles

### 1. Multi-Tenancy Strategy
- **Pattern:** Shared database with row-level security (tenant isolation via `FacilityId`)
- **Rationale:** Cost-effective, easier maintenance, simpler scaling for SaaS
- **Isolation:** Logical separation enforced at application and database levels
- **Data Residency:** Support for future geographic partitioning

### 2. Clean Architecture Layers
```
┌─────────────────────────────────────┐
│   Presentation (API Controllers)     │
├─────────────────────────────────────┤
│   Application (Use Cases/Services)   │
├─────────────────────────────────────┤
│   Domain (Entities, Business Logic)  │
├─────────────────────────────────────┤
│   Infrastructure (Data, External)    │
└─────────────────────────────────────┘
```

### 3. Security & Compliance
- **Authentication:** JWT-based with OAuth2 support
- **Authorization:** Role-Based Access Control (RBAC) with facility-level scoping
- **Compliance:** HIPAA, GDPR, Saudi PDPL technical controls
- **Encryption:** At-rest (database TDE) and in-transit (TLS 1.3)
- **Audit:** Immutable audit logs for all sensitive operations

### 4. Technology Stack

**Backend:**
- .NET 8 (LTS) with ASP.NET Core Web API
- Entity Framework Core 8 (Code-First)
- PostgreSQL 15+ (primary), MySQL 8+, SQL Server 2022 (alternatives)
- AutoMapper for DTO mapping
- FluentValidation for input validation
- Serilog for structured logging

**Frontend:**
- React 19 with TypeScript
- Tailwind CSS 4 + shadcn/ui
- TanStack Query (React Query) for data fetching
- Wouter for routing
- Zustand for state management

**DevOps:**
- Docker & Docker Compose
- GitHub Actions for CI/CD
- Kubernetes-ready architecture

---

## Domain Model Overview

### Core Entities

#### 1. Tenant Management
- **Facility** - Represents a tenant (hospital, clinic, organization)
- **User** - Platform users with multi-facility access
- **Role** - Defines permissions and access levels
- **UserRoleAssignment** - Maps users to roles within facilities

#### 2. Universal Integration Layer (UIL)
- **ApiDefinition** - External API specifications
- **IntegrationProfile** - Tenant-specific API configurations
- **FieldMapping** - Data transformation rules
- **IntegrationLog** - Integration execution history

#### 3. ACE Registry (AI/LLM Configuration)
- **AIProvider** - LLM provider configurations (OpenAI, Azure, AWS, etc.)
- **AIQuota** - Usage limits and billing controls
- **TokenUsageLog** - LLM API consumption tracking

#### 4. Workflow Catalog
- **Workflow** - Reusable AI workflow templates
- **WorkflowAssignment** - Workflow-to-facility mappings
- **Tool** - Function/tool definitions for AI agents
- **Prompt** - Versioned prompt templates

#### 5. Audit & Compliance
- **AuditLog** - Immutable audit trail (long IDs for high volume)
- **SystemConfiguration** - Platform-wide settings

---

## Key Design Patterns

### 1. Repository Pattern
- Abstract data access behind interfaces
- Support multiple database providers
- Enable unit testing with mocks

### 2. Unit of Work Pattern
- Coordinate multiple repository operations
- Ensure transactional consistency
- Manage database context lifecycle

### 3. CQRS (Light)
- Separate read and write models where beneficial
- Optimize queries independently
- Future: Event sourcing for audit trail

### 4. Specification Pattern
- Encapsulate complex query logic
- Reusable business rules
- Type-safe query composition

---

## Multi-Tenant Data Isolation

### Implementation Strategy

```csharp
// Every tenant-scoped entity inherits from:
public abstract class TenantEntity : AuditableEntity
{
    public Guid FacilityId { get; set; }
    public virtual Facility Facility { get; set; }
}

// Global query filter applied automatically:
modelBuilder.Entity<TenantEntity>()
    .HasQueryFilter(e => e.FacilityId == _currentTenantId);
```

### Tenant Resolution
1. Extract `FacilityId` from JWT claims
2. Set in `HttpContext` via middleware
3. Inject into repositories via scoped service
4. Apply automatically in EF Core query filters

---

## API Design Standards

### RESTful Conventions
- `GET /api/facilities` - List all facilities (admin only)
- `GET /api/facilities/{id}` - Get single facility
- `POST /api/facilities` - Create new facility
- `PUT /api/facilities/{id}` - Update facility
- `DELETE /api/facilities/{id}` - Soft delete facility

### Response Format
```json
{
  "data": { ... },
  "success": true,
  "message": "Operation completed successfully",
  "errors": []
}
```

### Pagination
```json
{
  "data": [...],
  "totalCount": 150,
  "page": 1,
  "pageSize": 20,
  "totalPages": 8
}
```

---

## Security Architecture

### Authentication Flow
1. User logs in → JWT issued with claims (UserId, FacilityId, Roles)
2. JWT included in `Authorization: Bearer {token}` header
3. Middleware validates JWT and extracts claims
4. Claims used for authorization and tenant isolation

### Authorization Levels
- **SuperAdmin:** Platform-wide access
- **FacilityAdmin:** Full access within facility
- **ClinicalUser:** Read/write clinical data
- **ReadOnly:** View-only access

### Sensitive Data Protection
- **PII/PHI:** Encrypted at column level
- **API Keys:** Stored encrypted, never logged
- **Passwords:** BCrypt hashed (cost factor 12)

---

## Logging & Observability

### Structured Logging (Serilog)
```csharp
Log.Information("User {UserId} accessed {Resource} in facility {FacilityId}", 
    userId, resource, facilityId);
```

### Log Levels
- **Trace:** Detailed diagnostic (dev only)
- **Debug:** Internal state (dev/staging)
- **Information:** General flow
- **Warning:** Unexpected but handled
- **Error:** Operation failed
- **Critical:** System failure

### Metrics & Monitoring
- API response times
- Database query performance
- LLM token consumption
- Integration success/failure rates

---

## Database Schema Principles

### Naming Conventions
- **Tables:** PascalCase singular (e.g., `Facility`, `User`)
- **Columns:** PascalCase (e.g., `FacilityId`, `CreatedAt`)
- **Indexes:** `IX_{Table}_{Column(s)}`
- **Foreign Keys:** `FK_{Table}_{ReferencedTable}`

### Standard Fields (All Entities)
```csharp
public int Id { get; set; }              // Internal PK
public Guid ExternalId { get; set; }     // Public-facing GUID
public DateTime CreatedAt { get; set; }
public DateTime? UpdatedAt { get; set; }
public string? CreatedBy { get; set; }
public string? UpdatedBy { get; set; }
public bool IsDeleted { get; set; }      // Soft delete
```

### High-Volume Entities (Logs)
- Use `long Id` instead of `int` for primary key
- Partition by date for performance
- Implement archival strategy (90-day retention)

---

## Error Handling Strategy

### Exception Hierarchy
```
ApplicationException (base)
├── ValidationException
├── NotFoundException
├── UnauthorizedException
├── ForbiddenException
└── BusinessRuleException
```

### Global Exception Middleware
- Catch all unhandled exceptions
- Log with context
- Return appropriate HTTP status
- Never expose stack traces in production

---

## Testing Strategy

### Unit Tests
- Domain logic (business rules)
- Service layer (use cases)
- Validators
- **Target:** 80%+ coverage

### Integration Tests
- API endpoints (end-to-end)
- Database operations
- External API integrations
- **Target:** All critical paths covered

### Performance Tests
- Load testing (1000+ concurrent users)
- Database query optimization
- API response time (<200ms p95)

---

## Deployment Architecture

### Containerization
```dockerfile
# Multi-stage build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
```

### Environment Configuration
- **Development:** Local PostgreSQL, verbose logging
- **Staging:** Managed DB, structured logging
- **Production:** HA database, minimal logging, monitoring

### Scaling Strategy
- **Horizontal:** Multiple API instances behind load balancer
- **Vertical:** Database read replicas
- **Caching:** Redis for session/lookup data

---

## Migration Path from Current State

### What We Have
✅ PostgreSQL database with 16 tables  
✅ Seed data (admin user, default facility)  
✅ Partial .NET 8 backend (47 compilation errors)  
✅ React 19 frontend scaffold  

### What We Need
🔧 Clean Architecture refactor  
🔧 Proper multi-tenant middleware  
🔧 Complete service layer with business logic  
🔧 API controllers with proper validation  
🔧 Frontend integration with real backend  
🔧 Authentication/authorization implementation  
🔧 Comprehensive testing  

---

## Next Steps

### Phase 1: Foundation (Current)
- [x] Create architecture document
- [ ] Design proper domain model
- [ ] Set up Clean Architecture project structure

### Phase 2: Backend Core
- [ ] Implement domain entities with proper inheritance
- [ ] Create repositories with multi-tenant filtering
- [ ] Build service layer with business logic
- [ ] Add API controllers with validation

### Phase 3: Frontend Integration
- [ ] Build Global Admin Portal UI
- [ ] Implement tenant management
- [ ] Add user/role management
- [ ] Create API catalog UI

### Phase 4: Testing & Deployment
- [ ] Write unit and integration tests
- [ ] Performance testing and optimization
- [ ] Create deployment scripts
- [ ] Documentation and handoff

---

## Appendix: Key Decisions

### Decision Log

| ID | Decision | Rationale | Date |
|----|----------|-----------|------|
| AD-001 | Shared DB multi-tenancy | Cost-effective for SaaS, simpler ops | 2025-11-20 |
| AD-002 | PostgreSQL as primary DB | Open-source, JSON support, performance | 2025-11-20 |
| AD-003 | JWT authentication | Stateless, scalable, standard | 2025-11-20 |
| AD-004 | Clean Architecture | Maintainability, testability, separation of concerns | 2025-11-20 |
| AD-005 | React 19 + TypeScript | Modern, type-safe, ecosystem | 2025-11-20 |

---

**Document Owner:** AI Co-Architect  
**Review Cycle:** Quarterly or on major changes  
**Status:** Living Document - Update as architecture evolves
