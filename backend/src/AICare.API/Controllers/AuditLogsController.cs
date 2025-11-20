using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;
using AICare.Application.DTOs.AuditLogs;
using AICare.Application.DTOs.Common;

namespace AICare.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AuditLogsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<AuditLogsController> _logger;

    public AuditLogsController(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<AuditLogsController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Get all auditlogs with pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<AuditLogDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var entities = await _unitOfWork.AuditLogs.GetAllAsync();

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

        var dtos = _mapper.Map<List<AuditLogDto>>(items);

        var response = new PaginatedResponse<AuditLogDto>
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
    /// Get auditlog by ID
    /// </summary>
    [HttpGet("{logid}")]
    public async Task<ActionResult<AuditLogDto>> GetById(Guid logid)
    {
        var entity = await _unitOfWork.AuditLogs.GetByExternalIdAsync(logid);

        if (entity == null)
        {
            return NotFound(new { message = "AuditLog not found" });
        }

        var dto = _mapper.Map<AuditLogDto>(entity);
        return Ok(dto);
    }

    /// <summary>
    /// Create new auditlog
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<AuditLogDto>> Create([FromBody] CreateAuditLogDto createDto)
    {
        var entity = _mapper.Map<AuditLog>(createDto);
        entity.LogId = Guid.NewGuid();

        await _unitOfWork.AuditLogs.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<AuditLogDto>(entity);

        _logger.LogInformation("Created AuditLog with ID {Id}", entity.LogId);

        return CreatedAtAction(nameof(GetById), new { logid = entity.LogId }, dto);
    }

    /// <summary>
    /// Update existing auditlog
    /// </summary>
    [HttpPut("{logid}")]
    public async Task<ActionResult<AuditLogDto>> Update(
        Guid logid,
        [FromBody] UpdateAuditLogDto updateDto)
    {
        var entity = await _unitOfWork.AuditLogs.GetByExternalIdAsync(logid);

        if (entity == null)
        {
            return NotFound(new { message = "AuditLog not found" });
        }

        _mapper.Map(updateDto, entity);
        _unitOfWork.AuditLogs.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<AuditLogDto>(entity);

        _logger.LogInformation("Updated AuditLog with ID {Id}", entity.LogId);

        return Ok(dto);
    }

    /// <summary>
    /// Delete auditlog
    /// </summary>
    [HttpDelete("{logid}")]
    public async Task<ActionResult> Delete(Guid logid)
    {
        var entity = await _unitOfWork.AuditLogs.GetByExternalIdAsync(logid);

        if (entity == null)
        {
            return NotFound(new { message = "AuditLog not found" });
        }

        _unitOfWork.AuditLogs.Delete(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Deleted AuditLog with ID {Id}", logid);

        return NoContent();
    }
}
