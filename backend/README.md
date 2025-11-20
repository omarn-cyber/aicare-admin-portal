# AI-Care Platform Core v1.0 - Backend

> **Complete .NET 8 backend implementation with Clean Architecture, UIL (Universal Integration Layer), and comprehensive API endpoints.**

---

## 🎯 Overview

AI-Care Platform Core is an enterprise-grade healthcare AI platform backend that provides:

- **UIL (Universal Integration Layer)** - API Gateway with routing, authentication, rate limiting
- **Admin API** - Complete CRUD operations for 16 entity types
- **Multi-tenant Architecture** - Facility-based data isolation
- **Clean Architecture** - Domain, Application, Infrastructure, API layers
- **Dual-Identifier Pattern** - INT primary keys + GUID external identifiers
- **Multi-Database Support** - SQL Server, MySQL, PostgreSQL

---

## 📁 Project Structure

```
backend/
├── src/
│   ├── AICare.Domain/              # Domain entities, enums, interfaces
│   ├── AICare.Application/         # DTOs, services, validators, mappings
│   ├── AICare.Infrastructure/      # EF Core, repositories, database
│   └── AICare.API/                 # Controllers, middleware, authentication
├── database/
│   ├── migrations/                 # SQL scripts for all DB providers
│   ├── seeds/                      # Seed data scripts
│   └── setup-database.sh           # Automated setup script
├── docs/                           # Comprehensive documentation
├── scripts/                        # Code generation scripts
├── Dockerfile                      # Docker configuration
├── docker-compose.yml              # Multi-container orchestration
└── README.md                       # This file
```

---

## 🚀 Quick Start

### Option 1: Docker (Recommended)

```bash
# 1. Configure environment
cp .env.example .env
# Edit .env with your settings

# 2. Start all services
docker-compose up -d

# 3. Verify deployment
curl http://localhost:5000/api/health
```

### Option 2: Manual Setup

```bash
# 1. Install .NET 8 SDK
# Download from: https://dotnet.microsoft.com/download/dotnet/8.0

# 2. Set up database
cd database
./setup-database.sh postgres

# 3. Configure application
# Edit src/AICare.API/appsettings.json

# 4. Build and run
dotnet restore
dotnet build --configuration Release
cd src/AICare.API
dotnet run --configuration Release
```

---

## 📚 Documentation

| Document | Description |
|----------|-------------|
| [DEPLOYMENT_GUIDE_FINAL.md](./DEPLOYMENT_GUIDE_FINAL.md) | Complete deployment instructions |
| [docs/SYSTEM_ARCHITECTURE.md](./docs/SYSTEM_ARCHITECTURE.md) | High-level architecture overview |
| [docs/DATABASE_SCHEMA.md](./docs/DATABASE_SCHEMA.md) | Complete database schema with ER diagram |
| [docs/API_DOCUMENTATION.md](./docs/API_DOCUMENTATION.md) | API endpoint reference |
| [docs/CODE_GENERATION_GUIDE.md](./docs/CODE_GENERATION_GUIDE.md) | Templates for extending the system |
| [docs/INFRASTRUCTURE_LAYER_SPEC.md](./docs/INFRASTRUCTURE_LAYER_SPEC.md) | Infrastructure implementation details |
| [docs/UIL_IMPLEMENTATION_SPEC.md](./docs/UIL_IMPLEMENTATION_SPEC.md) | UIL architecture and implementation |
| [docs/TESTING_STRATEGY.md](./docs/TESTING_STRATEGY.md) | Testing approach and guidelines |

---

## 🏗️ Architecture

### Clean Architecture Layers

```
┌─────────────────────────────────────┐
│         Presentation Layer          │
│         (AICare.API)                │
│  Controllers, Middleware, Auth      │
└─────────────────────────────────────┘
              ↓
┌─────────────────────────────────────┐
│        Application Layer            │
│      (AICare.Application)           │
│  DTOs, Services, Validators         │
└─────────────────────────────────────┘
              ↓
┌─────────────────────────────────────┐
│       Infrastructure Layer          │
│     (AICare.Infrastructure)         │
│  EF Core, Repositories, Database    │
└─────────────────────────────────────┘
              ↓
┌─────────────────────────────────────┐
│          Domain Layer               │
│        (AICare.Domain)              │
│  Entities, Enums, Interfaces        │
└─────────────────────────────────────┘
```

### Key Features

- **16 Entity Types**: Users, Facilities, Roles, API Definitions, Integration Profiles, Prompts, Tools, Workflows, etc.
- **86+ API Endpoints**: Complete CRUD operations with pagination, filtering, sorting
- **JWT Authentication**: Secure token-based authentication
- **Role-Based Access Control**: Fine-grained permissions
- **Audit Logging**: Complete audit trail for all operations
- **Rate Limiting**: Protection against abuse
- **Swagger/OpenAPI**: Interactive API documentation

---

## 🗄️ Database

### Supported Providers

- **PostgreSQL** 14+ (recommended)
- **MySQL** 8.0+
- **SQL Server** 2019+

### Schema Overview

16 tables with dual-identifier pattern:
- `Facilities` - Multi-tenant organizations
- `Users` - User accounts with authentication
- `Roles` - RBAC role definitions
- `UserRoleAssignments` - User-role mappings
- `ApiDefinitions` - UIL API catalog
- `IntegrationProfiles` - UIL configurations
- `FieldMappings` - Data transformations
- `Prompts` - AI prompt templates
- `Tools` - AI tool/function definitions
- `Workflows` - Workflow definitions
- `WorkflowAssignments` - Workflow assignments
- `AuditLogs` - Audit trail
- `IntegrationLogs` - UIL execution logs
- `AIProviders` - LLM provider configurations
- `AIQuotas` - Usage quotas
- `TokenUsageLogs` - Token consumption tracking

---

## 🔐 Security

### Authentication
- JWT-based token authentication
- BCrypt password hashing
- Token expiration and refresh

### Authorization
- Role-based access control (RBAC)
- Multi-tenant data isolation
- Facility-level permissions

### Security Best Practices
- HTTPS enforcement
- CORS configuration
- Rate limiting
- Input validation
- SQL injection prevention (parameterized queries)
- XSS protection

---

## 🧪 Testing

### Test Coverage
- Unit tests for business logic
- Integration tests for API endpoints
- End-to-end tests for workflows
- Security tests for authentication

### Running Tests
```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"
```

---

## 📊 API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/register` - User registration
- `POST /api/auth/refresh` - Refresh token

### Core Entities (16 total)
- `/api/facilities` - Facility management
- `/api/users` - User management
- `/api/roles` - Role management
- `/api/api-definitions` - API catalog (UIL)
- `/api/integration-profiles` - Integration configs (UIL)
- `/api/prompts` - AI prompt templates
- `/api/tools` - AI tool definitions
- `/api/workflows` - Workflow management
- `/api/audit-logs` - Audit trail
- `/api/ai-providers` - LLM provider configs
- And 6 more...

### Common Operations
- `GET /api/{entity}` - List all (with pagination, filtering, sorting)
- `GET /api/{entity}/{id}` - Get by ID
- `POST /api/{entity}` - Create new
- `PUT /api/{entity}/{id}` - Update existing
- `DELETE /api/{entity}/{id}` - Delete

---

## 🛠️ Development

### Prerequisites
- .NET 8 SDK
- Database (PostgreSQL/MySQL/SQL Server)
- Docker (optional)
- Git

### Setup Development Environment
```bash
# Clone repository
git clone <repository-url>
cd aicare-admin-portal/backend

# Restore dependencies
dotnet restore

# Set up database
cd database
./setup-database.sh postgres

# Run in development mode
cd ../src/AICare.API
dotnet run
```

### Code Generation
```bash
# Generate new entity CRUD
cd scripts
python3 generate-application-layer.py
python3 generate-api-controllers.py
```

---

## 🚢 Deployment

### Docker Deployment
```bash
# Build and start
docker-compose up -d

# View logs
docker-compose logs -f api

# Stop services
docker-compose down
```

### Production Deployment
See [DEPLOYMENT_GUIDE_FINAL.md](./DEPLOYMENT_GUIDE_FINAL.md) for detailed instructions.

---

## 📝 Default Credentials

**⚠️ Change immediately after first login!**

- **Username**: `admin`
- **Password**: `Admin@123`
- **Email**: `admin@aicare.global`

---

## 🤝 Contributing

### Code Style
- Follow C# coding conventions
- Use Clean Architecture principles
- Write comprehensive tests
- Document public APIs

### Extending the System
See [docs/CODE_GENERATION_GUIDE.md](./docs/CODE_GENERATION_GUIDE.md) for templates and patterns.

---

## 📄 License

© 2025 AI-Care Global. All rights reserved.

---

## 🆘 Support

- **Documentation**: See `/docs` directory
- **API Reference**: http://localhost:5000/swagger
- **Issues**: Contact development team

---

## 🎯 Next Steps

1. ✅ Deploy backend (you are here)
2. 🔄 Connect frontend to backend APIs
3. 🔐 Configure AI providers (OpenAI, Gemini, Claude)
4. 🏥 Set up facilities and users
5. 🤖 Define workflows and integrations
6. 🧪 Run comprehensive tests
7. 🚀 Deploy to production

---

**AI-Care Platform Core v1.0**  
Built with ❤️ using .NET 8 and Clean Architecture
