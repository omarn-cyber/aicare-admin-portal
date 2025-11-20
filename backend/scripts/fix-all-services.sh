#!/bin/bash

cd /home/ubuntu/aicare-admin-portal/backend/src/AICare.Application/Services/Implementations

# Fix property names
find . -name "*.cs" -exec sed -i 's/\.AIQuotaId/.QuotaId/g' {} \;
find . -name "*.cs" -exec sed -i 's/\.WorkflowAssignmentId/.AssignmentId/g' {} \;
find . -name "*.cs" -exec sed -i 's/\.UserRoleAssignmentId/.AssignmentId/g' {} \;
find . -name "*.cs" -exec sed -i 's/\.TokenLimit/.MaxTokens/g' {} \;
find . -name "*.cs" -exec sed -i 's/\.TokensUsed/.UsedTokens/g' {} \;
find . -name "*.cs" -exec sed -i 's/\.ResetPeriod/.QuotaType/g' {} \;
find . -name "*.cs" -exec sed -i 's/\.LastReset/.ResetAt/g' {} \;
find . -name "*.cs" -exec sed -i 's/repository\.Update(/repository.UpdateAsync(/g' {} \;
find . -name "*.cs" -exec sed -i 's/repository\.Delete(/repository.DeleteAsync(/g' {} \;
find . -name "*.cs" -exec sed -i 's/\.Update(/.UpdateAsync(/g' {} \;
find . -name "*.cs" -exec sed -i 's/\.Delete(/.DeleteAsync(/g' {} \;

# AIProviderService specific fixes
sed -i 's/\.ProviderName/.Name/g' AIProviderService.cs
sed -i 's/\.ApiKey/.ApiKeyEncrypted/g' AIProviderService.cs
sed -i 's/\.UserId/.FacilityId/g' AIProviderService.cs
sed -i 's/\.AIProviderId/.ProviderId/g' AIProviderService.cs
sed -i '87s/updateDto\.Temperature;$/updateDto.Temperature.Value;/' AIProviderService.cs
sed -i '89s/updateDto\.MaxTokens;$/updateDto.MaxTokens.Value;/' AIProviderService.cs

# WorkflowService specific fixes
sed -i 's/\.Steps/.Description/g' WorkflowService.cs

# ToolService specific fixes
sed -i 's/\.FunctionSchema/.Config/g' ToolService.cs

# FieldMappingService specific fixes
sed -i '77s/updateDto\.IsRequired;$/updateDto.IsRequired.Value;/' FieldMappingService.cs

# TokenUsageLogService specific fixes (lines 73-83)
sed -i '73s/updateDto\.UserId;$/updateDto.UserId.Value;/' TokenUsageLogService.cs
sed -i '75s/updateDto\.FacilityId;$/updateDto.FacilityId.Value;/' TokenUsageLogService.cs
sed -i '77s/updateDto\.ProviderId;$/updateDto.ProviderId.Value;/' TokenUsageLogService.cs
sed -i '79s/updateDto\.PromptTokens;$/updateDto.PromptTokens.Value;/' TokenUsageLogService.cs
sed -i '81s/updateDto\.CompletionTokens;$/updateDto.CompletionTokens.Value;/' TokenUsageLogService.cs
sed -i '83s/updateDto\.TotalCost;$/updateDto.TotalCost.Value;/' TokenUsageLogService.cs

# UserRoleAssignmentService specific fixes
sed -i '73s/updateDto\.UserId;$/updateDto.UserId.Value;/' UserRoleAssignmentService.cs
sed -i '75s/updateDto\.RoleId;$/updateDto.RoleId.Value;/' UserRoleAssignmentService.cs

# WorkflowAssignmentService specific fixes
sed -i '73s/updateDto\.FacilityId;$/updateDto.FacilityId.Value;/' WorkflowAssignmentService.cs

echo "✅ All service fixes applied"
