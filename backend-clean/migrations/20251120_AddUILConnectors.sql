-- Migration: Add UILConnectors table for Universal Integration Layer
-- Date: 2025-11-20
-- Description: Creates UILConnectors table with all mandatory fields for enterprise API governance

-- Drop table if exists (for clean migration)
DROP TABLE IF EXISTS "UILConnectors" CASCADE;

-- Create UILConnectors table
CREATE TABLE "UILConnectors" (
    "Id" SERIAL PRIMARY KEY,
    "ExternalId" UUID NOT NULL DEFAULT gen_random_uuid(),
    "Name" VARCHAR(200) NOT NULL,
    "ApiType" VARCHAR(50) NOT NULL,
    "BaseUrl" VARCHAR(500) NOT NULL,
    "Description" VARCHAR(1000),
    "Provider" VARCHAR(200),
    
    -- Authentication
    "AuthType" VARCHAR(50) NOT NULL,
    "EncryptedCredentials" TEXT,
    "TokenRefreshLogic" TEXT,
    
    -- Technical Specifications
    "Endpoints" JSONB NOT NULL DEFAULT '[]'::jsonb,
    "DefaultContentType" VARCHAR(100) DEFAULT 'application/json',
    
    -- Operational Settings
    "RateLimitPerHour" INTEGER NOT NULL DEFAULT 1000,
    "TimeoutSeconds" INTEGER NOT NULL DEFAULT 30,
    "MaxRetries" INTEGER NOT NULL DEFAULT 3,
    "RetryBackoffStrategy" VARCHAR(50) DEFAULT 'Exponential',
    "CircuitBreakerEnabled" BOOLEAN DEFAULT TRUE,
    
    -- Compliance
    "DataClassification" VARCHAR(50) NOT NULL DEFAULT 'Public',
    "AuditLoggingEnabled" BOOLEAN DEFAULT TRUE,
    "TLSVersion" VARCHAR(20) DEFAULT 'TLS 1.2',
    "ComplianceTags" JSONB DEFAULT '[]'::jsonb,
    
    -- AI-Assisted Documentation
    "DocumentationSource" VARCHAR(50) DEFAULT 'Manual',
    "OriginalSpecificationFile" VARCHAR(500),
    "AIConversationHistory" JSONB DEFAULT '[]'::jsonb,
    "CompletenessPercentage" INTEGER DEFAULT 0,
    "MissingFields" JSONB DEFAULT '[]'::jsonb,
    "AISuggestions" JSONB DEFAULT '[]'::jsonb,
    
    -- Testing & Validation
    "ConnectionTestPassed" BOOLEAN DEFAULT FALSE,
    "LastTestedAt" TIMESTAMP,
    "SampleRequest" TEXT,
    "SampleResponse" TEXT,
    "TestErrorMessage" TEXT,
    
    -- Lifecycle
    "Status" VARCHAR(50) NOT NULL DEFAULT 'Draft',
    "IsActive" BOOLEAN DEFAULT FALSE,
    "IsDeleted" BOOLEAN DEFAULT FALSE,
    
    -- Audit
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMP,
    "CreatedBy" VARCHAR(100) NOT NULL,
    "UpdatedBy" VARCHAR(100)
);

-- Create indexes
CREATE UNIQUE INDEX "IX_UILConnectors_ExternalId" ON "UILConnectors" ("ExternalId");
CREATE INDEX "IX_UILConnectors_Name" ON "UILConnectors" ("Name");
CREATE INDEX "IX_UILConnectors_ApiType" ON "UILConnectors" ("ApiType");
CREATE INDEX "IX_UILConnectors_Provider" ON "UILConnectors" ("Provider");
CREATE INDEX "IX_UILConnectors_Status" ON "UILConnectors" ("Status");
CREATE INDEX "IX_UILConnectors_IsActive" ON "UILConnectors" ("IsActive");

-- Insert seed data for demonstration
INSERT INTO "UILConnectors" (
    "Name",
    "ApiType",
    "BaseUrl",
    "Description",
    "Provider",
    "AuthType",
    "DataClassification",
    "Status",
    "IsActive",
    "CreatedBy",
    "CompletenessPercentage"
) VALUES
(
    'Epic FHIR API',
    'FHIR',
    'https://fhir.epic.com/interconnect-fhir-oauth/api/FHIR/R4',
    'Epic EHR FHIR R4 API for patient data access',
    'Epic Systems',
    'OAuth2',
    'PHI',
    'Draft',
    FALSE,
    'system',
    60
),
(
    'LabCorp Test Results API',
    'REST',
    'https://api.labcorp.com/v1',
    'LabCorp laboratory test results API',
    'LabCorp',
    'APIKey',
    'PHI',
    'Draft',
    FALSE,
    'system',
    45
),
(
    'Pharmacy Benefit Manager API',
    'REST',
    'https://api.pbm.example.com/v2',
    'Pharmacy benefit management and prescription verification',
    'PBM Solutions',
    'OAuth2',
    'PHI',
    'Draft',
    FALSE,
    'system',
    30
);

-- Verification query
SELECT 
    "Id",
    "Name",
    "ApiType",
    "Provider",
    "Status",
    "CompletenessPercentage",
    "IsActive"
FROM "UILConnectors"
ORDER BY "Id";
