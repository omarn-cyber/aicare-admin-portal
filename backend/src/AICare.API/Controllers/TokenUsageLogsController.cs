using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;
using AICare.Application.DTOs.TokenUsageLogs;
using AICare.Application.DTOs.Common;

namespace AICare.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TokenUsageLogsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<TokenUsageLogsController> _logger;

    public TokenUsageLogsController(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<TokenUsageLogsController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Get all tokenusagelogs with pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<TokenUsageLogDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var entities = await _unitOfWork.TokenUsageLogs.GetAllAsync();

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

        var dtos = _mapper.Map<List<TokenUsageLogDto>>(items);

        var response = new PaginatedResponse<TokenUsageLogDto>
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
    /// Get tokenusagelog by ID
    /// </summary>
    [HttpGet("{logid}")]
    public async Task<ActionResult<TokenUsageLogDto>> GetById(Guid logid)
    {
        var entity = await _unitOfWork.TokenUsageLogs.GetByExternalIdAsync(logid);

        if (entity == null)
        {
            return NotFound(new { message = "TokenUsageLog not found" });
        }

        var dto = _mapper.Map<TokenUsageLogDto>(entity);
        return Ok(dto);
    }

    /// <summary>
    /// Create new tokenusagelog
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TokenUsageLogDto>> Create([FromBody] CreateTokenUsageLogDto createDto)
    {
        var entity = _mapper.Map<TokenUsageLog>(createDto);
        entity.LogId = Guid.NewGuid();

        await _unitOfWork.TokenUsageLogs.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<TokenUsageLogDto>(entity);

        _logger.LogInformation("Created TokenUsageLog with ID {Id}", entity.LogId);

        return CreatedAtAction(nameof(GetById), new { logid = entity.LogId }, dto);
    }

    /// <summary>
    /// Update existing tokenusagelog
    /// </summary>
    [HttpPut("{logid}")]
    public async Task<ActionResult<TokenUsageLogDto>> Update(
        Guid logid,
        [FromBody] UpdateTokenUsageLogDto updateDto)
    {
        var entity = await _unitOfWork.TokenUsageLogs.GetByExternalIdAsync(logid);

        if (entity == null)
        {
            return NotFound(new { message = "TokenUsageLog not found" });
        }

        _mapper.Map(updateDto, entity);
        _unitOfWork.TokenUsageLogs.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<TokenUsageLogDto>(entity);

        _logger.LogInformation("Updated TokenUsageLog with ID {Id}", entity.LogId);

        return Ok(dto);
    }

    /// <summary>
    /// Delete tokenusagelog
    /// </summary>
    [HttpDelete("{logid}")]
    public async Task<ActionResult> Delete(Guid logid)
    {
        var entity = await _unitOfWork.TokenUsageLogs.GetByExternalIdAsync(logid);

        if (entity == null)
        {
            return NotFound(new { message = "TokenUsageLog not found" });
        }

        _unitOfWork.TokenUsageLogs.Delete(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Deleted TokenUsageLog with ID {Id}", logid);

        return NoContent();
    }
}
