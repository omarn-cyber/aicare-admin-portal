# AI-Care Platform Core - Deployment Guide

## Backend API URL
https://5002-iax26udy7z22fneibs787-0719b532.manus-asia.computer

## Frontend URL  
https://3000-iax26udy7z22fneibs787-0719b532.manus-asia.computer

## Quick Start

### Backend
cd backend-clean/src/API
dotnet run --urls="http://0.0.0.0:5002"

### Frontend
cd client
pnpm dev

## Architecture
- Clean Architecture with .NET 8
- React 19 + TypeScript frontend
- PostgreSQL database
- Repository Pattern + Unit of Work
- AutoMapper for DTO mapping

## Verified Features
✅ Facilities CRUD operations
✅ Database persistence
✅ CORS configured
✅ Swagger documentation
✅ Frontend-backend integration

## Next Steps
- Implement authentication (JWT)
- Add User/Role entities
- Implement remaining entities (AIProviders, Workflows, etc.)
- Add multi-tenancy support
