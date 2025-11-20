#!/bin/bash

echo "========================================="
echo "Final Comprehensive Backend Fixes"
echo "========================================="

cd /home/ubuntu/aicare-admin-portal/backend/src/AICare.Application/Services/Implementations

# Fix AIProviderService
echo "Fixing AIProviderService..."
sed -i 's/entity\.AIProviderId/entity.ProviderId/g' AIProviderService.cs
sed -i 's/_unitOfWork\.AIProviders\.Update(/_unitOfWork.AIProviders.UpdateAsync(/g' AIProviderService.cs
sed -i 's/_unitOfWork\.AIProviders\.Delete(/_unitOfWork.AIProviders.DeleteAsync(/g' AIProviderService.cs

# Fix AIQuotaService
echo "Fixing AIQuotaService..."
sed -i 's/entity\.AIQuotaId/entity.QuotaId/g' AIQuotaService.cs
sed -i 's/_unitOfWork\.AIQuotas\.Update(/_unitOfWork.AIQuotas.UpdateAsync(/g' AIQuotaService.cs
sed -i 's/_unitOfWork\.AIQuotas\.Delete(/_unitOfWork.AIQuotas.DeleteAsync(/g' AIQuotaService.cs

# Fix WorkflowService
echo "Fixing WorkflowService..."
sed -i 's/entity\.Steps/entity.Description/g' WorkflowService.cs
sed -i 's/updateDto\.Steps/updateDto.Steps/g' WorkflowService.cs
sed -i 's/_unitOfWork\.Workflows\.Update(/_unitOfWork.Workflows.UpdateAsync(/g' WorkflowService.cs
sed -i 's/_unitOfWork\.Workflows\.Delete(/_unitOfWork.Workflows.DeleteAsync(/g' WorkflowService.cs

# Fix ToolService
echo "Fixing ToolService..."
sed -i 's/entity\.FunctionSchema/entity.Config/g' ToolService.cs
sed -i 's/updateDto\.FunctionSchema/updateDto.FunctionSchema/g' ToolService.cs
sed -i 's/_unitOfWork\.Tools\.Update(/_unitOfWork.Tools.UpdateAsync(/g' ToolService.cs
sed -i 's/_unitOfWork\.Tools\.Delete(/_unitOfWork.Tools.DeleteAsync(/g' ToolService.cs

# Fix PromptService
echo "Fixing PromptService..."
sed -i 's/entity\.PromptText/entity.Content/g' PromptService.cs
sed -i 's/updateDto\.PromptText/updateDto.PromptText/g' PromptService.cs
sed -i 's/_unitOfWork\.Prompts\.Update(/_unitOfWork.Prompts.UpdateAsync(/g' PromptService.cs
sed -i 's/_unitOfWork\.Prompts\.Delete(/_unitOfWork.Prompts.DeleteAsync(/g' PromptService.cs

# Fix FieldMappingService
echo "Fixing FieldMappingService..."
sed -i 's/_unitOfWork\.FieldMappings\.Update(/_unitOfWork.FieldMappings.UpdateAsync(/g' FieldMappingService.cs
sed -i 's/_unitOfWork\.FieldMappings\.Delete(/_unitOfWork.FieldMappings.DeleteAsync(/g' FieldMappingService.cs

# Fix ApiDefinitionService
echo "Fixing ApiDefinitionService..."
sed -i 's/_unitOfWork\.ApiDefinitions\.Update(/_unitOfWork.ApiDefinitions.UpdateAsync(/g' ApiDefinitionService.cs
sed -i 's/_unitOfWork\.ApiDefinitions\.Delete(/_unitOfWork.ApiDefinitions.DeleteAsync(/g' ApiDefinitionService.cs

# Fix IntegrationProfileService
echo "Fixing IntegrationProfileService..."
sed -i 's/_unitOfWork\.IntegrationProfiles\.Update(/_unitOfWork.IntegrationProfiles.UpdateAsync(/g' IntegrationProfileService.cs
sed -i 's/_unitOfWork\.IntegrationProfiles\.Delete(/_unitOfWork.IntegrationProfiles.DeleteAsync(/g' IntegrationProfileService.cs

# Fix RoleService
echo "Fixing RoleService..."
sed -i 's/_unitOfWork\.Roles\.Update(/_unitOfWork.Roles.UpdateAsync(/g' RoleService.cs
sed -i 's/_unitOfWork\.Roles\.Delete(/_unitOfWork.Roles.DeleteAsync(/g' RoleService.cs

# Fix FacilityService
echo "Fixing FacilityService..."
sed -i 's/_unitOfWork\.Facilities\.Update(/_unitOfWork.Facilities.UpdateAsync(/g' FacilityService.cs
sed -i 's/_unitOfWork\.Facilities\.Delete(/_unitOfWork.Facilities.DeleteAsync(/g' FacilityService.cs

# Fix UserRoleAssignmentService
echo "Fixing UserRoleAssignmentService..."
sed -i 's/_unitOfWork\.UserRoleAssignments\.Update(/_unitOfWork.UserRoleAssignments.UpdateAsync(/g' UserRoleAssignmentService.cs
sed -i 's/_unitOfWork\.UserRoleAssignments\.Delete(/_unitOfWork.UserRoleAssignments.DeleteAsync(/g' UserRoleAssignmentService.cs

# Fix WorkflowAssignmentService
echo "Fixing WorkflowAssignmentService..."
sed -i 's/_unitOfWork\.WorkflowAssignments\.Update(/_unitOfWork.WorkflowAssignments.UpdateAsync(/g' WorkflowAssignmentService.cs
sed -i 's/_unitOfWork\.WorkflowAssignments\.Delete(/_unitOfWork.WorkflowAssignments.DeleteAsync(/g' WorkflowAssignmentService.cs

# Fix AuditLogService
echo "Fixing AuditLogService..."
sed -i 's/_unitOfWork\.AuditLogs\.Update(/_unitOfWork.AuditLogs.UpdateAsync(/g' AuditLogService.cs
sed -i 's/_unitOfWork\.AuditLogs\.Delete(/_unitOfWork.AuditLogs.DeleteAsync(/g' AuditLogService.cs

# Fix IntegrationLogService
echo "Fixing IntegrationLogService..."
sed -i 's/_unitOfWork\.IntegrationLogs\.Update(/_unitOfWork.IntegrationLogs.UpdateAsync(/g' IntegrationLogService.cs
sed -i 's/_unitOfWork\.IntegrationLogs\.Delete(/_unitOfWork.IntegrationLogs.DeleteAsync(/g' IntegrationLogService.cs

# Fix TokenUsageLogService
echo "Fixing TokenUsageLogService..."
sed -i 's/_unitOfWork\.TokenUsageLogs\.Update(/_unitOfWork.TokenUsageLogs.UpdateAsync(/g' TokenUsageLogService.cs
sed -i 's/_unitOfWork\.TokenUsageLogs\.Delete(/_unitOfWork.TokenUsageLogs.DeleteAsync(/g' TokenUsageLogService.cs

echo ""
echo "✅ All fixes applied!"
echo ""
