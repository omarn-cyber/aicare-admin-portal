# AI-Care Platform Core v1.0 - Complete Deployment Guide

## Table of Contents
1. [Prerequisites](#prerequisites)
2. [Quick Start with Docker](#quick-start-with-docker)
3. [Manual Deployment](#manual-deployment)
4. [Database Setup](#database-setup)
5. [Configuration](#configuration)
6. [Testing the Deployment](#testing-the-deployment)
7. [Troubleshooting](#troubleshooting)

---

## Prerequisites

### Required Software
- **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Database** (choose one):
  - PostgreSQL 14+ (recommended)
  - MySQL 8.0+
  - SQL Server 2019+
- **Docker & Docker Compose** (optional, for containerized deployment)
- **Git** (for version control)

### System Requirements
- **CPU**: 2+ cores
- **RAM**: 4GB minimum, 8GB recommended
- **Storage**: 10GB minimum
- **OS**: Linux, Windows, or macOS

---

## Quick Start with Docker

### 1. Clone the Repository
```bash
git clone <repository-url>
cd aicare-admin-portal/backend
```

### 2. Configure Environment Variables
```bash
# Create .env file
cat > .env << EOF
DB_PASSWORD=YourSecurePassword123!
JWT_SECRET=YourSuperSecretJWTKeyThatIsAtLeast32CharactersLong123!
ASPNETCORE_ENVIRONMENT=Production
EOF
```

### 3. Start with Docker Compose
```bash
# Start with PostgreSQL (default)
docker-compose up -d

# Or start with MySQL
docker-compose --profile mysql up -d

# Or start with SQL Server
docker-compose --profile sqlserver up -d
```

### 4. Verify Deployment
```bash
# Check running containers
docker-compose ps

# View API logs
docker-compose logs -f api

# Test API health
curl http://localhost:5000/api/health
```

### 5. Access the Application
- **API**: http://localhost:5000
- **Swagger UI**: http://localhost:5000/swagger
- **Frontend** (if enabled): http://localhost:3000

---

## Manual Deployment

### 1. Database Setup

#### PostgreSQL
```bash
# Install PostgreSQL
sudo apt-get install postgresql postgresql-contrib

# Create database and user
sudo -u postgres psql << EOF
CREATE DATABASE aicare_platform;
CREATE USER aicare_admin WITH PASSWORD 'YourSecurePassword123!';
GRANT ALL PRIVILEGES ON DATABASE aicare_platform TO aicare_admin;
\q
EOF

# Run migrations
cd database
./setup-database.sh postgres
```

#### MySQL
```bash
# Install MySQL
sudo apt-get install mysql-server

# Create database and user
sudo mysql << EOF
CREATE DATABASE aicare_platform;
CREATE USER 'aicare_admin'@'localhost' IDENTIFIED BY 'YourSecurePassword123!';
GRANT ALL PRIVILEGES ON aicare_platform.* TO 'aicare_admin'@'localhost';
FLUSH PRIVILEGES;
EXIT;
EOF

# Run migrations
cd database
./setup-database.sh mysql
```

#### SQL Server
```bash
# Install SQL Server (Linux)
# Follow: https://docs.microsoft.com/en-us/sql/linux/sql-server-linux-setup

# Create database
sqlcmd -S localhost -U SA -P 'YourSecurePassword123!' << EOF
CREATE DATABASE aicare_platform;
GO
EXIT
EOF

# Run migrations
cd database
./setup-database.sh sqlserver
```

### 2. Configure Application

#### Update appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=aicare_platform;Username=aicare_admin;Password=YourSecurePassword123!"
  },
  "JWT": {
    "Secret": "YourSuperSecretJWTKeyThatIsAtLeast32CharactersLong123!",
    "Issuer": "AICare.PlatformCore",
    "Audience": "AICare.Clients",
    "ExpirationMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### 3. Build and Run

```bash
# Restore dependencies
dotnet restore

# Build the solution
dotnet build --configuration Release

# Run the API
cd src/AICare.API
dotnet run --configuration Release
```

---

## Database Setup

### Connection Strings

#### PostgreSQL
```
Host=localhost;Port=5432;Database=aicare_platform;Username=aicare_admin;Password=YourPassword
```

#### MySQL
```
Server=localhost;Port=3306;Database=aicare_platform;User=aicare_admin;Password=YourPassword
```

#### SQL Server
```
Server=localhost;Database=aicare_platform;User Id=aicare_admin;Password=YourPassword;TrustServerCertificate=True
```

### Running Migrations

#### Automatic (Recommended)
```bash
cd database
./setup-database.sh [postgres|mysql|sqlserver]
```

#### Manual
```bash
# PostgreSQL
psql -h localhost -U aicare_admin -d aicare_platform -f migrations/001_InitialCreate_PostgreSQL.sql
psql -h localhost -U aicare_admin -d aicare_platform -f seeds/002_SeedData.sql

# MySQL
mysql -h localhost -u aicare_admin -p aicare_platform < migrations/001_InitialCreate_MySQL.sql

# SQL Server
sqlcmd -S localhost -U aicare_admin -P YourPassword -d aicare_platform -i migrations/001_InitialCreate_SqlServer.sql
```

---

## Configuration

### Environment Variables

| Variable | Description | Default | Required |
|----------|-------------|---------|----------|
| `ASPNETCORE_ENVIRONMENT` | Environment (Development/Production) | Development | No |
| `ConnectionStrings__DefaultConnection` | Database connection string | - | Yes |
| `JWT__Secret` | JWT signing key (min 32 chars) | - | Yes |
| `JWT__Issuer` | JWT issuer | AICare.PlatformCore | No |
| `JWT__Audience` | JWT audience | AICare.Clients | No |
| `JWT__ExpirationMinutes` | Token expiration time | 60 | No |

### Security Configuration

#### Production Checklist
- [ ] Change default admin password
- [ ] Use strong JWT secret (32+ characters)
- [ ] Enable HTTPS
- [ ] Configure CORS properly
- [ ] Use environment variables for secrets
- [ ] Enable rate limiting
- [ ] Configure firewall rules
- [ ] Set up SSL/TLS for database connections
- [ ] Enable audit logging
- [ ] Configure backup strategy

---

## Testing the Deployment

### 1. Health Check
```bash
curl http://localhost:5000/api/health
```

Expected response:
```json
{
  "status": "Healthy",
  "timestamp": "2025-01-20T10:30:00Z"
}
```

### 2. Login Test
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "username": "admin",
    "password": "Admin@123"
  }'
```

Expected response:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "userId": "99999999-9999-9999-9999-999999999999",
  "username": "admin",
  "expiresAt": "2025-01-20T11:30:00Z"
}
```

### 3. API Test
```bash
# Get facilities (requires authentication)
TOKEN="<your-jwt-token>"

curl http://localhost:5000/api/facilities \
  -H "Authorization: Bearer $TOKEN"
```

### 4. Swagger UI
Open browser: http://localhost:5000/swagger

---

## Troubleshooting

### Common Issues

#### 1. Database Connection Failed
**Symptom**: `Cannot connect to database` error

**Solutions**:
- Verify database is running: `docker-compose ps` or `systemctl status postgresql`
- Check connection string in appsettings.json
- Verify database credentials
- Check firewall rules
- Ensure database accepts connections from application host

#### 2. JWT Token Invalid
**Symptom**: `401 Unauthorized` errors

**Solutions**:
- Verify JWT secret matches between configuration and token generation
- Check token expiration time
- Ensure clock synchronization between servers
- Verify token format in Authorization header: `Bearer <token>`

#### 3. Migration Errors
**Symptom**: Database schema errors

**Solutions**:
- Drop and recreate database
- Run migrations in correct order
- Check database user permissions
- Verify SQL syntax for your database provider

#### 4. Port Already in Use
**Symptom**: `Address already in use` error

**Solutions**:
```bash
# Find process using port 5000
lsof -i :5000

# Kill the process
kill -9 <PID>

# Or change port in appsettings.json
```

#### 5. Docker Container Won't Start
**Symptom**: Container exits immediately

**Solutions**:
```bash
# Check logs
docker-compose logs api

# Rebuild containers
docker-compose down
docker-compose build --no-cache
docker-compose up -d
```

### Logs

#### Docker
```bash
# View all logs
docker-compose logs

# Follow API logs
docker-compose logs -f api

# View specific service
docker-compose logs postgres
```

#### Manual Deployment
```bash
# Application logs location
tail -f /var/log/aicare/api.log

# Or check console output
dotnet run
```

---

## Production Deployment Checklist

### Pre-Deployment
- [ ] Review and update configuration files
- [ ] Set strong passwords and secrets
- [ ] Configure SSL/TLS certificates
- [ ] Set up monitoring and alerting
- [ ] Configure backup strategy
- [ ] Review security settings
- [ ] Test in staging environment

### Deployment
- [ ] Deploy database migrations
- [ ] Deploy application code
- [ ] Verify environment variables
- [ ] Start services
- [ ] Run smoke tests
- [ ] Monitor logs for errors

### Post-Deployment
- [ ] Change default admin password
- [ ] Verify all endpoints working
- [ ] Test authentication flow
- [ ] Check database connections
- [ ] Monitor performance metrics
- [ ] Set up automated backups
- [ ] Configure log rotation
- [ ] Document deployment details

---

## Support

For issues and questions:
- **Documentation**: See `/backend/docs/` directory
- **API Reference**: http://localhost:5000/swagger
- **Architecture**: See `SYSTEM_ARCHITECTURE.md`
- **Database Schema**: See `DATABASE_SCHEMA.md`

---

## Default Credentials

**⚠️ IMPORTANT: Change these immediately after first login!**

- **Username**: `admin`
- **Password**: `Admin@123`
- **Email**: `admin@aicare.global`

---

## Next Steps

1. **Change default password**
2. **Configure AI providers** (OpenAI, Gemini, Claude)
3. **Set up facilities** for your organization
4. **Create user accounts** with appropriate roles
5. **Define workflows** for your use cases
6. **Configure API integrations** (UIL)
7. **Test end-to-end workflows**

---

**AI-Care Platform Core v1.0**  
© 2025 AI-Care Global. All rights reserved.
