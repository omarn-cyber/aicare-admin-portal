# AI-Care Platform Core API Documentation

## Overview

The AI-Care Platform Core API provides a comprehensive RESTful interface for managing the entire AI-Care healthcare platform through the Universal Integration Layer (UIL).

**Base URL:** `https://api.aicare.global` (Production) | `http://localhost:5000` (Development)

**API Version:** v1.0

**Authentication:** JWT Bearer Token

---

## Authentication

### POST /api/auth/login

Authenticate user and receive JWT token.

**Request Body:**
```json
{
  "username": "admin",
  "password": "password123"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "550e8400-e29b-41d4-a716-446655440000",
  "expiresAt": "2025-01-20T10:30:00Z",
  "user": {
    "userId": "550e8400-e29b-41d4-a716-446655440000",
    "username": "admin",
    "email": "admin@aicare.global",
    "fullName": "System Administrator",
    "facilityId": "550e8400-e29b-41d4-a716-446655440001",
    "roles": ["Admin", "Manager"]
  }
}
```

### POST /api/auth/register

Register new user account.

**Request Body:**
```json
{
  "username": "newuser",
  "email": "user@example.com",
  "password": "SecurePass123!",
  "fullName": "John Doe",
  "facilityId": "550e8400-e29b-41d4-a716-446655440001"
}
```

---

## API Endpoints

All endpoints require `Authorization: Bearer {token}` header unless otherwise specified.

### Users Management

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/users` | Get all users (paginated) |
| GET | `/api/users/{userId}` | Get user by ID |
| POST | `/api/users` | Create new user |
| PUT | `/api/users/{userId}` | Update user |
| DELETE | `/api/users/{userId}` | Delete user |

### Facilities Management

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/facilities` | Get all facilities |
| GET | `/api/facilities/{facilityId}` | Get facility by ID |
| POST | `/api/facilities` | Create new facility |
| PUT | `/api/facilities/{facilityId}` | Update facility |
| DELETE | `/api/facilities/{facilityId}` | Delete facility |

### Roles & Permissions

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/roles` | Get all roles |
| GET | `/api/roles/{roleId}` | Get role by ID |
| POST | `/api/roles` | Create new role |
| PUT | `/api/roles/{roleId}` | Update role |
| DELETE | `/api/roles/{roleId}` | Delete role |
| GET | `/api/userroleassignments` | Get role assignments |
| POST | `/api/userroleassignments` | Assign role to user |
| DELETE | `/api/userroleassignments/{assignmentId}` | Remove role assignment |

### UIL - API Definitions

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/apidefinitions` | Get all API definitions |
| GET | `/api/apidefinitions/{apiDefinitionId}` | Get API definition by ID |
| POST | `/api/apidefinitions` | Create new API definition |
| PUT | `/api/apidefinitions/{apiDefinitionId}` | Update API definition |
| DELETE | `/api/apidefinitions/{apiDefinitionId}` | Delete API definition |

### UIL - Integration Profiles

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/integrationprofiles` | Get all integration profiles |
| GET | `/api/integrationprofiles/{profileId}` | Get profile by ID |
| POST | `/api/integrationprofiles` | Create new profile |
| PUT | `/api/integrationprofiles/{profileId}` | Update profile |
| DELETE | `/api/integrationprofiles/{profileId}` | Delete profile |

### UIL - Field Mappings

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/fieldmappings` | Get all field mappings |
| GET | `/api/fieldmappings/{mappingId}` | Get mapping by ID |
| POST | `/api/fieldmappings` | Create new mapping |
| PUT | `/api/fieldmappings/{mappingId}` | Update mapping |
| DELETE | `/api/fieldmappings/{mappingId}` | Delete mapping |

### ACE - Prompts

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/prompts` | Get all prompts |
| GET | `/api/prompts/{promptId}` | Get prompt by ID |
| POST | `/api/prompts` | Create new prompt |
| PUT | `/api/prompts/{promptId}` | Update prompt |
| DELETE | `/api/prompts/{promptId}` | Delete prompt |

### ACE - Tools

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/tools` | Get all tools |
| GET | `/api/tools/{toolId}` | Get tool by ID |
| POST | `/api/tools` | Create new tool |
| PUT | `/api/tools/{toolId}` | Update tool |
| DELETE | `/api/tools/{toolId}` | Delete tool |

### ACE - Workflows

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/workflows` | Get all workflows |
| GET | `/api/workflows/{workflowId}` | Get workflow by ID |
| POST | `/api/workflows` | Create new workflow |
| PUT | `/api/workflows/{workflowId}` | Update workflow |
| DELETE | `/api/workflows/{workflowId}` | Delete workflow |

### ACE - Workflow Assignments

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/workflowassignments` | Get all assignments |
| GET | `/api/workflowassignments/{assignmentId}` | Get assignment by ID |
| POST | `/api/workflowassignments` | Create new assignment |
| PUT | `/api/workflowassignments/{assignmentId}` | Update assignment |
| DELETE | `/api/workflowassignments/{assignmentId}` | Delete assignment |

### Audit & Logging

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/auditlogs` | Get audit logs |
| GET | `/api/auditlogs/{logId}` | Get audit log by ID |
| GET | `/api/integrationlogs` | Get integration logs |
| GET | `/api/integrationlogs/{logId}` | Get integration log by ID |

### AI Providers & Quotas

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/aiproviders` | Get all AI providers |
| GET | `/api/aiproviders/{providerId}` | Get provider by ID |
| POST | `/api/aiproviders` | Create new provider |
| PUT | `/api/aiproviders/{providerId}` | Update provider |
| DELETE | `/api/aiproviders/{providerId}` | Delete provider |
| GET | `/api/aiquotas` | Get all quotas |
| GET | `/api/aiquotas/{quotaId}` | Get quota by ID |
| POST | `/api/aiquotas` | Create new quota |
| PUT | `/api/aiquotas/{quotaId}` | Update quota |
| DELETE | `/api/aiquotas/{quotaId}` | Delete quota |
| GET | `/api/tokenusagelogs` | Get token usage logs |

---

## Pagination

All list endpoints support pagination with query parameters:

- `page` (default: 1) - Page number
- `pageSize` (default: 10) - Items per page
- `search` (optional) - Search query

**Example:**
```
GET /api/users?page=2&pageSize=20&search=john
```

**Response Format:**
```json
{
  "items": [...],
  "totalCount": 150,
  "page": 2,
  "pageSize": 20,
  "totalPages": 8
}
```

---

## Error Handling

All errors follow a consistent format:

```json
{
  "requestId": "550e8400-e29b-41d4-a716-446655440000",
  "error": {
    "message": "User not found",
    "type": "KeyNotFoundException",
    "stackTrace": null
  }
}
```

**HTTP Status Codes:**
- `200 OK` - Success
- `201 Created` - Resource created
- `204 No Content` - Success with no response body
- `400 Bad Request` - Invalid input
- `401 Unauthorized` - Missing or invalid token
- `403 Forbidden` - Insufficient permissions
- `404 Not Found` - Resource not found
- `429 Too Many Requests` - Rate limit exceeded
- `500 Internal Server Error` - Server error

---

## Rate Limiting

API requests are rate-limited to:
- **60 requests per minute** per IP
- **1000 requests per hour** per IP

Rate limit headers are included in responses:
```
X-RateLimit-Limit: 60
X-RateLimit-Remaining: 45
X-RateLimit-Reset: 1642780800
```

---

## Interactive API Documentation

Access the interactive Swagger UI at:
- Development: `http://localhost:5000/api-docs`
- Production: `https://api.aicare.global/api-docs`

---

## SDK & Code Examples

### cURL Example
```bash
# Login
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"password123"}'

# Get users with token
curl -X GET http://localhost:5000/api/users \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### JavaScript/TypeScript Example
```typescript
// Login
const response = await fetch('http://localhost:5000/api/auth/login', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({ username: 'admin', password: 'password123' })
});
const { token } = await response.json();

// Get users
const usersResponse = await fetch('http://localhost:5000/api/users', {
  headers: { 'Authorization': `Bearer ${token}` }
});
const users = await usersResponse.json();
```

### C# Example
```csharp
using var client = new HttpClient();
client.BaseAddress = new Uri("http://localhost:5000");

// Login
var loginResponse = await client.PostAsJsonAsync("/api/auth/login", 
    new { username = "admin", password = "password123" });
var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();

// Get users
client.DefaultRequestHeaders.Authorization = 
    new AuthenticationHeaderValue("Bearer", loginResult.Token);
var users = await client.GetFromJsonAsync<PaginatedResponse<UserDto>>("/api/users");
```

---

## Support

For API support, contact:
- Email: api-support@aicare.global
- Documentation: https://docs.aicare.global
- Status: https://status.aicare.global
