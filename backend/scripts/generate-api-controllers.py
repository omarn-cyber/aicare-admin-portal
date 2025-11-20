#!/usr/bin/env python3
"""
AI-Care Platform Core - API Controller Generator

Generates ASP.NET Core Web API controllers for all entities.
"""

from pathlib import Path

ENTITIES = [
    ("User", "Users", "UserId"),
    ("Facility", "Facilities", "FacilityId"),
    ("Role", "Roles", "RoleId"),
    ("UserRoleAssignment", "UserRoleAssignments", "AssignmentId"),
    ("ApiDefinition", "ApiDefinitions", "ApiDefinitionId"),
    ("IntegrationProfile", "IntegrationProfiles", "ProfileId"),
    ("FieldMapping", "FieldMappings", "MappingId"),
    ("Prompt", "Prompts", "PromptId"),
    ("Tool", "Tools", "ToolId"),
    ("Workflow", "Workflows", "WorkflowId"),
    ("WorkflowAssignment", "WorkflowAssignments", "AssignmentId"),
    ("AuditLog", "AuditLogs", "LogId"),
    ("IntegrationLog", "IntegrationLogs", "LogId"),
    ("AIProvider", "AIProviders", "ProviderId"),
    ("AIQuota", "AIQuotas", "QuotaId"),
    ("TokenUsageLog", "TokenUsageLogs", "LogId")
]


def generate_controller(entity_name, plural_name, id_property):
    """Generate a REST API controller for an entity"""
    return f"""using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;
using AICare.Application.DTOs.{plural_name};
using AICare.Application.DTOs.Common;

namespace AICare.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class {plural_name}Controller : ControllerBase
{{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<{plural_name}Controller> _logger;

    public {plural_name}Controller(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<{plural_name}Controller> logger)
    {{
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }}

    /// <summary>
    /// Get all {plural_name.lower()} with pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<{entity_name}Dto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {{
        var entities = await _unitOfWork.{plural_name}.GetAllAsync();

        // Apply search filter if provided
        if (!string.IsNullOrWhiteSpace(search))
        {{
            // Implement search logic based on entity properties
            // This is a placeholder - customize per entity
            entities = entities.Where(e => e.ToString()!.Contains(search, StringComparison.OrdinalIgnoreCase));
        }}

        var totalCount = entities.Count();
        var items = entities
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<{entity_name}Dto>>(items);

        var response = new PaginatedResponse<{entity_name}Dto>
        {{
            Items = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        }};

        return Ok(response);
    }}

    /// <summary>
    /// Get {entity_name.lower()} by ID
    /// </summary>
    [HttpGet("{{{id_property.lower()}}}")]
    public async Task<ActionResult<{entity_name}Dto>> GetById(Guid {id_property.lower()})
    {{
        var entity = await _unitOfWork.{plural_name}.GetByExternalIdAsync({id_property.lower()});

        if (entity == null)
        {{
            return NotFound(new {{ message = "{entity_name} not found" }});
        }}

        var dto = _mapper.Map<{entity_name}Dto>(entity);
        return Ok(dto);
    }}

    /// <summary>
    /// Create new {entity_name.lower()}
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<{entity_name}Dto>> Create([FromBody] Create{entity_name}Dto createDto)
    {{
        var entity = _mapper.Map<{entity_name}>(createDto);
        entity.{id_property} = Guid.NewGuid();

        await _unitOfWork.{plural_name}.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<{entity_name}Dto>(entity);

        _logger.LogInformation("Created {entity_name} with ID {{Id}}", entity.{id_property});

        return CreatedAtAction(nameof(GetById), new {{ {id_property.lower()} = entity.{id_property} }}, dto);
    }}

    /// <summary>
    /// Update existing {entity_name.lower()}
    /// </summary>
    [HttpPut("{{{id_property.lower()}}}")]
    public async Task<ActionResult<{entity_name}Dto>> Update(
        Guid {id_property.lower()},
        [FromBody] Update{entity_name}Dto updateDto)
    {{
        var entity = await _unitOfWork.{plural_name}.GetByExternalIdAsync({id_property.lower()});

        if (entity == null)
        {{
            return NotFound(new {{ message = "{entity_name} not found" }});
        }}

        _mapper.Map(updateDto, entity);
        _unitOfWork.{plural_name}.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<{entity_name}Dto>(entity);

        _logger.LogInformation("Updated {entity_name} with ID {{Id}}", entity.{id_property});

        return Ok(dto);
    }}

    /// <summary>
    /// Delete {entity_name.lower()}
    /// </summary>
    [HttpDelete("{{{id_property.lower()}}}")]
    public async Task<ActionResult> Delete(Guid {id_property.lower()})
    {{
        var entity = await _unitOfWork.{plural_name}.GetByExternalIdAsync({id_property.lower()});

        if (entity == null)
        {{
            return NotFound(new {{ message = "{entity_name} not found" }});
        }}

        _unitOfWork.{plural_name}.Delete(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Deleted {entity_name} with ID {{Id}}", {id_property.lower()});

        return NoContent();
    }}
}}
"""


def main():
    """Generate all API controllers"""
    base_path = Path(__file__).parent.parent / "src" / "AICare.API" / "Controllers"
    base_path.mkdir(parents=True, exist_ok=True)
    
    print("🚀 AI-Care Platform Core - API Controller Generator")
    print("=" * 60)
    
    for entity_name, plural_name, id_property in ENTITIES:
        controller_code = generate_controller(entity_name, plural_name, id_property)
        file_path = base_path / f"{plural_name}Controller.cs"
        file_path.write_text(controller_code)
        print(f"✅ {plural_name}Controller.cs")
    
    print("=" * 60)
    print(f"✨ Generated {len(ENTITIES)} API controllers!")


if __name__ == "__main__":
    main()
