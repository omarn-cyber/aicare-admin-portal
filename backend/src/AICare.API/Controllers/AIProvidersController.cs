using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;
using AICare.Application.DTOs.AIProviders;
using AICare.Application.DTOs.Common;

namespace AICare.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AIProvidersController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<AIProvidersController> _logger;

    public AIProvidersController(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<AIProvidersController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Get all aiproviders with pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<AIProviderDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var entities = await _unitOfWork.AIProviders.GetAllAsync();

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

        var dtos = _mapper.Map<List<AIProviderDto>>(items);

        var response = new PaginatedResponse<AIProviderDto>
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
    /// Get aiprovider by ID
    /// </summary>
    [HttpGet("{providerid}")]
    public async Task<ActionResult<AIProviderDto>> GetById(Guid providerid)
    {
        var entity = await _unitOfWork.AIProviders.GetByExternalIdAsync(providerid);

        if (entity == null)
        {
            return NotFound(new { message = "AIProvider not found" });
        }

        var dto = _mapper.Map<AIProviderDto>(entity);
        return Ok(dto);
    }

    /// <summary>
    /// Create new aiprovider
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<AIProviderDto>> Create([FromBody] CreateAIProviderDto createDto)
    {
        var entity = _mapper.Map<AIProvider>(createDto);
        entity.ProviderId = Guid.NewGuid();

        await _unitOfWork.AIProviders.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<AIProviderDto>(entity);

        _logger.LogInformation("Created AIProvider with ID {Id}", entity.ProviderId);

        return CreatedAtAction(nameof(GetById), new { providerid = entity.ProviderId }, dto);
    }

    /// <summary>
    /// Update existing aiprovider
    /// </summary>
    [HttpPut("{providerid}")]
    public async Task<ActionResult<AIProviderDto>> Update(
        Guid providerid,
        [FromBody] UpdateAIProviderDto updateDto)
    {
        var entity = await _unitOfWork.AIProviders.GetByExternalIdAsync(providerid);

        if (entity == null)
        {
            return NotFound(new { message = "AIProvider not found" });
        }

        _mapper.Map(updateDto, entity);
        _unitOfWork.AIProviders.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<AIProviderDto>(entity);

        _logger.LogInformation("Updated AIProvider with ID {Id}", entity.ProviderId);

        return Ok(dto);
    }

    /// <summary>
    /// Delete aiprovider
    /// </summary>
    [HttpDelete("{providerid}")]
    public async Task<ActionResult> Delete(Guid providerid)
    {
        var entity = await _unitOfWork.AIProviders.GetByExternalIdAsync(providerid);

        if (entity == null)
        {
            return NotFound(new { message = "AIProvider not found" });
        }

        _unitOfWork.AIProviders.Delete(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Deleted AIProvider with ID {Id}", providerid);

        return NoContent();
    }
}
