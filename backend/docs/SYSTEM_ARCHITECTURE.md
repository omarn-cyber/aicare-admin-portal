# AI-Care Platform Core v1.0 - System Architecture

## 1. High-Level Architecture Overview

The AI-Care Platform Core follows a **layered, service-oriented architecture** with clear separation of concerns and multi-tenancy support.

### Architecture Layers

```
┌─────────────────────────────────────────────────────────────────┐
│                     CLIENT APPLICATIONS                          │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐         │
│  │ Global Admin │  │  AI-Care Pro │  │ ACE Designer │  ...    │
│  │    Portal    │  │              │  │              │         │
│  └──────────────┘  └──────────────┘  └──────────────┘         │
└─────────────────────────────────────────────────────────────────┘
                              │
                              │ HTTPS / JWT
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                   API GATEWAY (UIL Layer)                        │
│  ┌────────────────────────────────────────────────────────────┐ │
│  │ • Authentication & Authorization (JWT Validation)          │ │
│  │ • Rate Limiting & Throttling                               │ │
│  │ • Request Routing & Load Balancing                         │ │
│  │ • Logging & Monitoring (Correlation IDs)                   │ │
│  │ • Circuit Breaker & Retry Logic                            │ │
│  └────────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│              UNIVERSAL INTEGRATION LAYER (UIL)                   │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐         │
│  │ Config Engine│  │Mapping Engine│  │Routing Engine│         │
│  │              │  │              │  │              │         │
│  │ • Global     │  │ • Field Maps │  │ • Action     │         │
│  │ • Facility   │  │ • Transform  │  │   Resolution │         │
│  │ • User       │  │ • Validation │  │ • Endpoint   │         │
│  │   Overrides  │  │              │  │   Selection  │         │
│  └──────────────┘  └──────────────┘  └──────────────┘         │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                   APPLICATION SERVICES LAYER                     │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐         │
│  │   Admin API  │  │  Auth Service│  │ AI Functions │         │
│  │   Service    │  │              │  │   Service    │         │
│  └──────────────┘  └──────────────┘  └──────────────┘         │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐         │
│  │  Workflow    │  │    Audit     │  │ Notification │         │
│  │   Service    │  │   Service    │  │   Service    │         │
│  └──────────────┘  └──────────────┘  └──────────────┘         │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                      DATA ACCESS LAYER                           │
│  ┌────────────────────────────────────────────────────────────┐ │
│  │           Entity Framework Core 8 (ORM)                    │ │
│  │  • Repository Pattern                                      │ │
│  │  • Unit of Work                                            │ │
│  │  • Change Tracking                                         │ │
│  │  • Query Optimization                                      │ │
│  └────────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                     DATABASE LAYER                               │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐         │
│  │  SQL Server  │  │    MySQL     │  │  PostgreSQL  │         │
│  │  (Primary)   │  │(Cost-Opt.)   │  │ (Strategic)  │         │
│  └──────────────┘  └──────────────┘  └──────────────┘         │
│                                                                  │
│  Multi-Tenant Schema with FacilityId partitioning               │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                   EXTERNAL INTEGRATIONS                          │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐         │
│  │   HIS/EMR    │  │  LLM APIs    │  │  SMS/Email   │         │
│  │  (MedicaCloud│  │  (OpenAI,    │  │  Providers   │         │
│  │   Epic, etc.)│  │   Google,    │  │              │         │
│  │              │  │   Azure)     │  │              │         │
│  └──────────────┘  └──────────────┘  └──────────────┘         │
└─────────────────────────────────────────────────────────────────┘
```

---

## 2. Clean Architecture Implementation

The solution follows **Clean Architecture** principles with clear dependency rules:

### Dependency Flow
```
Domain ← Application ← Infrastructure ← API/Presentation
  ↑                                        ↑
  └────────────── UIL ←───────────────────┘
```

### Layer Responsibilities

#### **Domain Layer** (Core Business Logic)
- **Entities**: Core business objects (User, Facility, Workflow, etc.)
- **Value Objects**: Immutable domain concepts
- **Domain Events**: Business event definitions
- **Interfaces**: Repository contracts
- **Business Rules**: Domain validation and invariants
- **No Dependencies**: Pure business logic, framework-agnostic

#### **Application Layer** (Use Cases)
- **Services**: Business use case implementations
- **DTOs**: Data transfer objects for API contracts
- **Interfaces**: Service contracts
- **Mappings**: Entity ↔ DTO transformations
- **Validators**: Input validation logic
- **Dependencies**: Domain layer only

#### **Infrastructure Layer** (External Concerns)
- **Data Access**: EF Core contexts, repositories
- **External Services**: LLM clients, email providers
- **Authentication**: JWT generation/validation
- **Logging**: Structured logging implementation
- **Caching**: Redis/memory cache
- **File Storage**: Document/image storage
- **Dependencies**: Domain, Application layers

#### **UIL Layer** (Integration Orchestration)
- **API Gateway**: Request routing and middleware
- **Config Engine**: Multi-tenant configuration resolution
- **Mapping Engine**: Data transformation between systems
- **Routing Engine**: Action → endpoint resolution
- **Integration Logs**: Request/response tracking
- **Dependencies**: Application, Infrastructure layers

#### **API/Presentation Layer** (HTTP Interface)
- **Controllers**: HTTP endpoints
- **Middleware**: Request/response pipeline
- **Filters**: Cross-cutting concerns (auth, logging)
- **DTOs**: API request/response models
- **Swagger**: API documentation
- **Dependencies**: All other layers

---

## 3. Multi-Tenancy Architecture

### Tenant Isolation Strategy

**Pattern**: Shared Database, Shared Schema with Row-Level Security

```
┌─────────────────────────────────────────┐
│         Shared Database                  │
│  ┌────────────────────────────────────┐ │
│  │  users                             │ │
│  │  ├─ userId (PK)                    │ │
│  │  ├─ facilityId (FK) ← TENANT KEY  │ │
│  │  ├─ username                       │ │
│  │  └─ ...                            │ │
│  └────────────────────────────────────┘ │
│  ┌────────────────────────────────────┐ │
│  │  workflows                         │ │
│  │  ├─ workflowId (PK)                │ │
│  │  ├─ facilityId (FK) ← TENANT KEY  │ │
│  │  ├─ name                           │ │
│  │  └─ ...                            │ │
│  └────────────────────────────────────┘ │
│  ┌────────────────────────────────────┐ │
│  │  facilities (Tenant Registry)      │ │
│  │  ├─ facilityId (PK)                │ │
│  │  ├─ name                           │ │
│  │  ├─ isActive                       │ │
│  │  └─ ...                            │ │
│  └────────────────────────────────────┘ │
└─────────────────────────────────────────┘
```

### Tenant Context Flow

1. **Authentication**: User logs in → JWT contains `facilityId`
2. **Request**: API call includes JWT in Authorization header
3. **Middleware**: Extract `facilityId` from JWT → set in HttpContext
4. **Repository**: Auto-filter all queries by `facilityId`
5. **Response**: Only tenant-scoped data returned

### Configuration Hierarchy

```
Global Config (Platform-wide defaults)
    ↓
Facility Config (Tenant overrides)
    ↓
User Config (Optional user-level customization)
```

**Example**: LLM Provider Selection
- Global: Use OpenAI GPT-4
- Facility A: Override to use Azure OpenAI
- Facility B: Use global default (OpenAI)
- User X in Facility A: Override to use Google Gemini (if allowed)

---

## 4. Security Architecture

### Authentication & Authorization

#### JWT Token Structure
```json
{
  "sub": "user-guid",
  "facilityId": "facility-guid",
  "roles": ["GlobalAdmin", "Doctor"],
  "email": "user@example.com",
  "exp": 1234567890,
  "iat": 1234567800
}
```

#### Authorization Layers
1. **Authentication**: Verify JWT signature and expiration
2. **Tenant Isolation**: Validate `facilityId` in token matches requested resource
3. **RBAC**: Check user roles against required permissions
4. **Resource-Level**: Verify user owns or has access to specific resource

### Security Controls

#### Data Protection
- **Encryption at Rest**: Database encryption (TDE)
- **Encryption in Transit**: TLS 1.3 for all connections
- **Secret Management**: Azure Key Vault / AWS Secrets Manager
- **Password Hashing**: BCrypt with salt (cost factor 12)
- **PII/PHI Handling**: Minimal logging, encrypted storage

#### API Security
- **Rate Limiting**: Per-tenant, per-user, per-endpoint
- **Input Validation**: Schema validation on all inputs
- **SQL Injection Prevention**: Parameterized queries (EF Core)
- **XSS Prevention**: Output encoding, CSP headers
- **CSRF Protection**: Anti-forgery tokens for state-changing operations

#### Audit & Compliance
- **Audit Logging**: All CRUD operations logged
- **Access Logs**: Who accessed what, when
- **Change Tracking**: Before/after values for updates
- **Retention Policies**: Configurable log retention
- **HIPAA/GDPR Alignment**: PHI handling, right to erasure support

---

## 5. UIL (Universal Integration Layer) Architecture

### Core Components

#### 1. API Gateway
**Responsibilities:**
- Request routing based on actionType
- JWT validation and tenant extraction
- Rate limiting and throttling
- Request/response logging with correlation IDs
- Circuit breaker for failing endpoints

**Implementation:**
```csharp
public class UILGateway
{
    public async Task<UILResponse> ExecuteAsync(UILRequest request)
    {
        // 1. Validate JWT and extract tenant context
        var context = await _authService.ValidateAndExtractContext(request.Token);
        
        // 2. Resolve integration profile (global → facility → user)
        var profile = await _configEngine.ResolveProfile(
            request.ActionType, 
            context.FacilityId, 
            context.UserId
        );
        
        // 3. Apply field mappings
        var mappedPayload = await _mappingEngine.Transform(
            request.Payload, 
            profile.FieldMappings
        );
        
        // 4. Route to target endpoint
        var response = await _routingEngine.ExecuteAsync(
            profile.Endpoint, 
            mappedPayload, 
            profile.AuthConfig
        );
        
        // 5. Log execution
        await _integrationLogService.LogAsync(request, response, context);
        
        return response;
    }
}
```

#### 2. Configuration Engine
**Responsibilities:**
- Load integration profiles from database
- Resolve configuration hierarchy (global → facility → user)
- Cache configurations for performance
- Hot-reload on configuration changes

**Data Model:**
```csharp
public class IntegrationProfile
{
    public Guid ProfileId { get; set; }
    public Guid? FacilityId { get; set; } // null = global
    public string ActionType { get; set; } // e.g., "clinical_note_save"
    public string DataType { get; set; } // e.g., "ClinicalNote"
    public string Endpoint { get; set; } // Target URL
    public string Method { get; set; } // GET, POST, PUT, DELETE
    public string AuthType { get; set; } // Bearer, ApiKey, Basic
    public Dictionary<string, string> Headers { get; set; }
    public int TimeoutMs { get; set; }
    public RetryPolicy RetryPolicy { get; set; }
    public List<FieldMapping> FieldMappings { get; set; }
}
```

#### 3. Mapping Engine
**Responsibilities:**
- Transform data between internal and external schemas
- Apply field-level transformations (date formats, enums, etc.)
- Validate mapped data against target schema
- Handle missing/optional fields

**Mapping Example:**
```json
{
  "sourceField": "patientDOB",
  "targetField": "patient.dateOfBirth",
  "transformation": "formatDate(yyyy-MM-dd)",
  "required": true
}
```

#### 4. Routing Engine
**Responsibilities:**
- Execute HTTP requests to external systems
- Handle authentication (inject tokens, API keys)
- Implement retry logic with exponential backoff
- Circuit breaker for failing services
- Timeout enforcement

---

## 6. Data Flow Diagrams

### User Login Flow
```
User (Browser)
    │
    │ POST /api/auth/login { username, password }
    ▼
API Gateway (Auth Controller)
    │
    │ Validate credentials
    ▼
Auth Service
    │
    │ Query database
    ▼
Database (users table)
    │
    │ User found + password matches
    ▼
JWT Service
    │
    │ Generate access token + refresh token
    ▼
Response { accessToken, refreshToken, user }
    │
    ▼
User (Store tokens in localStorage/cookie)
```

### CRUD Operation Flow (e.g., Create User)
```
Admin Portal (React)
    │
    │ POST /api/users { userData }
    │ Authorization: Bearer <JWT>
    ▼
API Gateway Middleware
    │
    │ Validate JWT
    │ Extract facilityId, userId, roles
    ▼
Users Controller
    │
    │ Check authorization (role = GlobalAdmin?)
    ▼
User Service (Application Layer)
    │
    │ Validate input DTO
    │ Map DTO → Entity
    ▼
User Repository (Infrastructure Layer)
    │
    │ EF Core: context.Users.Add(user)
    ▼
Database
    │
    │ INSERT INTO users ...
    │ Return userId
    ▼
Audit Service
    │
    │ Log: CREATE User { userId, by: adminId, timestamp }
    ▼
Response { userId, success: true }
    │
    ▼
Admin Portal (Show success toast, refresh table)
```

### UIL Integration Flow
```
AI-Care Pro (Frontend)
    │
    │ POST /api/uil/execute
    │ { actionType: "clinical_note_save", payload: {...} }
    ▼
UIL Gateway
    │
    │ 1. Validate JWT → extract facilityId
    ▼
Config Engine
    │
    │ 2. Resolve IntegrationProfile for facilityId + actionType
    │    (Check: user override → facility override → global default)
    ▼
Mapping Engine
    │
    │ 3. Transform payload using FieldMappings
    │    (Internal schema → External HIS schema)
    ▼
Routing Engine
    │
    │ 4. HTTP POST to external HIS endpoint
    │    (Inject auth headers, apply timeout, retry logic)
    ▼
External HIS (e.g., MedicaCloudCare)
    │
    │ Process request, save clinical note
    │ Return { noteId, success: true }
    ▼
UIL Gateway
    │
    │ 5. Log integration execution
    ▼
Integration Log Service
    │
    │ Save: { correlationId, request, response, duration, status }
    ▼
Response to AI-Care Pro
    │
    │ { success: true, data: { noteId }, executionTime: 245ms }
    ▼
AI-Care Pro (Show success message)
```

---

## 7. Performance & Scalability

### Caching Strategy
- **Configuration Cache**: Integration profiles (1 hour TTL)
- **User Session Cache**: JWT validation results (5 min TTL)
- **Reference Data Cache**: Roles, facilities (1 day TTL)
- **Cache Invalidation**: On configuration updates

### Database Optimization
- **Indexes**: All foreign keys, search fields, composite indexes for common queries
- **Query Optimization**: EF Core query analysis, avoid N+1 problems
- **Connection Pooling**: Min 10, Max 100 connections per instance
- **Read Replicas**: For reporting and audit log queries (future)

### Horizontal Scaling
- **Stateless API**: No server-side session state
- **Load Balancer**: Distribute requests across multiple instances
- **Database**: Connection pooling, read replicas
- **Caching**: Distributed cache (Redis) for multi-instance deployments

---

## 8. Observability & Monitoring

### Logging
- **Structured Logging**: Serilog with JSON output
- **Log Levels**: Debug, Info, Warning, Error, Critical
- **Correlation IDs**: Track requests across services
- **Log Sinks**: Console, File, Application Insights, ELK Stack

### Metrics
- **Request Metrics**: Count, duration, status codes
- **Database Metrics**: Query duration, connection pool usage
- **UIL Metrics**: Integration success/failure rates, latency
- **Business Metrics**: User activity, workflow executions, LLM usage

### Tracing
- **Distributed Tracing**: OpenTelemetry for request tracing
- **Trace Context**: Propagate correlation IDs across services
- **Trace Visualization**: Jaeger or Application Insights

### Health Checks
- **Liveness**: Is the service running?
- **Readiness**: Can the service accept requests?
- **Database**: Can connect to database?
- **External Services**: Can reach external APIs?

---

## 9. Deployment Architecture

### Development Environment
```
Developer Machine
├── .NET 8 SDK
├── SQL Server LocalDB / Docker
├── Visual Studio / VS Code
└── Postman / Swagger UI
```

### Staging/Production Environment
```
Cloud Platform (Azure / AWS)
├── App Service / ECS (API Instances)
├── Azure SQL / RDS (Database)
├── Redis Cache (Distributed Cache)
├── Application Insights / CloudWatch (Monitoring)
├── Key Vault / Secrets Manager (Secrets)
└── Load Balancer (Traffic Distribution)
```

---

## 10. Technology Stack Summary

| Layer | Technology | Version |
|-------|-----------|---------|
| **Runtime** | .NET | 8.0 (LTS) |
| **API Framework** | ASP.NET Core Web API | 8.0 |
| **ORM** | Entity Framework Core | 8.0 |
| **Database** | SQL Server / MySQL / PostgreSQL | Latest |
| **Authentication** | JWT Bearer | - |
| **API Docs** | Swagger / OpenAPI | 3.0 |
| **Logging** | Serilog | Latest |
| **Testing** | xUnit, Moq, FluentAssertions | Latest |
| **Caching** | IMemoryCache / Redis | - |
| **Frontend** | React + TypeScript | 19 |
| **UI Library** | shadcn/ui + Tailwind CSS | 4 |

---

*This architecture document serves as the technical foundation for AI-Care Platform Core v1.0 implementation.*
