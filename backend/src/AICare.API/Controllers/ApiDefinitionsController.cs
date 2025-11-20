using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;
using AICare.Application.DTOs.ApiDefinitions;
using AICare.Application.DTOs.Common;

namespace AICare.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ApiDefinitionsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ApiDefinitionsController> _logger;

    public ApiDefinitionsController(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<ApiDefinitionsController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Get all apidefinitions with pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<ApiDefinitionDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var entities = await _unitOfWork.ApiDefinitions.GetAllAsync();

        // Apply search filter if provided
        if (!string.IsNullOrWhiteSpace(search))
        {
            // Implement search logic based on entity properties
            // This is a placeholder - customize per entity
            entities = entities.Where(e => e.ToString()!.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = entities.Count();
        var items = entities
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = _mapper.Map<List<ApiDefinitionDto>>(items);

        var response = new PaginatedResponse<ApiDefinitionDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };

        return Ok(response);
    }

    /// <summary>
    /// Get apidefinition by ID
    /// </summary>
    [HttpGet("{apidefinitionid}")]
    public async Task<ActionResult<ApiDefinitionDto>> GetById(Guid apidefinitionid)
    {
        var entity = await _unitOfWork.ApiDefinitions.GetByExternalIdAsync(apidefinitionid);

        if (entity == null)
        {
            return NotFound(new { message = "ApiDefinition not found" });
        }

        var dto = _mapper.Map<ApiDefinitionDto>(entity);
        return Ok(dto);
    }

    /// <summary>
    /// Create new apidefinition
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ApiDefinitionDto>> Create([FromBody] CreateApiDefinitionDto createDto)
    {
        var entity = _mapper.Map<ApiDefinition>(createDto);
        entity.ApiDefinitionId = Guid.NewGuid();

        await _unitOfWork.ApiDefinitions.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<ApiDefinitionDto>(entity);

        _logger.LogInformation("Created ApiDefinition with ID {Id}", entity.ApiDefinitionId);

        return CreatedAtAction(nameof(GetById), new { apidefinitionid = entity.ApiDefinitionId }, dto);
    }

    /// <summary>
    /// Update existing apidefinition
    /// </summary>
    [HttpPut("{apidefinitionid}")]
    public async Task<ActionResult<ApiDefinitionDto>> Update(
        Guid apidefinitionid,
        [FromBody] UpdateApiDefinitionDto updateDto)
    {
        var entity = await _unitOfWork.ApiDefinitions.GetByExternalIdAsync(apidefinitionid);

        if (entity == null)
        {
            return NotFound(new { message = "ApiDefinition not found" });
        }

        _mapper.Map(updateDto, entity);
        _unitOfWork.ApiDefinitions.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<ApiDefinitionDto>(entity);

        _logger.LogInformation("Updated ApiDefinition with ID {Id}", entity.ApiDefinitionId);

        return Ok(dto);
    }

    /// <summary>
    /// Delete apidefinition
    /// </summary>
    [HttpDelete("{apidefinitionid}")]
    public async Task<ActionResult> Delete(Guid apidefinitionid)
    {
        var entity = await _unitOfWork.ApiDefinitions.GetByExternalIdAsync(apidefinitionid);

        if (entity == null)
        {
            return NotFound(new { message = "ApiDefinition not found" });
        }

        _unitOfWork.ApiDefinitions.Delete(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Deleted ApiDefinition with ID {Id}", apidefinitionid);

        return NoContent();
    }
}
