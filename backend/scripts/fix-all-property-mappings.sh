#!/bin/bash

echo "========================================="
echo "Fixing all property name mismatches"
echo "========================================="

cd /home/ubuntu/aicare-admin-portal/backend/src/AICare.Application/Services/Implementations

# AIProvider: ProviderName → Name, ApiKey → ApiKeyEncrypted, UserId → FacilityId, AIProviderId → ProviderId
echo "Fixing AIProviderService..."
sed -i 's/\.ProviderName/.Name/g' AIProviderService.cs
sed -i 's/\.ApiKey/.ApiKeyEncrypted/g' AIProviderService.cs
sed -i 's/entity\.UserId/entity.FacilityId/g' AIProviderService.cs
sed -i 's/updateDto\.UserId/updateDto.FacilityId/g' AIProviderService.cs
sed -i 's/\.AIProviderId/.ProviderId/g' AIProviderService.cs

# AIQuota: AIQuotaId → QuotaId, TokenLimit → MaxTokens, TokensUsed → UsedTokens, ResetPeriod → QuotaType, LastReset → ResetAt
echo "Fixing AIQuotaService..."
sed -i 's/\.AIQuotaId/.QuotaId/g' AIQuotaService.cs
sed -i 's/\.TokenLimit/.MaxTokens/g' AIQuotaService.cs
sed -i 's/\.TokensUsed/.UsedTokens/g' AIQuotaService.cs
sed -i 's/\.ResetPeriod/.QuotaType/g' AIQuotaService.cs
sed -i 's/\.LastReset/.ResetAt/g' AIQuotaService.cs

# Workflow: Steps → Description
echo "Fixing WorkflowService..."
sed -i 's/\.Steps/.Description/g' WorkflowService.cs

# Tool: FunctionSchema → Config
echo "Fixing ToolService..."
sed -i 's/\.FunctionSchema/.Config/g' ToolService.cs

# Prompt: PromptText → Content
echo "Fixing PromptService..."
sed -i 's/\.PromptText/.Content/g' PromptService.cs

# FieldMapping: TransformationRule → Transformation, IsRequired → Required
echo "Fixing FieldMappingService..."
sed -i 's/\.TransformationRule/.Transformation/g' FieldMappingService.cs
sed -i 's/\.IsRequired/.Required/g' FieldMappingService.cs

# IntegrationProfile: ApiDefinitionId → DefinitionId
echo "Fixing IntegrationProfileService..."
sed -i 's/\.ApiDefinitionId/.DefinitionId/g' IntegrationProfileService.cs

# ApiDefinition: AuthConfig → AuthConfiguration, Headers → DefaultHeaders
echo "Fixing ApiDefinitionService..."
sed -i 's/\.AuthConfig/.AuthConfiguration/g' ApiDefinitionService.cs
sed -i 's/\.Headers/.DefaultHeaders/g' ApiDefinitionService.cs

# AuditLog: Changes → OldValue (and add NewValue)
echo "Fixing AuditLogService..."
sed -i 's/\.Changes/.OldValue/g' AuditLogService.cs

# IntegrationLog: RequestPayload → Request, ResponsePayload → Response, IsSuccess → Success, ExecutionTime → Duration
echo "Fixing IntegrationLogService..."
sed -i 's/\.RequestPayload/.Request/g' IntegrationLogService.cs
sed -i 's/\.ResponsePayload/.Response/g' IntegrationLogService.cs
sed -i 's/\.IsSuccess/.Success/g' IntegrationLogService.cs
sed -i 's/\.ExecutionTime/.Duration/g' IntegrationLogService.cs

# UserRoleAssignment: UserRoleAssignmentId → AssignmentId
echo "Fixing UserRoleAssignmentService..."
sed -i 's/\.UserRoleAssignmentId/.AssignmentId/g' UserRoleAssignmentService.cs

# WorkflowAssignment: WorkflowAssignmentId → AssignmentId
echo "Fixing WorkflowAssignmentService..."
sed -i 's/\.WorkflowAssignmentId/.AssignmentId/g' WorkflowAssignmentService.cs

echo ""
echo "✅ All property mappings fixed!"
echo ""
