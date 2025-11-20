-- Migration: Recreate Tool, Prompt, and Workflow tables with Clean Architecture schema
-- Date: 2024-11-20
-- Description: Drops old tables and creates new ones with proper Clean Architecture structure

-- Drop existing tables (CASCADE to handle foreign keys)
DROP TABLE IF EXISTS "Tools" CASCADE;
DROP TABLE IF EXISTS "Prompts" CASCADE;
DROP TABLE IF EXISTS "Workflows" CASCADE;

-- Create Tools table
CREATE TABLE "Tools" (
    "Id" SERIAL PRIMARY KEY,
    "ExternalId" UUID NOT NULL DEFAULT gen_random_uuid(),
    "Name" VARCHAR(200) NOT NULL,
    "Description" VARCHAR(1000) NOT NULL,
    "ToolType" VARCHAR(100) NOT NULL,
    "InputSchema" JSONB NULL,
    "OutputSchema" JSONB NULL,
    "Configuration" JSONB NULL,
    "IsActive" BOOLEAN NOT NULL DEFAULT true,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreatedBy" VARCHAR(100) NOT NULL,
    "UpdatedAt" TIMESTAMP NULL,
    "UpdatedBy" VARCHAR(100) NULL,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT false
);

-- Create indexes for Tools
CREATE INDEX "IX_Tools_Name" ON "Tools" ("Name");
CREATE INDEX "IX_Tools_ToolType" ON "Tools" ("ToolType");
CREATE INDEX "IX_Tools_IsActive" ON "Tools" ("IsActive");
CREATE INDEX "IX_Tools_IsDeleted" ON "Tools" ("IsDeleted");
CREATE INDEX "IX_Tools_ExternalId" ON "Tools" ("ExternalId");

-- Create Prompts table
CREATE TABLE "Prompts" (
    "Id" SERIAL PRIMARY KEY,
    "ExternalId" UUID NOT NULL DEFAULT gen_random_uuid(),
    "Name" VARCHAR(200) NOT NULL,
    "Description" VARCHAR(1000) NOT NULL,
    "PromptText" TEXT NOT NULL,
    "Variables" JSONB NULL,
    "Metadata" JSONB NULL,
    "IsActive" BOOLEAN NOT NULL DEFAULT true,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreatedBy" VARCHAR(100) NOT NULL,
    "UpdatedAt" TIMESTAMP NULL,
    "UpdatedBy" VARCHAR(100) NULL,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT false
);

-- Create indexes for Prompts
CREATE INDEX "IX_Prompts_Name" ON "Prompts" ("Name");
CREATE INDEX "IX_Prompts_IsActive" ON "Prompts" ("IsActive");
CREATE INDEX "IX_Prompts_IsDeleted" ON "Prompts" ("IsDeleted");
CREATE INDEX "IX_Prompts_ExternalId" ON "Prompts" ("ExternalId");

-- Create Workflows table
CREATE TABLE "Workflows" (
    "Id" SERIAL PRIMARY KEY,
    "ExternalId" UUID NOT NULL DEFAULT gen_random_uuid(),
    "Name" VARCHAR(200) NOT NULL,
    "Description" VARCHAR(1000) NOT NULL,
    "Definition" JSONB NULL,
    "InputSchema" JSONB NULL,
    "OutputSchema" JSONB NULL,
    "IsActive" BOOLEAN NOT NULL DEFAULT true,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreatedBy" VARCHAR(100) NOT NULL,
    "UpdatedAt" TIMESTAMP NULL,
    "UpdatedBy" VARCHAR(100) NULL,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT false
);

-- Create indexes for Workflows
CREATE INDEX "IX_Workflows_Name" ON "Workflows" ("Name");
CREATE INDEX "IX_Workflows_IsActive" ON "Workflows" ("IsActive");
CREATE INDEX "IX_Workflows_IsDeleted" ON "Workflows" ("IsDeleted");
CREATE INDEX "IX_Workflows_ExternalId" ON "Workflows" ("ExternalId");

-- Insert seed data for testing
INSERT INTO "Tools" ("Name", "Description", "ToolType", "CreatedBy", "IsActive")
VALUES 
    ('Patient Record Lookup', 'Retrieves patient records from EHR system', 'API', 'System', true),
    ('Data Transformer', 'Converts data between formats (HL7, FHIR)', 'Function', 'System', true),
    ('Lab Results Query', 'Queries laboratory results database', 'Database', 'System', true);

INSERT INTO "Prompts" ("Name", "Description", "PromptText", "Variables", "CreatedBy", "IsActive")
VALUES 
    ('Clinical Summary', 'Generates clinical summary from encounter notes', 'Summarize the following patient encounter notes in 3 bullet points: {{patient_notes}}', '["patient_notes"]'::jsonb, 'System', true),
    ('Triage Assessment', 'Assesses patient urgency based on symptoms', 'Based on these symptoms, classify urgency as Critical/Urgent/Routine: {{symptoms}}', '["symptoms"]'::jsonb, 'System', true),
    ('Medication Review', 'Reviews medication list for interactions', 'Analyze this medication list for potential drug interactions: {{medications}}', '["medications"]'::jsonb, 'System', true);

INSERT INTO "Workflows" ("Name", "Description", "CreatedBy", "IsActive")
VALUES 
    ('Patient Intake', 'Complete patient intake workflow', 'System', true),
    ('Clinical Decision Support', 'Provides clinical decision support recommendations', 'System', true),
    ('Discharge Planning', 'Automated discharge planning workflow', 'System', true);

-- Verify tables created
SELECT 'Tools table created with ' || COUNT(*) || ' seed records' FROM "Tools";
SELECT 'Prompts table created with ' || COUNT(*) || ' seed records' FROM "Prompts";
SELECT 'Workflows table created with ' || COUNT(*) || ' seed records' FROM "Workflows";
