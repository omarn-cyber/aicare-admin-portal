using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;
using AICare.Application.DTOs.IntegrationLogs;
using AICare.Application.DTOs.Common;

namespace AICare.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class IntegrationLogsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<IntegrationLogsController> _logger;

    public IntegrationLogsController(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<IntegrationLogsController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Get all integrationlogs with pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<IntegrationLogDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var entities = await _unitOfWork.IntegrationLogs.GetAllAsync();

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

        var dtos = _mapper.Map<List<IntegrationLogDto>>(items);

        var response = new PaginatedResponse<IntegrationLogDto>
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
    /// Get integrationlog by ID
    /// </summary>
    [HttpGet("{logid}")]
    public async Task<ActionResult<IntegrationLogDto>> GetById(Guid logid)
    {
        var entity = await _unitOfWork.IntegrationLogs.GetByExternalIdAsync(logid);

        if (entity == null)
        {
            return NotFound(new { message = "IntegrationLog not found" });
        }

        var dto = _mapper.Map<IntegrationLogDto>(entity);
        return Ok(dto);
    }

    /// <summary>
    /// Create new integrationlog
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<IntegrationLogDto>> Create([FromBody] CreateIntegrationLogDto createDto)
    {
        var entity = _mapper.Map<IntegrationLog>(createDto);
        entity.LogId = Guid.NewGuid();

        await _unitOfWork.IntegrationLogs.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<IntegrationLogDto>(entity);

        _logger.LogInformation("Created IntegrationLog with ID {Id}", entity.LogId);

        return CreatedAtAction(nameof(GetById), new { logid = entity.LogId }, dto);
    }

    /// <summary>
    /// Update existing integrationlog
    /// </summary>
    [HttpPut("{logid}")]
    public async Task<ActionResult<IntegrationLogDto>> Update(
        Guid logid,
        [FromBody] UpdateIntegrationLogDto updateDto)
    {
        var entity = await _unitOfWork.IntegrationLogs.GetByExternalIdAsync(logid);

        if (entity == null)
        {
            return NotFound(new { message = "IntegrationLog not found" });
        }

        _mapper.Map(updateDto, entity);
        _unitOfWork.IntegrationLogs.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<IntegrationLogDto>(entity);

        _logger.LogInformation("Updated IntegrationLog with ID {Id}", entity.LogId);

        return Ok(dto);
    }

    /// <summary>
    /// Delete integrationlog
    /// </summary>
    [HttpDelete("{logid}")]
    public async Task<ActionResult> Delete(Guid logid)
    {
        var entity = await _unitOfWork.IntegrationLogs.GetByExternalIdAsync(logid);

        if (entity == null)
        {
            return NotFound(new { message = "IntegrationLog not found" });
        }

        _unitOfWork.IntegrationLogs.Delete(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Deleted IntegrationLog with ID {Id}", logid);

        return NoContent();
    }
}
