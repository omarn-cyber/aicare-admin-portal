using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;
using AICare.Application.DTOs.Tools;
using AICare.Application.DTOs.Common;

namespace AICare.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ToolsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ToolsController> _logger;

    public ToolsController(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<ToolsController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Get all tools with pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<ToolDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var entities = await _unitOfWork.Tools.GetAllAsync();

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

        var dtos = _mapper.Map<List<ToolDto>>(items);

        var response = new PaginatedResponse<ToolDto>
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
    /// Get tool by ID
    /// </summary>
    [HttpGet("{toolid}")]
    public async Task<ActionResult<ToolDto>> GetById(Guid toolid)
    {
        var entity = await _unitOfWork.Tools.GetByExternalIdAsync(toolid);

        if (entity == null)
        {
            return NotFound(new { message = "Tool not found" });
        }

        var dto = _mapper.Map<ToolDto>(entity);
        return Ok(dto);
    }

    /// <summary>
    /// Create new tool
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ToolDto>> Create([FromBody] CreateToolDto createDto)
    {
        var entity = _mapper.Map<Tool>(createDto);
        entity.ToolId = Guid.NewGuid();

        await _unitOfWork.Tools.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<ToolDto>(entity);

        _logger.LogInformation("Created Tool with ID {Id}", entity.ToolId);

        return CreatedAtAction(nameof(GetById), new { toolid = entity.ToolId }, dto);
    }

    /// <summary>
    /// Update existing tool
    /// </summary>
    [HttpPut("{toolid}")]
    public async Task<ActionResult<ToolDto>> Update(
        Guid toolid,
        [FromBody] UpdateToolDto updateDto)
    {
        var entity = await _unitOfWork.Tools.GetByExternalIdAsync(toolid);

        if (entity == null)
        {
            return NotFound(new { message = "Tool not found" });
        }

        _mapper.Map(updateDto, entity);
        _unitOfWork.Tools.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<ToolDto>(entity);

        _logger.LogInformation("Updated Tool with ID {Id}", entity.ToolId);

        return Ok(dto);
    }

    /// <summary>
    /// Delete tool
    /// </summary>
    [HttpDelete("{toolid}")]
    public async Task<ActionResult> Delete(Guid toolid)
    {
        var entity = await _unitOfWork.Tools.GetByExternalIdAsync(toolid);

        if (entity == null)
        {
            return NotFound(new { message = "Tool not found" });
        }

        _unitOfWork.Tools.Delete(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Deleted Tool with ID {Id}", toolid);

        return NoContent();
    }
}
