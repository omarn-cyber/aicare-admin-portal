using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;
using AICare.Application.DTOs.Prompts;
using AICare.Application.DTOs.Common;

namespace AICare.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PromptsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<PromptsController> _logger;

    public PromptsController(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<PromptsController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Get all prompts with pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<PromptDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var entities = await _unitOfWork.Prompts.GetAllAsync();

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

        var dtos = _mapper.Map<List<PromptDto>>(items);

        var response = new PaginatedResponse<PromptDto>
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
    /// Get prompt by ID
    /// </summary>
    [HttpGet("{promptid}")]
    public async Task<ActionResult<PromptDto>> GetById(Guid promptid)
    {
        var entity = await _unitOfWork.Prompts.GetByExternalIdAsync(promptid);

        if (entity == null)
        {
            return NotFound(new { message = "Prompt not found" });
        }

        var dto = _mapper.Map<PromptDto>(entity);
        return Ok(dto);
    }

    /// <summary>
    /// Create new prompt
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<PromptDto>> Create([FromBody] CreatePromptDto createDto)
    {
        var entity = _mapper.Map<Prompt>(createDto);
        entity.PromptId = Guid.NewGuid();

        await _unitOfWork.Prompts.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<PromptDto>(entity);

        _logger.LogInformation("Created Prompt with ID {Id}", entity.PromptId);

        return CreatedAtAction(nameof(GetById), new { promptid = entity.PromptId }, dto);
    }

    /// <summary>
    /// Update existing prompt
    /// </summary>
    [HttpPut("{promptid}")]
    public async Task<ActionResult<PromptDto>> Update(
        Guid promptid,
        [FromBody] UpdatePromptDto updateDto)
    {
        var entity = await _unitOfWork.Prompts.GetByExternalIdAsync(promptid);

        if (entity == null)
        {
            return NotFound(new { message = "Prompt not found" });
        }

        _mapper.Map(updateDto, entity);
        _unitOfWork.Prompts.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<PromptDto>(entity);

        _logger.LogInformation("Updated Prompt with ID {Id}", entity.PromptId);

        return Ok(dto);
    }

    /// <summary>
    /// Delete prompt
    /// </summary>
    [HttpDelete("{promptid}")]
    public async Task<ActionResult> Delete(Guid promptid)
    {
        var entity = await _unitOfWork.Prompts.GetByExternalIdAsync(promptid);

        if (entity == null)
        {
            return NotFound(new { message = "Prompt not found" });
        }

        _unitOfWork.Prompts.Delete(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Deleted Prompt with ID {Id}", promptid);

        return NoContent();
    }
}
