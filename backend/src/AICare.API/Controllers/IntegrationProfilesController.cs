using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;
using AICare.Application.DTOs.IntegrationProfiles;
using AICare.Application.DTOs.Common;

namespace AICare.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class IntegrationProfilesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<IntegrationProfilesController> _logger;

    public IntegrationProfilesController(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<IntegrationProfilesController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Get all integrationprofiles with pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<IntegrationProfileDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var entities = await _unitOfWork.IntegrationProfiles.GetAllAsync();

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

        var dtos = _mapper.Map<List<IntegrationProfileDto>>(items);

        var response = new PaginatedResponse<IntegrationProfileDto>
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
    /// Get integrationprofile by ID
    /// </summary>
    [HttpGet("{profileid}")]
    public async Task<ActionResult<IntegrationProfileDto>> GetById(Guid profileid)
    {
        var entity = await _unitOfWork.IntegrationProfiles.GetByExternalIdAsync(profileid);

        if (entity == null)
        {
            return NotFound(new { message = "IntegrationProfile not found" });
        }

        var dto = _mapper.Map<IntegrationProfileDto>(entity);
        return Ok(dto);
    }

    /// <summary>
    /// Create new integrationprofile
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<IntegrationProfileDto>> Create([FromBody] CreateIntegrationProfileDto createDto)
    {
        var entity = _mapper.Map<IntegrationProfile>(createDto);
        entity.ProfileId = Guid.NewGuid();

        await _unitOfWork.IntegrationProfiles.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<IntegrationProfileDto>(entity);

        _logger.LogInformation("Created IntegrationProfile with ID {Id}", entity.ProfileId);

        return CreatedAtAction(nameof(GetById), new { profileid = entity.ProfileId }, dto);
    }

    /// <summary>
    /// Update existing integrationprofile
    /// </summary>
    [HttpPut("{profileid}")]
    public async Task<ActionResult<IntegrationProfileDto>> Update(
        Guid profileid,
        [FromBody] UpdateIntegrationProfileDto updateDto)
    {
        var entity = await _unitOfWork.IntegrationProfiles.GetByExternalIdAsync(profileid);

        if (entity == null)
        {
            return NotFound(new { message = "IntegrationProfile not found" });
        }

        _mapper.Map(updateDto, entity);
        _unitOfWork.IntegrationProfiles.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<IntegrationProfileDto>(entity);

        _logger.LogInformation("Updated IntegrationProfile with ID {Id}", entity.ProfileId);

        return Ok(dto);
    }

    /// <summary>
    /// Delete integrationprofile
    /// </summary>
    [HttpDelete("{profileid}")]
    public async Task<ActionResult> Delete(Guid profileid)
    {
        var entity = await _unitOfWork.IntegrationProfiles.GetByExternalIdAsync(profileid);

        if (entity == null)
        {
            return NotFound(new { message = "IntegrationProfile not found" });
        }

        _unitOfWork.IntegrationProfiles.Delete(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Deleted IntegrationProfile with ID {Id}", profileid);

        return NoContent();
    }
}
