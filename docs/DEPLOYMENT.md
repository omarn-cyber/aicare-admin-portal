# AI-Care Platform - Deployment Guide

This guide provides step-by-step instructions for deploying the AI-Care platform to various hosting environments.

---

## Table of Contents

1. [Prerequisites](#prerequisites)
2. [Deployment Options](#deployment-options)
3. [Manus Platform Deployment](#manus-platform-deployment)
4. [Azure Deployment](#azure-deployment)
5. [AWS Deployment](#aws-deployment)
6. [Docker Deployment](#docker-deployment)
7. [Environment Configuration](#environment-configuration)
8. [Post-Deployment](#post-deployment)
9. [Troubleshooting](#troubleshooting)

---

## Prerequisites

### Required Software
- .NET 8 SDK
- Node.js 22+ (for frontend build)
- PostgreSQL 14+ (or SQL Server / MySQL)
- Git

### Required Accounts
- Hosting provider account (Azure / AWS / Manus)
- Database hosting (if not using provider's managed database)
- Domain registrar (for custom domains)

---

## Deployment Options

| Option | Best For | Complexity | Cost |
|--------|----------|------------|------|
| **Manus Platform** | Quick deployment, development | Low | Free tier available |
| **Azure** | Enterprise, HIPAA compliance | Medium | Pay-as-you-go |
| **AWS** | Scalability, global reach | Medium | Pay-as-you-go |
| **Docker** | Self-hosted, on-premises | High | Infrastructure costs |

---

## Manus Platform Deployment

### Step 1: Publish Backend

**In your Manus webdev chat:**

1. Ensure all changes are committed
2. Click **"Publish"** button in the Manus UI
3. Wait for deployment to complete
4. Copy the published backend URL (e.g., `https://aicare-backend.manus.space`)

### Step 2: Configure Frontend

Update `client/src/lib/api-client.ts`:

```typescript
const API_BASE_URL = import.meta.env.VITE_API_URL || 'https://aicare-backend.manus.space/api';
```

### Step 3: Publish Frontend

1. Build the frontend:
   ```bash
   cd client
   npm run build
   ```

2. Deploy the `dist/` folder using Manus publish feature

3. Get the frontend URL (e.g., `https://aicare-admin.manus.space`)

### Step 4: Configure CORS

Update `backend-clean/src/API/Program.cs`:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("https://aicare-admin.manus.space")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});
```

### Step 5: Set Environment Variables

In Manus settings, add:
- `JWT_SECRET`: Your JWT signing key
- `DATABASE_URL`: PostgreSQL connection string
- `CORS_ORIGINS`: Frontend URLs

---

## Azure Deployment

### Architecture

```
Azure App Service (Backend) → Azure Database for PostgreSQL
Azure Static Web Apps (Frontend) → Backend API
```

### Step 1: Create Azure Resources

```bash
# Login to Azure
az login

# Create resource group
az group create --name aicare-rg --location eastus

# Create PostgreSQL server
az postgres flexible-server create \
  --resource-group aicare-rg \
  --name aicare-db-server \
  --location eastus \
  --admin-user aicare_admin \
  --admin-password "YourSecurePassword123!" \
  --sku-name Standard_B1ms \
  --version 14

# Create database
az postgres flexible-server db create \
  --resource-group aicare-rg \
  --server-name aicare-db-server \
  --database-name aicare_platform

# Create App Service Plan
az appservice plan create \
  --name aicare-plan \
  --resource-group aicare-rg \
  --sku B1 \
  --is-linux

# Create App Service for Backend
az webapp create \
  --resource-group aicare-rg \
  --plan aicare-plan \
  --name aicare-backend \
  --runtime "DOTNETCORE:8.0"
```

### Step 2: Configure App Service

```bash
# Set connection string
az webapp config connection-string set \
  --resource-group aicare-rg \
  --name aicare-backend \
  --connection-string-type PostgreSQL \
  --settings DefaultConnection="Host=aicare-db-server.postgres.database.azure.com;Database=aicare_platform;Username=aicare_admin;Password=YourSecurePassword123!;SslMode=Require"

# Set environment variables
az webapp config appsettings set \
  --resource-group aicare-rg \
  --name aicare-backend \
  --settings \
    JWT_SECRET="your-jwt-secret-key" \
    ASPNETCORE_ENVIRONMENT="Production"
```

### Step 3: Deploy Backend

```bash
cd backend-clean

# Publish the app
dotnet publish src/API/API.csproj -c Release -o ./publish

# Create deployment package
cd publish
zip -r ../deploy.zip .

# Deploy to Azure
az webapp deployment source config-zip \
  --resource-group aicare-rg \
  --name aicare-backend \
  --src ../deploy.zip
```

### Step 4: Run Database Migrations

```bash
# Get database connection string
DB_CONN=$(az webapp config connection-string list \
  --resource-group aicare-rg \
  --name aicare-backend \
  --query "[?name=='DefaultConnection'].value" -o tsv)

# Run migrations locally against Azure database
dotnet ef database update --connection "$DB_CONN"

# Seed data
psql "$DB_CONN" -f scripts/seed-data.sql
```

### Step 5: Deploy Frontend (Azure Static Web Apps)

```bash
cd client

# Build frontend
npm run build

# Create Static Web App
az staticwebapp create \
  --name aicare-frontend \
  --resource-group aicare-rg \
  --location eastus2

# Deploy
az staticwebapp deploy \
  --name aicare-frontend \
  --resource-group aicare-rg \
  --app-location ./dist
```

---

## AWS Deployment

### Architecture

```
Elastic Beanstalk (Backend) → RDS PostgreSQL
S3 + CloudFront (Frontend) → Backend API
```

### Step 1: Create RDS Database

```bash
# Create RDS PostgreSQL instance
aws rds create-db-instance \
  --db-instance-identifier aicare-db \
  --db-instance-class db.t3.micro \
  --engine postgres \
  --engine-version 14.7 \
  --master-username aicare_admin \
  --master-user-password YourSecurePassword123! \
  --allocated-storage 20 \
  --vpc-security-group-ids sg-xxxxxxxx \
  --db-name aicare_platform \
  --backup-retention-period 7 \
  --publicly-accessible
```

### Step 2: Deploy Backend to Elastic Beanstalk

```bash
# Install EB CLI
pip install awsebcli

# Initialize EB application
cd backend-clean
eb init -p "64bit Amazon Linux 2 v2.5.0 running .NET 8" aicare-backend

# Create environment
eb create aicare-backend-env

# Set environment variables
eb setenv \
  JWT_SECRET="your-jwt-secret-key" \
  ASPNETCORE_ENVIRONMENT="Production" \
  ConnectionStrings__DefaultConnection="Host=aicare-db.xxxxx.us-east-1.rds.amazonaws.com;Database=aicare_platform;Username=aicare_admin;Password=YourSecurePassword123!"

# Deploy
eb deploy
```

### Step 3: Deploy Frontend to S3 + CloudFront

```bash
cd client

# Build frontend
npm run build

# Create S3 bucket
aws s3 mb s3://aicare-frontend

# Enable static website hosting
aws s3 website s3://aicare-frontend --index-document index.html --error-document index.html

# Upload files
aws s3 sync ./dist s3://aicare-frontend --acl public-read

# Create CloudFront distribution
aws cloudfront create-distribution \
  --origin-domain-name aicare-frontend.s3.amazonaws.com \
  --default-root-object index.html
```

---

## Docker Deployment

### Step 1: Create Dockerfiles

**Backend Dockerfile** (`backend-clean/Dockerfile`):

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/API/API.csproj", "src/API/"]
COPY ["src/Application/Application.csproj", "src/Application/"]
COPY ["src/Domain/Domain.csproj", "src/Domain/"]
COPY ["src/Infrastructure/Infrastructure.csproj", "src/Infrastructure/"]
RUN dotnet restore "src/API/API.csproj"
COPY . .
WORKDIR "/src/src/API"
RUN dotnet build "API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "API.dll"]
```

**Frontend Dockerfile** (`client/Dockerfile`):

```dockerfile
FROM node:22-alpine AS build
WORKDIR /app
COPY package*.json ./
RUN npm ci
COPY . .
RUN npm run build

FROM nginx:alpine
COPY --from=build /app/dist /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
```

### Step 2: Create Docker Compose

**`docker-compose.yml`**:

```yaml
version: '3.8'

services:
  database:
    image: postgres:14
    environment:
      POSTGRES_DB: aicare_platform
      POSTGRES_USER: aicare_user
      POSTGRES_PASSWORD: aicare_secure_2024
    volumes:
      - postgres_data:/var/lib/postgresql/data
      - ./scripts/seed-data.sql:/docker-entrypoint-initdb.d/seed-data.sql
    ports:
      - "5432:5432"

  backend:
    build:
      context: ./backend-clean
      dockerfile: Dockerfile
    environment:
      ConnectionStrings__DefaultConnection: "Host=database;Database=aicare_platform;Username=aicare_user;Password=aicare_secure_2024"
      JWT_SECRET: "your-jwt-secret-key-change-in-production"
      ASPNETCORE_ENVIRONMENT: "Production"
    ports:
      - "5148:80"
    depends_on:
      - database

  frontend:
    build:
      context: ./client
      dockerfile: Dockerfile
    ports:
      - "3000:80"
    depends_on:
      - backend

volumes:
  postgres_data:
```

### Step 3: Deploy with Docker Compose

```bash
# Build and start all services
docker-compose up -d

# Check logs
docker-compose logs -f

# Run migrations
docker-compose exec backend dotnet ef database update

# Access the application
# Frontend: http://localhost:3000
# Backend: http://localhost:5148
```

---

## Environment Configuration

### Required Environment Variables

| Variable | Description | Example |
|----------|-------------|---------|
| `ConnectionStrings__DefaultConnection` | Database connection string | `Host=localhost;Database=aicare;...` |
| `JWT_SECRET` | JWT signing key (min 32 chars) | `your-super-secret-jwt-key-min-32-chars` |
| `ASPNETCORE_ENVIRONMENT` | Environment name | `Production` |
| `CORS_ORIGINS` | Allowed frontend URLs | `https://aicare-admin.manus.space` |
| `OPENAI_API_KEY` | OpenAI API key (optional) | `sk-...` |

### Security Best Practices

1. **Never commit secrets to Git**
   - Use `.gitignore` for `appsettings.Production.json`
   - Use environment variables or secret managers

2. **Use strong JWT secrets**
   ```bash
   # Generate a secure JWT secret
   openssl rand -base64 32
   ```

3. **Enable HTTPS in production**
   - Use SSL/TLS certificates
   - Redirect HTTP to HTTPS

4. **Secure database connections**
   - Use SSL/TLS for database connections
   - Restrict database access by IP

---

## Post-Deployment

### 1. Verify Deployment

```bash
# Check backend health
curl https://your-backend-url/health

# Check database connection
curl https://your-backend-url/api/health/db

# Test login
curl -X POST https://your-backend-url/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@aicare.sa","password":"Admin@123"}'
```

### 2. Change Default Admin Password

```sql
-- Connect to database
psql -h your-db-host -U aicare_user -d aicare_platform

-- Update admin password (use BCrypt hash)
UPDATE "Users" 
SET "PasswordHash" = '$2a$12$NEW_BCRYPT_HASH_HERE'
WHERE "Email" = 'admin@aicare.sa';
```

### 3. Configure Custom Domain

**Azure:**
```bash
az webapp config hostname add \
  --resource-group aicare-rg \
  --webapp-name aicare-backend \
  --hostname api.yourdomain.com
```

**AWS:**
```bash
# Create Route 53 record pointing to Elastic Beanstalk URL
```

### 4. Set Up Monitoring

- Configure application insights (Azure)
- Set up CloudWatch (AWS)
- Enable error logging and alerts

---

## Troubleshooting

### Backend Not Starting

**Check logs:**
```bash
# Azure
az webapp log tail --resource-group aicare-rg --name aicare-backend

# AWS
eb logs

# Docker
docker-compose logs backend
```

**Common issues:**
- Missing environment variables
- Database connection failed
- Port already in use

---

### Database Migration Errors

**Error:** `Npgsql.NpgsqlException: 28P01: password authentication failed`

**Solution:**
- Verify connection string credentials
- Check database firewall rules
- Ensure SSL mode is correct

---

### CORS Errors

**Error:** `Access to XMLHttpRequest has been blocked by CORS policy`

**Solution:**
Update `Program.cs`:
```csharp
app.UseCors("AllowFrontend");
```

Ensure frontend URL is in `CORS_ORIGINS` environment variable.

---

## Maintenance

### Backup Strategy

1. **Automated daily backups** using cloud provider tools
2. **Manual backups before major updates**:
   ```bash
   ./scripts/export-data.sh
   ```

### Update Procedure

1. Test updates in staging environment
2. Create database backup
3. Deploy new version
4. Run database migrations
5. Verify functionality
6. Monitor for errors

---

## Additional Resources

- [Azure App Service Documentation](https://learn.microsoft.com/en-us/azure/app-service/)
- [AWS Elastic Beanstalk Documentation](https://docs.aws.amazon.com/elasticbeanstalk/)
- [Docker Documentation](https://docs.docker.com/)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)

---

**Need Help?**

Contact the AI-Care development team or refer to the [DATABASE-SETUP.md](./DATABASE-SETUP.md) guide for database-specific issues.
