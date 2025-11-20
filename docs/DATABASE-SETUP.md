# AI-Care Platform - Database Setup Guide

This document provides comprehensive instructions for setting up and configuring the AI-Care platform database across different environments and database providers.

---

## Table of Contents

1. [Quick Start (PostgreSQL)](#quick-start-postgresql)
2. [Database Provider Options](#database-provider-options)
3. [Running Migrations](#running-migrations)
4. [Seeding Initial Data](#seeding-initial-data)
5. [Backup & Restore](#backup--restore)
6. [Switching Database Providers](#switching-database-providers)
7. [Troubleshooting](#troubleshooting)

---

## Quick Start (PostgreSQL)

### Prerequisites
- PostgreSQL 14+ installed
- .NET 8 SDK installed
- Project cloned from Git repository

### Step 1: Create Database

```bash
# Connect to PostgreSQL
psql -U postgres

# Create database and user
CREATE DATABASE aicare_platform;
CREATE USER aicare_user WITH ENCRYPTED PASSWORD 'your_secure_password';
GRANT ALL PRIVILEGES ON DATABASE aicare_platform TO aicare_user;
\q
```

### Step 2: Update Connection String

Edit `backend-clean/src/API/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=aicare_platform;Username=aicare_user;Password=your_secure_password"
  }
}
```

### Step 3: Run Migrations

```bash
cd backend-clean
dotnet ef database update --project src/Infrastructure --startup-project src/API
```

### Step 4: Seed Initial Data

```bash
cd ..
psql -h localhost -U aicare_user -d aicare_platform -f scripts/seed-data.sql
```

### Step 5: Verify Setup

```bash
psql -h localhost -U aicare_user -d aicare_platform -c "SELECT * FROM \"Users\" WHERE \"Email\" = 'admin@aicare.sa';"
```

**Default Admin Credentials:**
- Email: `admin@aicare.sa`
- Password: `Admin@123`

---

## Database Provider Options

The AI-Care platform supports multiple database providers through Entity Framework Core:

### Supported Providers

| Provider | Package | Connection String Example |
|----------|---------|---------------------------|
| **PostgreSQL** (Default) | `Npgsql.EntityFrameworkCore.PostgreSQL` | `Host=localhost;Database=aicare;Username=user;Password=pass` |
| **SQL Server** | `Microsoft.EntityFrameworkCore.SqlServer` | `Server=localhost;Database=aicare;User Id=sa;Password=pass;TrustServerCertificate=True` |
| **MySQL** | `Pomelo.EntityFrameworkCore.MySql` | `Server=localhost;Database=aicare;User=root;Password=pass` |
| **SQLite** (Dev only) | `Microsoft.EntityFrameworkCore.Sqlite` | `Data Source=aicare.db` |

---

## Running Migrations

### Apply All Pending Migrations

```bash
cd backend-clean
dotnet ef database update --project src/Infrastructure --startup-project src/API
```

### Create a New Migration

```bash
dotnet ef migrations add MigrationName --project src/Infrastructure --startup-project src/API
```

### Rollback to Specific Migration

```bash
dotnet ef database update MigrationName --project src/Infrastructure --startup-project src/API
```

### Remove Last Migration (if not applied)

```bash
dotnet ef migrations remove --project src/Infrastructure --startup-project src/API
```

### Generate SQL Script (for production)

```bash
dotnet ef migrations script --project src/Infrastructure --startup-project src/API --output migrations.sql
```

---

## Seeding Initial Data

### Using SQL Script (Recommended)

```bash
# PostgreSQL
psql -h localhost -U aicare_user -d aicare_platform -f scripts/seed-data.sql

# SQL Server
sqlcmd -S localhost -d aicare_platform -U sa -P password -i scripts/seed-data.sql

# MySQL
mysql -h localhost -u root -p aicare_platform < scripts/seed-data.sql
```

### What Gets Seeded

- **1 Default Facility:** AI-Care Headquarters
- **3 Default Roles:** System Administrator, Facility Administrator, Clinician
- **1 Admin User:** admin@aicare.sa (Password: Admin@123)
- **3 Sample UIL Connectors:** Epic FHIR, LabCorp, Pharmacy API
- **4 Sample Custom Parameters:** Example headers, query params, body fields
- **2 Sample AI Providers:** OpenAI GPT-4, Azure OpenAI

### Customizing Seed Data

Edit `scripts/seed-data.sql` to:
- Change default admin password
- Add more facilities
- Add custom roles
- Add your own UIL connectors

---

## Backup & Restore

### Export Database

```bash
# Using the provided script
./scripts/export-data.sh

# Manual export (PostgreSQL)
pg_dump -h localhost -U aicare_user -d aicare_platform > backup.sql

# Manual export (SQL Server)
sqlcmd -S localhost -Q "BACKUP DATABASE aicare_platform TO DISK='backup.bak'"

# Manual export (MySQL)
mysqldump -h localhost -u root -p aicare_platform > backup.sql
```

### Import Database

```bash
# Using the provided script
./scripts/import-data.sh backups/aicare-platform-20231120-143000.sql

# Manual import (PostgreSQL)
psql -h localhost -U aicare_user -d aicare_platform < backup.sql

# Manual import (SQL Server)
sqlcmd -S localhost -Q "RESTORE DATABASE aicare_platform FROM DISK='backup.bak'"

# Manual import (MySQL)
mysql -h localhost -u root -p aicare_platform < backup.sql
```

---

## Switching Database Providers

### From PostgreSQL to SQL Server

**Step 1:** Install SQL Server package

```bash
cd backend-clean/src/Infrastructure
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
```

**Step 2:** Update `Program.cs` in `backend-clean/src/API/Program.cs`

```csharp
// Replace this:
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

// With this:
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
```

**Step 3:** Update connection string in `appsettings.Development.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=aicare_platform;User Id=sa;Password=YourPassword;TrustServerCertificate=True"
  }
}
```

**Step 4:** Delete old migrations and create new ones

```bash
# Delete all files in src/Infrastructure/Migrations/
rm -rf src/Infrastructure/Migrations/*

# Create initial migration for SQL Server
dotnet ef migrations add InitialCreate --project src/Infrastructure --startup-project src/API

# Apply migration
dotnet ef database update --project src/Infrastructure --startup-project src/API
```

### From PostgreSQL to MySQL

**Step 1:** Install MySQL package

```bash
cd backend-clean/src/Infrastructure
dotnet add package Pomelo.EntityFrameworkCore.MySql
```

**Step 2:** Update `Program.cs`

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
```

**Step 3:** Update connection string

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=aicare_platform;User=root;Password=YourPassword"
  }
}
```

**Step 4:** Recreate migrations (same as SQL Server steps above)

---

## Troubleshooting

### Migration Errors

**Error:** `The EF Core tools version '8.0.0' is older than that of the runtime '8.0.1'`

**Solution:**
```bash
dotnet tool update --global dotnet-ef
```

---

**Error:** `A network-related or instance-specific error occurred while establishing a connection to SQL Server`

**Solution:**
- Verify database server is running
- Check connection string (host, port, credentials)
- Ensure firewall allows database port (5432 for PostgreSQL, 1433 for SQL Server, 3306 for MySQL)

---

**Error:** `Login failed for user 'aicare_user'`

**Solution:**
```sql
-- PostgreSQL
GRANT ALL PRIVILEGES ON DATABASE aicare_platform TO aicare_user;
GRANT ALL ON SCHEMA public TO aicare_user;

-- SQL Server
USE aicare_platform;
CREATE USER aicare_user FOR LOGIN aicare_user;
ALTER ROLE db_owner ADD MEMBER aicare_user;
```

---

### Seed Data Errors

**Error:** `duplicate key value violates unique constraint`

**Solution:**
The seed data script includes `ON CONFLICT DO NOTHING` clauses. If you still get errors:

```sql
-- Clear all data first
TRUNCATE TABLE "UserRoleAssignments", "Users", "Facilities", "Roles" CASCADE;

-- Then run seed script again
```

---

### Performance Issues

**Slow queries?**

```sql
-- PostgreSQL: Create indexes
CREATE INDEX idx_users_email ON "Users"("Email");
CREATE INDEX idx_users_facility ON "Users"("FacilityId");
CREATE INDEX idx_uil_connectors_status ON "UILConnectors"("Status");
CREATE INDEX idx_audit_logs_timestamp ON "AuditLogs"("Timestamp");

-- SQL Server: Same syntax
-- MySQL: Same syntax
```

---

## Environment-Specific Configuration

### Development

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=aicare_dev;Username=dev_user;Password=dev_pass"
  }
}
```

### Staging

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=staging-db.example.com;Database=aicare_staging;Username=staging_user;Password=staging_pass;SslMode=Require"
  }
}
```

### Production

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=prod-db.example.com;Database=aicare_prod;Username=prod_user;Password=prod_pass;SslMode=Require;Pooling=true;MinPoolSize=5;MaxPoolSize=100"
  }
}
```

**Security Best Practices:**
- Use environment variables for connection strings in production
- Enable SSL/TLS for database connections
- Use connection pooling
- Implement read replicas for high-traffic scenarios

---

## Additional Resources

- [Entity Framework Core Documentation](https://learn.microsoft.com/en-us/ef/core/)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)
- [SQL Server Documentation](https://learn.microsoft.com/en-us/sql/)
- [MySQL Documentation](https://dev.mysql.com/doc/)

---

**Need Help?**

Contact the AI-Care development team or refer to the main [DEPLOYMENT.md](./DEPLOYMENT.md) guide for full deployment instructions.
