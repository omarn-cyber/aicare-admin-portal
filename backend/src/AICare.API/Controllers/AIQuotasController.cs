using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;
using AICare.Application.DTOs.AIQuotas;
using AICare.Application.DTOs.Common;

namespace AICare.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AIQuotasController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<AIQuotasController> _logger;

    public AIQuotasController(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<AIQuotasController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Get all aiquotas with pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<AIQuotaDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var entities = await _unitOfWork.AIQuotas.GetAllAsync();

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

        var dtos = _mapper.Map<List<AIQuotaDto>>(items);

        var response = new PaginatedResponse<AIQuotaDto>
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
    /// Get aiquota by ID
    /// </summary>
    [HttpGet("{quotaid}")]
    public async Task<ActionResult<AIQuotaDto>> GetById(Guid quotaid)
    {
        var entity = await _unitOfWork.AIQuotas.GetByExternalIdAsync(quotaid);

        if (entity == null)
        {
            return NotFound(new { message = "AIQuota not found" });
        }

        var dto = _mapper.Map<AIQuotaDto>(entity);
        return Ok(dto);
    }

    /// <summary>
    /// Create new aiquota
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<AIQuotaDto>> Create([FromBody] CreateAIQuotaDto createDto)
    {
        var entity = _mapper.Map<AIQuota>(createDto);
        entity.QuotaId = Guid.NewGuid();

        await _unitOfWork.AIQuotas.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<AIQuotaDto>(entity);

        _logger.LogInformation("Created AIQuota with ID {Id}", entity.QuotaId);

        return CreatedAtAction(nameof(GetById), new { quotaid = entity.QuotaId }, dto);
    }

    /// <summary>
    /// Update existing aiquota
    /// </summary>
    [HttpPut("{quotaid}")]
    public async Task<ActionResult<AIQuotaDto>> Update(
        Guid quotaid,
        [FromBody] UpdateAIQuotaDto updateDto)
    {
        var entity = await _unitOfWork.AIQuotas.GetByExternalIdAsync(quotaid);

        if (entity == null)
        {
            return NotFound(new { message = "AIQuota not found" });
        }

        _mapper.Map(updateDto, entity);
        _unitOfWork.AIQuotas.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<AIQuotaDto>(entity);

        _logger.LogInformation("Updated AIQuota with ID {Id}", entity.QuotaId);

        return Ok(dto);
    }

    /// <summary>
    /// Delete aiquota
    /// </summary>
    [HttpDelete("{quotaid}")]
    public async Task<ActionResult> Delete(Guid quotaid)
    {
        var entity = await _unitOfWork.AIQuotas.GetByExternalIdAsync(quotaid);

        if (entity == null)
        {
            return NotFound(new { message = "AIQuota not found" });
        }

        _unitOfWork.AIQuotas.Delete(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Deleted AIQuota with ID {Id}", quotaid);

        return NoContent();
    }
}
