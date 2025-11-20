#!/bin/bash

cd /home/ubuntu/aicare-admin-portal/backend/src/AICare.Application/DTOs

# Fix AIProvider DTOs - already done but ensure consistency
find . -name "*AIProvider*.cs" -exec sed -i 's/public string? ProviderName/public string? Name/g' {} \;
find . -name "*AIProvider*.cs" -exec sed -i 's/public string? ApiKey /public string? ApiKeyEncrypted /g' {} \;
find . -name "*AIProvider*.cs" -exec sed -i 's/public Guid? UserId/public Guid? FacilityId/g' {} \;

# Fix AIQuota DTOs
find . -name "*AIQuota*.cs" -exec sed -i 's/public long? TokenLimit/public long? MaxTokens/g' {} \;
find . -name "*AIQuota*.cs" -exec sed -i 's/public long? TokensUsed/public long? UsedTokens/g' {} \;
find . -name "*AIQuota*.cs" -exec sed -i 's/public string? ResetPeriod/public string? QuotaType/g' {} \;
find . -name "*AIQuota*.cs" -exec sed -i 's/public DateTime? LastReset/public DateTime? ResetAt/g' {} \;

# Fix Tool DTOs
find . -name "*Tool*.cs" -exec sed -i 's/public string? FunctionSchema/public string? Config/g' {} \;

# Fix Workflow DTOs
find . -name "*Workflow*.cs" -exec sed -i 's/public string? Steps/public string? Description/g' {} \;

# Fix Prompt DTOs
find . -name "*Prompt*.cs" -exec sed -i 's/public string? PromptText/public string? Content/g' {} \;

# Fix Role DTOs
find . -name "*Role*.cs" -exec sed -i 's/public bool? IsActive/public bool? IsActive/g' {} \;

# Fix FieldMapping DTOs
find . -name "*FieldMapping*.cs" -exec sed -i 's/public string? TransformationRule/public string? Transformation/g' {} \;
find . -name "*FieldMapping*.cs" -exec sed -i 's/public bool? IsRequired/public bool? Required/g' {} \;

# Fix IntegrationProfile DTOs
find . -name "*IntegrationProfile*.cs" -exec sed -i 's/public Guid? ApiDefinitionId/public Guid? DefinitionId/g' {} \;

# Fix ApiDefinition DTOs
find . -name "*ApiDefinition*.cs" -exec sed -i 's/public string? AuthConfig/public string? AuthConfiguration/g' {} \;
find . -name "*ApiDefinition*.cs" -exec sed -i 's/public string? Headers/public string? DefaultHeaders/g' {} \;

# Fix AuditLog DTOs
find . -name "*AuditLog*.cs" -exec sed -i 's/public string? Changes/public string? OldValue/g' {} \;

# Fix IntegrationLog DTOs
find . -name "*IntegrationLog*.cs" -exec sed -i 's/public string? RequestPayload/public string? Request/g' {} \;
find . -name "*IntegrationLog*.cs" -exec sed -i 's/public string? ResponsePayload/public string? Response/g' {} \;
find . -name "*IntegrationLog*.cs" -exec sed -i 's/public bool? IsSuccess/public bool? Success/g' {} \;
find . -name "*IntegrationLog*.cs" -exec sed -i 's/public int? ExecutionTime/public int? Duration/g' {} \;

echo "✅ All DTO property names fixed"
