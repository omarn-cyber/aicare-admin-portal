# AI-Care Platform Core v1.0 - Deployment Guide

## Prerequisites

- .NET 8 SDK
- SQL Server 2019+ / MySQL 8.0+ / PostgreSQL 13+
- Visual Studio 2022 or VS Code
- Postman or similar API testing tool

## Project Structure

```
backend/
├── src/
│   ├── AICare.Domain/          # Domain entities and interfaces
│   ├── AICare.Application/     # DTOs, services, validators
│   ├── AICare.Infrastructure/  # EF Core, repositories
│   ├── AICare.UIL/             # API Gateway layer
│   └── AICare.API/             # Web API controllers
├── tests/
│   ├── AICare.Domain.Tests/
│   ├── AICare.Application.Tests/
│   └── AICare.Infrastructure.Tests/
└── docs/
    ├── SYSTEM_ARCHITECTURE.md
    ├── DATABASE_SCHEMA.md
    ├── CODE_GENERATION_GUIDE.md
    ├── INFRASTRUCTURE_LAYER_SPEC.md
    └── UIL_IMPLEMENTATION_SPEC.md
```

## Step 1: Database Setup

### SQL Server

```sql
CREATE DATABASE AICare;
GO

USE AICare;
GO

-- Run migration scripts from backend/src/AICare.Infrastructure/Data/Migrations/SqlServer/
```

### MySQL

```sql
CREATE DATABASE aicare CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

USE aicare;

-- Run migration scripts from backend/src/AICare.Infrastructure/Data/Migrations/MySQL/
```

### PostgreSQL

```sql
CREATE DATABASE aicare;

\c aicare;

-- Run migration scripts from backend/src/AICare.Infrastructure/Data/Migrations/PostgreSQL/
```

## Step 2: Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=AICare;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
  },
  "DatabaseProvider": "SqlServer",
  "UIL": {
    "JwtSecret": "your-256-bit-secret-key-here-minimum-32-characters",
    "JwtIssuer": "AICare.Platform",
    "JwtAudience": "AICare.API",
    "JwtExpirationMinutes": 60
  },
  "RateLimit": {
    "RequestsPerMinute": 60,
    "Enabled": true
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### appsettings.Development.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=AICare_Dev;User Id=sa;Password=DevPassword123;TrustServerCertificate=True;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Information",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  }
}
```

## Step 3: Build and Run

### Using .NET CLI

```bash
# Restore dependencies
cd backend/src/AICare.API
dotnet restore

# Build
dotnet build

# Run migrations
dotnet ef database update --project ../AICare.Infrastructure

# Run application
dotnet run
```

### Using Visual Studio

1. Open `AICare.PlatformCore.sln`
2. Set `AICare.API` as startup project
3. Press F5 to run

## Step 4: Database Migrations

### Create Initial Migration

```bash
cd backend/src/AICare.Infrastructure

# SQL Server
dotnet ef migrations add InitialCreate --context ApplicationDbContext --output-dir Data/Migrations/SqlServer

# MySQL
dotnet ef migrations add InitialCreate --context ApplicationDbContext --output-dir Data/Migrations/MySQL

# PostgreSQL
dotnet ef migrations add InitialCreate --context ApplicationDbContext --output-dir Data/Migrations/PostgreSQL
```

### Apply Migrations

```bash
dotnet ef database update --context ApplicationDbContext
```

### Seed Data

```bash
cd backend/src/AICare.API
dotnet run --seed-data
```

## Step 5: Verify Installation

### Health Check

```bash
curl http://localhost:5000/health
```

Expected response:
```json
{
  "status": "Healthy",
  "database": "Connected",
  "version": "1.0.0"
}
```

### API Documentation

Navigate to: `http://localhost:5000/swagger`

## Step 6: Create Admin User

```bash
POST http://localhost:5000/api/auth/register
Content-Type: application/json

{
  "username": "admin",
  "email": "admin@aicare.com",
  "password": "Admin@123",
  "fullName": "System Administrator",
  "facilityId": "{facility-guid-from-seed-data}"
}
```

## Step 7: Test Authentication

```bash
POST http://localhost:5000/api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "Admin@123"
}
```

Expected response:
```json
{
  "success": true,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expiresAt": "2025-01-20T12:00:00Z",
    "user": {
      "userId": "...",
      "username": "admin",
      "email": "admin@aicare.com"
    }
  }
}
```

## Step 8: Test API Endpoints

### Get All Users

```bash
GET http://localhost:5000/api/users
Authorization: Bearer {token}
```

### Create Facility

```bash
POST http://localhost:5000/api/facilities
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "Test Hospital",
  "location": "123 Main St, City, Country",
  "contactEmail": "contact@testhospital.com",
  "contactPhone": "+1234567890"
}
```

## Production Deployment

### Docker

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/AICare.API/AICare.API.csproj", "src/AICare.API/"]
COPY ["src/AICare.Application/AICare.Application.csproj", "src/AICare.Application/"]
COPY ["src/AICare.Domain/AICare.Domain.csproj", "src/AICare.Domain/"]
COPY ["src/AICare.Infrastructure/AICare.Infrastructure.csproj", "src/AICare.Infrastructure/"]
COPY ["src/AICare.UIL/AICare.UIL.csproj", "src/AICare.UIL/"]
RUN dotnet restore "src/AICare.API/AICare.API.csproj"
COPY . .
WORKDIR "/src/src/AICare.API"
RUN dotnet build "AICare.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AICare.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AICare.API.dll"]
```

### docker-compose.yml

```yaml
version: '3.8'

services:
  api:
    build:
      context: .
      dockerfile: Dockerfile
    ports:
      - "5000:80"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=Server=db;Database=AICare;User Id=sa;Password=YourStrong@Password;
      - DatabaseProvider=SqlServer
    depends_on:
      - db

  db:
    image: mcr.microsoft.com/mssql/server:2019-latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=YourStrong@Password
    ports:
      - "1433:1433"
    volumes:
      - sqldata:/var/opt/mssql

volumes:
  sqldata:
```

### Build and Run

```bash
docker-compose up -d
```

## Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `ASPNETCORE_ENVIRONMENT` | Environment (Development/Staging/Production) | Development |
| `ConnectionStrings__DefaultConnection` | Database connection string | - |
| `DatabaseProvider` | Database type (SqlServer/MySQL/PostgreSQL) | SqlServer |
| `UIL__JwtSecret` | JWT signing key (min 32 chars) | - |
| `UIL__JwtExpirationMinutes` | Token expiration time | 60 |
| `RateLimit__RequestsPerMinute` | API rate limit | 60 |

## Monitoring

### Application Insights

```json
{
  "ApplicationInsights": {
    "InstrumentationKey": "your-instrumentation-key"
  }
}
```

### Logging

Logs are written to:
- Console (Development)
- File: `logs/aicare-{Date}.log` (Production)
- Application Insights (if configured)

## Troubleshooting

### Database Connection Failed

1. Verify connection string
2. Check database server is running
3. Ensure firewall allows connections
4. Test with SQL client (SSMS, MySQL Workbench, pgAdmin)

### Migration Errors

```bash
# Reset database
dotnet ef database drop --force
dotnet ef database update
```

### JWT Token Invalid

1. Verify `UIL__JwtSecret` is at least 32 characters
2. Check token expiration
3. Ensure clock sync between client and server

## Security Checklist

- [ ] Change default JWT secret
- [ ] Use strong database passwords
- [ ] Enable HTTPS in production
- [ ] Configure CORS properly
- [ ] Enable rate limiting
- [ ] Set up firewall rules
- [ ] Use environment variables for secrets
- [ ] Enable audit logging
- [ ] Regular security updates

## Performance Tuning

### Database Indexes

All critical indexes are created by migrations. Monitor query performance and add additional indexes as needed.

### Caching

```csharp
services.AddMemoryCache();
services.AddDistributedRedisCache(options =>
{
    options.Configuration = "localhost:6379";
});
```

### Connection Pooling

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=AICare;User Id=sa;Password=YourPassword;Max Pool Size=100;Min Pool Size=10;"
  }
}
```

---

## Next Steps

1. Configure frontend to connect to backend
2. Set up CI/CD pipeline
3. Configure monitoring and alerting
4. Perform load testing
5. Security audit
6. Documentation review

---

*AI-Care Platform Core v1.0 - Ready for Production*
