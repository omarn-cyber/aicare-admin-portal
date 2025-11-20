using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;
using AICare.Application.DTOs.FieldMappings;
using AICare.Application.DTOs.Common;

namespace AICare.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class FieldMappingsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<FieldMappingsController> _logger;

    public FieldMappingsController(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<FieldMappingsController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Get all fieldmappings with pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<FieldMappingDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var entities = await _unitOfWork.FieldMappings.GetAllAsync();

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

        var dtos = _mapper.Map<List<FieldMappingDto>>(items);

        var response = new PaginatedResponse<FieldMappingDto>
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
    /// Get fieldmapping by ID
    /// </summary>
    [HttpGet("{mappingid}")]
    public async Task<ActionResult<FieldMappingDto>> GetById(Guid mappingid)
    {
        var entity = await _unitOfWork.FieldMappings.GetByExternalIdAsync(mappingid);

        if (entity == null)
        {
            return NotFound(new { message = "FieldMapping not found" });
        }

        var dto = _mapper.Map<FieldMappingDto>(entity);
        return Ok(dto);
    }

    /// <summary>
    /// Create new fieldmapping
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<FieldMappingDto>> Create([FromBody] CreateFieldMappingDto createDto)
    {
        var entity = _mapper.Map<FieldMapping>(createDto);
        entity.MappingId = Guid.NewGuid();

        await _unitOfWork.FieldMappings.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<FieldMappingDto>(entity);

        _logger.LogInformation("Created FieldMapping with ID {Id}", entity.MappingId);

        return CreatedAtAction(nameof(GetById), new { mappingid = entity.MappingId }, dto);
    }

    /// <summary>
    /// Update existing fieldmapping
    /// </summary>
    [HttpPut("{mappingid}")]
    public async Task<ActionResult<FieldMappingDto>> Update(
        Guid mappingid,
        [FromBody] UpdateFieldMappingDto updateDto)
    {
        var entity = await _unitOfWork.FieldMappings.GetByExternalIdAsync(mappingid);

        if (entity == null)
        {
            return NotFound(new { message = "FieldMapping not found" });
        }

        _mapper.Map(updateDto, entity);
        _unitOfWork.FieldMappings.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<FieldMappingDto>(entity);

        _logger.LogInformation("Updated FieldMapping with ID {Id}", entity.MappingId);

        return Ok(dto);
    }

    /// <summary>
    /// Delete fieldmapping
    /// </summary>
    [HttpDelete("{mappingid}")]
    public async Task<ActionResult> Delete(Guid mappingid)
    {
        var entity = await _unitOfWork.FieldMappings.GetByExternalIdAsync(mappingid);

        if (entity == null)
        {
            return NotFound(new { message = "FieldMapping not found" });
        }

        _unitOfWork.FieldMappings.Delete(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Deleted FieldMapping with ID {Id}", mappingid);

        return NoContent();
    }
}
