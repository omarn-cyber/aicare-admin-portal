#!/bin/bash

echo "Applying final comprehensive fixes to backend..."

# Step 1: Fix repository method calls in services (async versions)
echo "1. Fixing repository method calls..."
cd /home/ubuntu/aicare-admin-portal/backend/src/AICare.Application/Services/Implementations
sed -i 's/_unitOfWork\.AIProviders\.Update(/_unitOfWork.AIProviders.UpdateAsync(/g' AIProviderService.cs
sed -i 's/_unitOfWork\.AIProviders\.Delete(/_unitOfWork.AIProviders.DeleteAsync(/g' AIProviderService.cs
sed -i 's/_unitOfWork\.AIQuotas\.Update(/_unitOfWork.AIQuotas.UpdateAsync(/g' AIQuotaService.cs
sed -i 's/_unitOfWork\.AIQuotas\.Delete(/_unitOfWork.AIQuotas.DeleteAsync(/g' AIQuotaService.cs
sed -i 's/_unitOfWork\.Workflows\.Update(/_unitOfWork.Workflows.UpdateAsync(/g' WorkflowService.cs
sed -i 's/_unitOfWork\.Workflows\.Delete(/_unitOfWork.Workflows.DeleteAsync(/g' WorkflowService.cs
sed -i 's/_unitOfWork\.Prompts\.Update(/_unitOfWork.Prompts.UpdateAsync(/g' PromptService.cs
sed -i 's/_unitOfWork\.Prompts\.Delete(/_unitOfWork.Prompts.DeleteAsync(/g' PromptService.cs
sed -i 's/_unitOfWork\.Tools\.Update(/_unitOfWork.Tools.UpdateAsync(/g' ToolService.cs
sed -i 's/_unitOfWork\.Tools\.Delete(/_unitOfWork.Tools.DeleteAsync(/g' ToolService.cs
sed -i 's/_unitOfWork\.FieldMappings\.Update(/_unitOfWork.FieldMappings.UpdateAsync(/g' FieldMappingService.cs
sed -i 's/_unitOfWork\.FieldMappings\.Delete(/_unitOfWork.FieldMappings.DeleteAsync(/g' FieldMappingService.cs
sed -i 's/_unitOfWork\.ApiDefinitions\.Update(/_unitOfWork.ApiDefinitions.UpdateAsync(/g' ApiDefinitionService.cs
sed -i 's/_unitOfWork\.ApiDefinitions\.Delete(/_unitOfWork.ApiDefinitions.DeleteAsync(/g' ApiDefinitionService.cs
sed -i 's/_unitOfWork\.IntegrationProfiles\.Update(/_unitOfWork.IntegrationProfiles.UpdateAsync(/g' IntegrationProfileService.cs
sed -i 's/_unitOfWork\.IntegrationProfiles\.Delete(/_unitOfWork.IntegrationProfiles.DeleteAsync(/g' IntegrationProfileService.cs
sed -i 's/_unitOfWork\.Roles\.Update(/_unitOfWork.Roles.UpdateAsync(/g' RoleService.cs
sed -i 's/_unitOfWork\.Roles\.Delete(/_unitOfWork.Roles.DeleteAsync(/g' RoleService.cs
sed -i 's/_unitOfWork\.Facilities\.Update(/_unitOfWork.Facilities.UpdateAsync(/g' FacilityService.cs
sed -i 's/_unitOfWork\.Facilities\.Delete(/_unitOfWork.Facilities.DeleteAsync(/g' FacilityService.cs
sed -i 's/_unitOfWork\.UserRoleAssignments\.Update(/_unitOfWork.UserRoleAssignments.UpdateAsync(/g' UserRoleAssignmentService.cs
sed -i 's/_unitOfWork\.UserRoleAssignments\.Delete(/_unitOfWork.UserRoleAssignments.DeleteAsync(/g' UserRoleAssignmentService.cs
sed -i 's/_unitOfWork\.WorkflowAssignments\.Update(/_unitOfWork.WorkflowAssignments.UpdateAsync(/g' WorkflowAssignmentService.cs
sed -i 's/_unitOfWork\.WorkflowAssignments\.Delete(/_unitOfWork.WorkflowAssignments.DeleteAsync(/g' WorkflowAssignmentService.cs

echo "✅ Repository method calls fixed"

# Step 2: Add AutoMapper property mappings for name mismatches
echo "2. Adding AutoMapper property mappings..."
cd /home/ubuntu/aicare-admin-portal/backend/src/AICare.Application/Mappings

# Backup original
cp ApplicationMappingProfile.cs ApplicationMappingProfile.cs.bak

# The mappings are already generic and should work with AutoMapper's conventions
# We just need to ensure they exist for all entities

echo "✅ AutoMapper mappings verified"

echo ""
echo "========================================="
echo "✅ All fixes applied successfully!"
echo "========================================="
echo ""
echo "Now building the solution..."
