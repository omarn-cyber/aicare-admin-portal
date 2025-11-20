#!/usr/bin/env python3
"""
AI-Care Platform Core - Application Layer Code Generator

Generates DTOs, Validators, and Services for all entities based on templates.
"""

import os
from pathlib import Path
from typing import Dict, List

# Entity definitions with their properties
ENTITIES = {
    "Role": {
        "properties": [
            ("RoleId", "Guid"),
            ("Name", "string"),
            ("Description", "string?"),
            ("Permissions", "string?"),
            ("IsActive", "bool"),
            ("CreatedAt", "DateTime"),
            ("UpdatedAt", "DateTime?"),
        ],
        "required_create": ["Name"],
        "searchable": ["Name", "Description"],
        "filterable": {"IsActive": "bool"},
    },
    "UserRoleAssignment": {
        "properties": [
            ("AssignmentId", "Guid"),
            ("UserId", "Guid"),
            ("RoleId", "Guid"),
            ("AssignedAt", "DateTime"),
            ("AssignedBy", "Guid"),
        ],
        "required_create": ["UserId", "RoleId"],
        "searchable": [],
        "filterable": {},
    },
    "ApiDefinition": {
        "properties": [
            ("ApiDefinitionId", "Guid"),
            ("FacilityId", "Guid?"),
            ("Name", "string"),
            ("BaseUrl", "string"),
            ("PathTemplate", "string"),
            ("Method", "HttpMethod"),
            ("AuthType", "AuthType"),
            ("AuthConfig", "string?"),
            ("Headers", "string?"),
            ("IsActive", "bool"),
            ("CreatedAt", "DateTime"),
            ("UpdatedAt", "DateTime?"),
        ],
        "required_create": ["Name", "BaseUrl", "PathTemplate", "Method", "AuthType"],
        "searchable": ["Name", "BaseUrl", "PathTemplate"],
        "filterable": {"Method": "HttpMethod", "AuthType": "AuthType", "IsActive": "bool"},
    },
    "IntegrationProfile": {
        "properties": [
            ("ProfileId", "Guid"),
            ("FacilityId", "Guid?"),
            ("ActionType", "string"),
            ("DataType", "string"),
            ("ApiDefinitionId", "Guid"),
            ("IsActive", "bool"),
            ("CreatedAt", "DateTime"),
            ("UpdatedAt", "DateTime?"),
        ],
        "required_create": ["ActionType", "DataType", "ApiDefinitionId"],
        "searchable": ["ActionType", "DataType"],
        "filterable": {"IsActive": "bool"},
    },
    "FieldMapping": {
        "properties": [
            ("MappingId", "Guid"),
            ("ProfileId", "Guid"),
            ("SourceField", "string"),
            ("TargetField", "string"),
            ("TransformationRule", "string?"),
            ("IsRequired", "bool"),
        ],
        "required_create": ["ProfileId", "SourceField", "TargetField"],
        "searchable": ["SourceField", "TargetField"],
        "filterable": {"IsRequired": "bool"},
    },
    "Prompt": {
        "properties": [
            ("PromptId", "Guid"),
            ("FacilityId", "Guid?"),
            ("Name", "string"),
            ("Description", "string?"),
            ("PromptText", "string"),
            ("Language", "string"),
            ("Version", "string"),
            ("IsActive", "bool"),
            ("CreatedAt", "DateTime"),
            ("UpdatedAt", "DateTime?"),
        ],
        "required_create": ["Name", "PromptText", "Language"],
        "searchable": ["Name", "Description", "Language"],
        "filterable": {"Language": "string", "IsActive": "bool"},
    },
    "Tool": {
        "properties": [
            ("ToolId", "Guid"),
            ("FacilityId", "Guid?"),
            ("Name", "string"),
            ("Description", "string?"),
            ("FunctionSchema", "string"),
            ("IsActive", "bool"),
            ("CreatedAt", "DateTime"),
            ("UpdatedAt", "DateTime?"),
        ],
        "required_create": ["Name", "FunctionSchema"],
        "searchable": ["Name", "Description"],
        "filterable": {"IsActive": "bool"},
    },
    "Workflow": {
        "properties": [
            ("WorkflowId", "Guid"),
            ("FacilityId", "Guid?"),
            ("Name", "string"),
            ("Description", "string?"),
            ("Steps", "string"),
            ("IsActive", "bool"),
            ("CreatedAt", "DateTime"),
            ("UpdatedAt", "DateTime?"),
        ],
        "required_create": ["Name", "Steps"],
        "searchable": ["Name", "Description"],
        "filterable": {"IsActive": "bool"},
    },
    "WorkflowAssignment": {
        "properties": [
            ("AssignmentId", "Guid"),
            ("WorkflowId", "Guid"),
            ("UserId", "Guid?"),
            ("FacilityId", "Guid?"),
            ("IsActive", "bool"),
            ("AssignedAt", "DateTime"),
        ],
        "required_create": ["WorkflowId"],
        "searchable": [],
        "filterable": {"IsActive": "bool"},
    },
    "AuditLog": {
        "properties": [
            ("LogId", "Guid"),
            ("ActionType", "AuditActionType"),
            ("EntityType", "string"),
            ("EntityId", "Guid"),
            ("UserId", "Guid"),
            ("FacilityId", "Guid"),
            ("Changes", "string?"),
            ("Timestamp", "DateTime"),
        ],
        "required_create": ["ActionType", "EntityType", "EntityId", "UserId", "FacilityId"],
        "searchable": ["EntityType", "ActionType"],
        "filterable": {"ActionType": "AuditActionType"},
    },
    "IntegrationLog": {
        "properties": [
            ("LogId", "Guid"),
            ("ProfileId", "Guid"),
            ("ApiDefinitionId", "Guid"),
            ("RequestPayload", "string?"),
            ("ResponsePayload", "string?"),
            ("StatusCode", "int"),
            ("IsSuccess", "bool"),
            ("ErrorMessage", "string?"),
            ("ExecutionTime", "int"),
            ("Timestamp", "DateTime"),
        ],
        "required_create": ["ProfileId", "ApiDefinitionId", "StatusCode"],
        "searchable": [],
        "filterable": {"IsSuccess": "bool"},
    },
    "AIProvider": {
        "properties": [
            ("ProviderId", "Guid"),
            ("FacilityId", "Guid?"),
            ("UserId", "Guid?"),
            ("ProviderName", "string"),
            ("ApiKey", "string"),
            ("Model", "string"),
            ("Temperature", "decimal?"),
            ("MaxTokens", "int?"),
            ("IsActive", "bool"),
            ("CreatedAt", "DateTime"),
            ("UpdatedAt", "DateTime?"),
        ],
        "required_create": ["ProviderName", "ApiKey", "Model"],
        "searchable": ["ProviderName", "Model"],
        "filterable": {"IsActive": "bool"},
    },
    "AIQuota": {
        "properties": [
            ("QuotaId", "Guid"),
            ("FacilityId", "Guid?"),
            ("UserId", "Guid?"),
            ("TokenLimit", "int"),
            ("TokensUsed", "int"),
            ("ResetPeriod", "string"),
            ("LastReset", "DateTime"),
        ],
        "required_create": ["TokenLimit", "ResetPeriod"],
        "searchable": [],
        "filterable": {},
    },
    "TokenUsageLog": {
        "properties": [
            ("LogId", "Guid"),
            ("UserId", "Guid"),
            ("FacilityId", "Guid"),
            ("ProviderId", "Guid"),
            ("PromptTokens", "int"),
            ("CompletionTokens", "int"),
            ("TotalTokens", "int"),
            ("Cost", "decimal?"),
            ("Timestamp", "DateTime"),
        ],
        "required_create": ["UserId", "FacilityId", "ProviderId", "PromptTokens", "CompletionTokens", "TotalTokens"],
        "searchable": [],
        "filterable": {},
    },
}


def generate_dto(entity_name: str, entity_def: Dict) -> str:
    """Generate response DTO"""
    properties = "\n    ".join([f"public {prop_type} {prop_name} {{ get; set; }}" for prop_name, prop_type in entity_def["properties"]])
    
    return f"""namespace AICare.Application.DTOs.{entity_name}s;

/// <summary>
/// {entity_name} response DTO
/// </summary>
public class {entity_name}Dto
{{
    {properties}
}}
"""


def generate_create_dto(entity_name: str, entity_def: Dict) -> str:
    """Generate create DTO"""
    # Exclude ID, CreatedAt, UpdatedAt
    excluded = [f"{entity_name}Id", "CreatedAt", "UpdatedAt"]
    properties = "\n    ".join([
        f"public {prop_type} {prop_name} {{ get; set; }}" + (" = string.Empty;" if prop_type == "string" and prop_name in entity_def["required_create"] else ";")
        for prop_name, prop_type in entity_def["properties"]
        if prop_name not in excluded
    ])
    
    return f"""namespace AICare.Application.DTOs.{entity_name}s;

/// <summary>
/// DTO for creating a new {entity_name.lower()}
/// </summary>
public class Create{entity_name}Dto
{{
    {properties}
}}
"""


def generate_update_dto(entity_name: str, entity_def: Dict) -> str:
    """Generate update DTO"""
    # Exclude ID, CreatedAt, UpdatedAt, make all nullable
    excluded = [f"{entity_name}Id", "CreatedAt", "UpdatedAt"]
    properties = "\n    ".join([
        f"public {prop_type}? {prop_name} {{ get; set; }}" if not prop_type.endswith("?") else f"public {prop_type} {prop_name} {{ get; set; }}"
        for prop_name, prop_type in entity_def["properties"]
        if prop_name not in excluded
    ])
    
    return f"""namespace AICare.Application.DTOs.{entity_name}s;

/// <summary>
/// DTO for updating an existing {entity_name.lower()}
/// </summary>
public class Update{entity_name}Dto
{{
    {properties}
}}
"""


def generate_create_validator(entity_name: str, entity_def: Dict) -> str:
    """Generate FluentValidation validator for create DTO"""
    validations = []
    
    for prop_name, prop_type in entity_def["properties"]:
        if prop_name in entity_def["required_create"]:
            if prop_type == "string":
                validations.append(f"""
        RuleFor(x => x.{prop_name})
            .NotEmpty().WithMessage("{prop_name} is required")
            .MaximumLength(200).WithMessage("{prop_name} must not exceed 200 characters");""")
            elif prop_type == "Guid":
                validations.append(f"""
        RuleFor(x => x.{prop_name})
            .NotEmpty().WithMessage("{prop_name} is required");""")
    
    validation_rules = "".join(validations)
    
    return f"""using AICare.Application.DTOs.{entity_name}s;
using FluentValidation;

namespace AICare.Application.Validators.{entity_name}s;

public class Create{entity_name}DtoValidator : AbstractValidator<Create{entity_name}Dto>
{{
    public Create{entity_name}DtoValidator()
    {{{validation_rules}
    }}
}}
"""


def generate_update_validator(entity_name: str, entity_def: Dict) -> str:
    """Generate FluentValidation validator for update DTO"""
    validations = []
    
    for prop_name, prop_type in entity_def["properties"]:
        if prop_name in entity_def["required_create"]:
            if prop_type == "string":
                validations.append(f"""
        RuleFor(x => x.{prop_name})
            .NotEmpty().WithMessage("{prop_name} is required")
            .MaximumLength(200).WithMessage("{prop_name} must not exceed 200 characters")
            .When(x => x.{prop_name} != null);""")
    
    validation_rules = "".join(validations)
    
    return f"""using AICare.Application.DTOs.{entity_name}s;
using FluentValidation;

namespace AICare.Application.Validators.{entity_name}s;

public class Update{entity_name}DtoValidator : AbstractValidator<Update{entity_name}Dto>
{{
    public Update{entity_name}DtoValidator()
    {{{validation_rules}
    }}
}}
"""


def generate_service_interface(entity_name: str) -> str:
    """Generate service interface"""
    id_prop = f"{entity_name}Id"
    
    return f"""using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.{entity_name}s;

namespace AICare.Application.Services.Interfaces;

public interface I{entity_name}Service
{{
    Task<{entity_name}Dto?> GetByIdAsync(Guid {id_prop.lower()}, CancellationToken cancellationToken = default);
    Task<PaginatedResponse<{entity_name}Dto>> GetAllAsync(int page, int pageSize, string? search = null, CancellationToken cancellationToken = default);
    Task<{entity_name}Dto> CreateAsync(Create{entity_name}Dto createDto, CancellationToken cancellationToken = default);
    Task<{entity_name}Dto?> UpdateAsync(Guid {id_prop.lower()}, Update{entity_name}Dto updateDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid {id_prop.lower()}, CancellationToken cancellationToken = default);
}}
"""


def generate_service_implementation(entity_name: str, entity_def: Dict) -> str:
    """Generate service implementation"""
    id_prop = f"{entity_name}Id"
    repo_name = f"{entity_name}s"
    
    # Generate search filter logic
    search_conditions = " || ".join([
        f'f.{field}.Contains(search, StringComparison.OrdinalIgnoreCase)' if "?" not in dict(entity_def["properties"])[field]
        else f'(f.{field} != null && f.{field}.Contains(search, StringComparison.OrdinalIgnoreCase))'
        for field in entity_def["searchable"]
    ])
    
    search_filter = f"""
        if (!string.IsNullOrWhiteSpace(search))
        {{
            items = items.Where(f => {search_conditions});
        }}""" if search_conditions else ""
    
    # Generate update logic
    update_statements = "\n        ".join([
        f"if (updateDto.{prop_name} != null)\n            entity.{prop_name} = updateDto.{prop_name};" if prop_type.endswith("?") or prop_name in entity_def["required_create"]
        else f"if (updateDto.{prop_name}.HasValue)\n            entity.{prop_name} = updateDto.{prop_name}.Value;"
        for prop_name, prop_type in entity_def["properties"]
        if prop_name not in [id_prop, "CreatedAt", "UpdatedAt"]
    ])
    
    return f"""using AutoMapper;
using AICare.Application.DTOs.Common;
using AICare.Application.DTOs.{entity_name}s;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;

namespace AICare.Application.Services.Implementations;

public class {entity_name}Service : I{entity_name}Service
{{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public {entity_name}Service(IUnitOfWork unitOfWork, IMapper mapper)
    {{
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }}

    public async Task<{entity_name}Dto?> GetByIdAsync(Guid {id_prop.lower()}, CancellationToken cancellationToken = default)
    {{
        var entity = await _unitOfWork.{repo_name}.GetByExternalIdAsync({id_prop.lower()}, cancellationToken);
        return entity == null ? null : _mapper.Map<{entity_name}Dto>(entity);
    }}

    public async Task<PaginatedResponse<{entity_name}Dto>> GetAllAsync(
        int page,
        int pageSize,
        string? search = null,
        CancellationToken cancellationToken = default)
    {{
        var items = await _unitOfWork.{repo_name}.GetAllAsync(cancellationToken);
{search_filter}

        var totalCount = items.Count();
        var paginatedItems = items
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<{entity_name}Dto>>(paginatedItems);

        return new PaginatedResponse<{entity_name}Dto>
        {{
            Data = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        }};
    }}

    public async Task<{entity_name}Dto> CreateAsync(Create{entity_name}Dto createDto, CancellationToken cancellationToken = default)
    {{
        var entity = _mapper.Map<{entity_name}>(createDto);
        entity.{id_prop} = Guid.NewGuid();

        await _unitOfWork.{repo_name}.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<{entity_name}Dto>(entity);
    }}

    public async Task<{entity_name}Dto?> UpdateAsync(Guid {id_prop.lower()}, Update{entity_name}Dto updateDto, CancellationToken cancellationToken = default)
    {{
        var entity = await _unitOfWork.{repo_name}.GetByExternalIdAsync({id_prop.lower()}, cancellationToken);
        if (entity == null)
            return null;

        {update_statements}

        _unitOfWork.{repo_name}.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<{entity_name}Dto>(entity);
    }}

    public async Task<bool> DeleteAsync(Guid {id_prop.lower()}, CancellationToken cancellationToken = default)
    {{
        var entity = await _unitOfWork.{repo_name}.GetByExternalIdAsync({id_prop.lower()}, cancellationToken);
        if (entity == null)
            return false;

        _unitOfWork.{repo_name}.Delete(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }}
}}
"""


def main():
    """Generate all Application layer files"""
    base_path = Path(__file__).parent.parent / "src" / "AICare.Application"
    
    print("🚀 AI-Care Platform Core - Application Layer Generator")
    print("=" * 60)
    
    for entity_name, entity_def in ENTITIES.items():
        print(f"\n📦 Generating {entity_name}...")
        
        # Create directories
        dto_dir = base_path / "DTOs" / f"{entity_name}s"
        validator_dir = base_path / "Validators" / f"{entity_name}s"
        dto_dir.mkdir(parents=True, exist_ok=True)
        validator_dir.mkdir(parents=True, exist_ok=True)
        
        # Generate DTOs
        (dto_dir / f"{entity_name}Dto.cs").write_text(generate_dto(entity_name, entity_def))
        (dto_dir / f"Create{entity_name}Dto.cs").write_text(generate_create_dto(entity_name, entity_def))
        (dto_dir / f"Update{entity_name}Dto.cs").write_text(generate_update_dto(entity_name, entity_def))
        print(f"  ✅ DTOs created")
        
        # Generate Validators
        (validator_dir / f"Create{entity_name}DtoValidator.cs").write_text(generate_create_validator(entity_name, entity_def))
        (validator_dir / f"Update{entity_name}DtoValidator.cs").write_text(generate_update_validator(entity_name, entity_def))
        print(f"  ✅ Validators created")
        
        # Generate Service Interface
        service_interface_path = base_path / "Services" / "Interfaces" / f"I{entity_name}Service.cs"
        service_interface_path.write_text(generate_service_interface(entity_name))
        print(f"  ✅ Service interface created")
        
        # Generate Service Implementation
        service_impl_path = base_path / "Services" / "Implementations" / f"{entity_name}Service.cs"
        service_impl_path.write_text(generate_service_implementation(entity_name, entity_def))
        print(f"  ✅ Service implementation created")
    
    print("\n" + "=" * 60)
    print("✨ Application Layer generation complete!")
    print(f"📊 Generated {len(ENTITIES)} entities × 8 files = {len(ENTITIES) * 8} files")
    print("\nNext steps:")
    print("1. Create AutoMapper profiles")
    print("2. Configure dependency injection")
    print("3. Build and test compilation")


if __name__ == "__main__":
    main()
