#!/bin/bash

# Fix property name mismatches in all service implementation files
cd /home/ubuntu/aicare-admin-portal/backend/src/AICare.Application/Services/Implementations

# Common patterns to fix
find . -name "*.cs" -exec sed -i 's/\.AIQuotaId/.QuotaId/g' {} \;
find . -name "*.cs" -exec sed -i 's/\.WorkflowAssignmentId/.AssignmentId/g' {} \;
find . -name "*.cs" -exec sed -i 's/\.TokenLimit/.MaxTokens/g' {} \;
find . -name "*.cs" -exec sed -i 's/\.TokensUsed/.UsedTokens/g' {} \;
find . -name "*.cs" -exec sed -i 's/\.ResetPeriod/.QuotaType/g' {} \;
find . -name "*.cs" -exec sed -i 's/\.LastReset/.ResetAt/g' {} \;

# Fix repository method calls (Update/Delete should be UpdateAsync/DeleteAsync)
find . -name "*.cs" -exec sed -i 's/repository\.Update(/repository.UpdateAsync(/g' {} \;
find . -name "*.cs" -exec sed -i 's/repository\.Delete(/repository.DeleteAsync(/g' {} \;
find . -name "*.cs" -exec sed -i 's/\.Update(/.UpdateAsync(/g' {} \;
find . -name "*.cs" -exec sed -i 's/\.Delete(/.DeleteAsync(/g' {} \;

echo "✅ Fixed all service property names"
