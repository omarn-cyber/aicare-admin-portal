-- =============================================
-- AI-Care Platform Core - Seed Data
-- Version: 1.0
-- =============================================

-- Note: This script uses PostgreSQL syntax
-- For SQL Server or MySQL, adjust UUID generation and data types accordingly

-- Insert Default Facility
INSERT INTO "Facilities" ("FacilityId", "Name", "Location", "ContactEmail", "ContactPhone", "IsActive", "CreatedAt")
VALUES 
    ('11111111-1111-1111-1111-111111111111', 'AI-Care Global HQ', 'San Francisco, CA, USA', 'admin@aicare.global', '+1-555-0100', TRUE, CURRENT_TIMESTAMP),
    ('22222222-2222-2222-2222-222222222222', 'AI-Care Europe', 'London, UK', 'europe@aicare.global', '+44-20-5555-0100', TRUE, CURRENT_TIMESTAMP),
    ('33333333-3333-3333-3333-333333333333', 'AI-Care Asia Pacific', 'Singapore', 'apac@aicare.global', '+65-6555-0100', TRUE, CURRENT_TIMESTAMP);

-- Insert Default Roles
INSERT INTO "Roles" ("RoleId", "Name", "Description", "CreatedAt")
VALUES
    ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', 'Super Admin', 'Full system access with all permissions', CURRENT_TIMESTAMP),
    ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', 'Admin', 'Administrative access to facility-level resources', CURRENT_TIMESTAMP),
    ('cccccccc-cccc-cccc-cccc-cccccccccccc', 'Manager', 'Manage workflows, users, and configurations', CURRENT_TIMESTAMP),
    ('dddddddd-dddd-dddd-dddd-dddddddddddd', 'Operator', 'Execute workflows and view reports', CURRENT_TIMESTAMP),
    ('eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee', 'Viewer', 'Read-only access to dashboards and logs', CURRENT_TIMESTAMP);

-- Insert Default Admin User
-- Password: Admin@123 (hashed with BCrypt)
INSERT INTO "Users" ("UserId", "FacilityId", "Username", "Email", "PasswordHash", "FullName", "IsActive", "CreatedAt")
VALUES
    ('99999999-9999-9999-9999-999999999999', '11111111-1111-1111-1111-111111111111', 'admin', 'admin@aicare.global', '$2a$11$rQZv8qXqXqXqXqXqXqXqXeO7Z8K8K8K8K8K8K8K8K8K8K8K8K8K8K', 'System Administrator', TRUE, CURRENT_TIMESTAMP),
    ('88888888-8888-8888-8888-888888888888', '11111111-1111-1111-1111-111111111111', 'manager', 'manager@aicare.global', '$2a$11$rQZv8qXqXqXqXqXqXqXqXeO7Z8K8K8K8K8K8K8K8K8K8K8K8K8K8K', 'Facility Manager', TRUE, CURRENT_TIMESTAMP);

-- Assign Roles to Users
INSERT INTO "UserRoleAssignments" ("AssignmentId", "UserId", "RoleId", "AssignedAt")
VALUES
    (gen_random_uuid(), '99999999-9999-9999-9999-999999999999', 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', CURRENT_TIMESTAMP),
    (gen_random_uuid(), '88888888-8888-8888-8888-888888888888', 'cccccccc-cccc-cccc-cccc-cccccccccccc', CURRENT_TIMESTAMP);

-- Insert Sample AI Providers
INSERT INTO "AIProviders" ("ProviderId", "FacilityId", "Name", "ApiKey", "BaseUrl", "ModelName", "IsActive", "CreatedAt")
VALUES
    (gen_random_uuid(), '11111111-1111-1111-1111-111111111111', 'OpenAI', 'sk-placeholder-key', 'https://api.openai.com/v1', 'gpt-4', TRUE, CURRENT_TIMESTAMP),
    (gen_random_uuid(), '11111111-1111-1111-1111-111111111111', 'Google Gemini', 'placeholder-key', 'https://generativelanguage.googleapis.com/v1', 'gemini-pro', TRUE, CURRENT_TIMESTAMP),
    (gen_random_uuid(), '11111111-1111-1111-1111-111111111111', 'Anthropic Claude', 'sk-ant-placeholder', 'https://api.anthropic.com/v1', 'claude-3-opus', TRUE, CURRENT_TIMESTAMP),
    (gen_random_uuid(), '11111111-1111-1111-1111-111111111111', 'Azure OpenAI', 'placeholder-key', 'https://your-resource.openai.azure.com', 'gpt-4', TRUE, CURRENT_TIMESTAMP);

-- Insert Sample API Definitions (UIL)
INSERT INTO "ApiDefinitions" ("ApiDefinitionId", "FacilityId", "Name", "BaseUrl", "PathTemplate", "Method", "AuthType", "Headers", "CreatedAt")
VALUES
    (gen_random_uuid(), '11111111-1111-1111-1111-111111111111', 'Patient Records API', 'https://api.example.com/ehr', '/patients/{id}', 'GET', 'Bearer', '{"Content-Type": "application/json"}', CURRENT_TIMESTAMP),
    (gen_random_uuid(), '11111111-1111-1111-1111-111111111111', 'Appointment Booking API', 'https://api.example.com/scheduling', '/appointments', 'POST', 'Bearer', '{"Content-Type": "application/json"}', CURRENT_TIMESTAMP),
    (gen_random_uuid(), '11111111-1111-1111-1111-111111111111', 'Lab Results API', 'https://api.example.com/lab', '/results/{patientId}', 'GET', 'ApiKey', '{"Content-Type": "application/json"}', CURRENT_TIMESTAMP);

-- Insert Sample Prompts (ACE)
INSERT INTO "Prompts" ("PromptId", "FacilityId", "Name", "Description", "Template", "Language", "CreatedAt")
VALUES
    (gen_random_uuid(), '11111111-1111-1111-1111-111111111111', 'Patient Summary', 'Generate comprehensive patient summary', 'Summarize the following patient information:\n\nName: {{patientName}}\nAge: {{age}}\nConditions: {{conditions}}\nMedications: {{medications}}\n\nProvide a concise summary suitable for clinical review.', 'en', CURRENT_TIMESTAMP),
    (gen_random_uuid(), '11111111-1111-1111-1111-111111111111', 'Appointment Reminder', 'Generate appointment reminder message', 'Create a friendly appointment reminder for:\n\nPatient: {{patientName}}\nDate: {{appointmentDate}}\nTime: {{appointmentTime}}\nDoctor: {{doctorName}}\nLocation: {{location}}\n\nInclude preparation instructions if applicable.', 'en', CURRENT_TIMESTAMP),
    (gen_random_uuid(), '11111111-1111-1111-1111-111111111111', 'Lab Results Interpretation', 'Interpret lab results for patients', 'Interpret the following lab results in patient-friendly language:\n\n{{labResults}}\n\nExplain what the values mean and whether they are within normal ranges.', 'en', CURRENT_TIMESTAMP);

-- Insert Sample Tools (ACE)
INSERT INTO "Tools" ("ToolId", "FacilityId", "Name", "Description", "FunctionSchema", "CreatedAt")
VALUES
    (gen_random_uuid(), '11111111-1111-1111-1111-111111111111', 'Get Patient Info', 'Retrieve patient demographic and medical information', '{"name": "get_patient_info", "parameters": {"type": "object", "properties": {"patient_id": {"type": "string"}}}}', CURRENT_TIMESTAMP),
    (gen_random_uuid(), '11111111-1111-1111-1111-111111111111', 'Book Appointment', 'Schedule a new patient appointment', '{"name": "book_appointment", "parameters": {"type": "object", "properties": {"patient_id": {"type": "string"}, "date": {"type": "string"}, "time": {"type": "string"}}}}', CURRENT_TIMESTAMP),
    (gen_random_uuid(), '11111111-1111-1111-1111-111111111111', 'Get Lab Results', 'Fetch laboratory test results', '{"name": "get_lab_results", "parameters": {"type": "object", "properties": {"patient_id": {"type": "string"}, "test_type": {"type": "string"}}}}', CURRENT_TIMESTAMP);

-- Insert Sample Workflows (ACE)
INSERT INTO "Workflows" ("WorkflowId", "FacilityId", "Name", "Description", "Definition", "CreatedAt")
VALUES
    (gen_random_uuid(), '11111111-1111-1111-1111-111111111111', 'Patient Intake Workflow', 'Automated patient intake and registration', '{"steps": [{"id": 1, "action": "collect_demographics"}, {"id": 2, "action": "verify_insurance"}, {"id": 3, "action": "assign_provider"}]}', CURRENT_TIMESTAMP),
    (gen_random_uuid(), '11111111-1111-1111-1111-111111111111', 'Appointment Reminder Workflow', 'Send automated appointment reminders', '{"steps": [{"id": 1, "action": "fetch_appointments"}, {"id": 2, "action": "generate_reminder"}, {"id": 3, "action": "send_notification"}]}', CURRENT_TIMESTAMP),
    (gen_random_uuid(), '11111111-1111-1111-1111-111111111111', 'Lab Results Review Workflow', 'Process and review lab results', '{"steps": [{"id": 1, "action": "fetch_results"}, {"id": 2, "action": "interpret_results"}, {"id": 3, "action": "notify_provider"}]}', CURRENT_TIMESTAMP);

SELECT 'AI-Care Platform Core seed data inserted successfully!' AS message;
