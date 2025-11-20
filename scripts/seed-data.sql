-- ============================================================================
-- AI-Care Platform - Database Seed Data Script
-- ============================================================================
-- This script creates default admin user and sample data for initial setup
-- Run this AFTER applying EF Core migrations
--
-- Usage:
--   psql -h localhost -U aicare_user -d aicare_platform -f scripts/seed-data.sql
--
-- Default Admin Credentials:
--   Username: admin@aicare.sa
--   Password: Admin@123
-- ============================================================================

-- Clear existing data (optional - comment out if you want to preserve data)
-- TRUNCATE TABLE "UserRoleAssignments", "Users", "Facilities", "Roles", "UILConnectors", "CustomParameters" CASCADE;

-- ============================================================================
-- 1. CREATE DEFAULT FACILITY
-- ============================================================================

INSERT INTO "Facilities" ("Id", "Name", "Code", "Type", "Address", "City", "State", "Country", "PostalCode", "Phone", "Email", "IsActive", "CreatedAt", "CreatedBy", "UpdatedAt", "UpdatedBy")
VALUES 
(
    1,
    'AI-Care Headquarters',
    'HQ001',
    'Hospital',
    '123 Healthcare Boulevard',
    'Riyadh',
    'Riyadh Province',
    'Saudi Arabia',
    '12345',
    '+966-11-1234567',
    'hq@aicare.sa',
    true,
    NOW(),
    'system',
    NOW(),
    'system'
)
ON CONFLICT ("Id") DO NOTHING;

-- ============================================================================
-- 2. CREATE DEFAULT ROLES
-- ============================================================================

INSERT INTO "Roles" ("Id", "Name", "Description", "Permissions", "IsActive", "CreatedAt", "CreatedBy", "UpdatedAt", "UpdatedBy")
VALUES 
(
    1,
    'System Administrator',
    'Full system access with all permissions',
    '["users.read", "users.create", "users.update", "users.delete", "facilities.read", "facilities.create", "facilities.update", "facilities.delete", "roles.read", "roles.create", "roles.update", "roles.delete", "uil.read", "uil.create", "uil.update", "uil.delete", "workflows.read", "workflows.create", "workflows.update", "workflows.delete", "audit.read", "settings.manage"]',
    true,
    NOW(),
    'system',
    NOW(),
    'system'
),
(
    2,
    'Facility Administrator',
    'Facility-level administrative access',
    '["users.read", "users.create", "users.update", "facilities.read", "workflows.read", "workflows.create", "workflows.update", "audit.read"]',
    true,
    NOW(),
    'system',
    NOW(),
    'system'
),
(
    3,
    'Clinician',
    'Clinical staff access to workflows and patient data',
    '["workflows.read", "workflows.execute", "patients.read", "patients.update"]',
    true,
    NOW(),
    'system',
    NOW(),
    'system'
)
ON CONFLICT ("Id") DO NOTHING;

-- ============================================================================
-- 3. CREATE DEFAULT ADMIN USER
-- ============================================================================
-- Password: Admin@123 (BCrypt hashed)
-- Hash generated with: BCrypt.Net.BCrypt.HashPassword("Admin@123", 12)

INSERT INTO "Users" ("Id", "Email", "PasswordHash", "FirstName", "LastName", "Phone", "FacilityId", "IsActive", "LastLoginAt", "CreatedAt", "CreatedBy", "UpdatedAt", "UpdatedBy")
VALUES 
(
    1,
    'admin@aicare.sa',
    '$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/LewY5GyYILf8.6jdC',  -- Password: Admin@123
    'System',
    'Administrator',
    '+966-50-1234567',
    1,  -- AI-Care Headquarters
    true,
    NULL,
    NOW(),
    'system',
    NOW(),
    'system'
)
ON CONFLICT ("Email") DO NOTHING;

-- ============================================================================
-- 4. ASSIGN ADMIN ROLE TO DEFAULT USER
-- ============================================================================

INSERT INTO "UserRoleAssignments" ("UserId", "RoleId", "AssignedAt", "AssignedBy")
VALUES 
(
    1,  -- admin@aicare.sa
    1,  -- System Administrator role
    NOW(),
    'system'
)
ON CONFLICT ("UserId", "RoleId") DO NOTHING;

-- ============================================================================
-- 5. CREATE SAMPLE UIL CONNECTORS (Optional - for testing)
-- ============================================================================

INSERT INTO "UILConnectors" ("Id", "Name", "Provider", "Description", "ApiType", "AuthType", "BaseUrl", "ApiKey", "RateLimit", "Timeout", "Status", "IsActive", "ConnectionTestPassed", "LastTestedAt", "CompletenessPercentage", "CreatedAt", "CreatedBy", "UpdatedAt", "UpdatedBy")
VALUES 
(
    1,
    'Epic FHIR API',
    'Epic Systems',
    'FHIR-compliant API for Epic EMR integration',
    'FHIR',
    'OAuth2',
    'https://fhir.epic.com/interconnect-fhir-oauth',
    NULL,  -- OAuth2 doesn't use API key
    1000,
    30,
    'Draft',
    false,
    false,
    NULL,
    60,
    NOW(),
    'system',
    NOW(),
    'system'
),
(
    2,
    'LabCorp Test Results API',
    'LabCorp',
    'Laboratory test results integration',
    'REST',
    'ApiKey',
    'https://api.labcorp.com/v1',
    'lc_test_key_placeholder',  -- Replace with real key
    500,
    30,
    'Draft',
    false,
    false,
    NULL,
    45,
    NOW(),
    'system',
    NOW(),
    'system'
),
(
    3,
    'Pharmacy Benefit Manager API',
    'Express Scripts',
    'Prescription and pharmacy benefits management',
    'REST',
    'Bearer',
    'https://api.express-scripts.com/v2',
    'es_bearer_token_placeholder',  -- Replace with real token
    1000,
    30,
    'Draft',
    false,
    false,
    NULL,
    30,
    NOW(),
    'system',
    NOW(),
    'system'
)
ON CONFLICT ("Id") DO NOTHING;

-- ============================================================================
-- 6. CREATE SAMPLE CUSTOM PARAMETERS FOR UIL CONNECTORS
-- ============================================================================

INSERT INTO "CustomParameters" ("Id", "UILConnectorId", "Name", "Value", "Location", "Required", "Description", "CreatedAt", "CreatedBy", "UpdatedAt", "UpdatedBy")
VALUES 
-- Epic FHIR API parameters
(
    1,
    1,  -- Epic FHIR API
    'client_id',
    'epic_client_id_placeholder',
    'body',
    true,
    'OAuth2 client ID for Epic authentication',
    NOW(),
    'system',
    NOW(),
    'system'
),
(
    2,
    1,  -- Epic FHIR API
    'scope',
    'patient/*.read',
    'body',
    true,
    'FHIR resource scopes',
    NOW(),
    'system',
    NOW(),
    'system'
),
-- LabCorp API parameters
(
    3,
    2,  -- LabCorp API
    'X-API-Version',
    'v1',
    'header',
    true,
    'API version header',
    NOW(),
    'system',
    NOW(),
    'system'
),
(
    4,
    2,  -- LabCorp API
    'format',
    'json',
    'query',
    false,
    'Response format',
    NOW(),
    'system',
    NOW(),
    'system'
)
ON CONFLICT ("Id") DO NOTHING;

-- ============================================================================
-- 7. CREATE SAMPLE AI PROVIDERS (Optional)
-- ============================================================================

INSERT INTO "AIProviders" ("Id", "Name", "Type", "ApiEndpoint", "ApiKey", "Model", "MaxTokens", "Temperature", "IsActive", "CreatedAt", "CreatedBy", "UpdatedAt", "UpdatedBy")
VALUES 
(
    1,
    'OpenAI GPT-4',
    'LLM',
    'https://api.openai.com/v1',
    'sk-placeholder-replace-with-real-key',
    'gpt-4',
    4096,
    0.7,
    true,
    NOW(),
    'system',
    NOW(),
    'system'
),
(
    2,
    'Azure OpenAI',
    'LLM',
    'https://your-resource.openai.azure.com',
    'azure-key-placeholder',
    'gpt-4',
    4096,
    0.7,
    false,
    NOW(),
    'system',
    NOW(),
    'system'
)
ON CONFLICT ("Id") DO NOTHING;

-- ============================================================================
-- RESET SEQUENCES (PostgreSQL specific)
-- ============================================================================

SELECT setval('"Facilities_Id_seq"', (SELECT MAX("Id") FROM "Facilities"), true);
SELECT setval('"Roles_Id_seq"', (SELECT MAX("Id") FROM "Roles"), true);
SELECT setval('"Users_Id_seq"', (SELECT MAX("Id") FROM "Users"), true);
SELECT setval('"UILConnectors_Id_seq"', (SELECT MAX("Id") FROM "UILConnectors"), true);
SELECT setval('"CustomParameters_Id_seq"', (SELECT MAX("Id") FROM "CustomParameters"), true);
SELECT setval('"AIProviders_Id_seq"', (SELECT MAX("Id") FROM "AIProviders"), true);

-- ============================================================================
-- VERIFICATION QUERIES
-- ============================================================================

-- Verify admin user was created
SELECT 'Admin user created:' AS status, "Email", "FirstName", "LastName", "IsActive" 
FROM "Users" 
WHERE "Email" = 'admin@aicare.sa';

-- Verify role assignment
SELECT 'Admin role assigned:' AS status, u."Email", r."Name" AS "RoleName"
FROM "Users" u
JOIN "UserRoleAssignments" ura ON u."Id" = ura."UserId"
JOIN "Roles" r ON ura."RoleId" = r."Id"
WHERE u."Email" = 'admin@aicare.sa';

-- Verify facilities
SELECT 'Facilities created:' AS status, COUNT(*) AS count FROM "Facilities";

-- Verify UIL connectors
SELECT 'UIL Connectors created:' AS status, COUNT(*) AS count FROM "UILConnectors";

-- Verify custom parameters
SELECT 'Custom Parameters created:' AS status, COUNT(*) AS count FROM "CustomParameters";

-- ============================================================================
-- END OF SEED DATA SCRIPT
-- ============================================================================
