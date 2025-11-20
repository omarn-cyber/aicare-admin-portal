using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;
using AICare.Application.DTOs.Facilities;
using AICare.Application.DTOs.Common;

namespace AICare.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class FacilitiesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<FacilitiesController> _logger;

    public FacilitiesController(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<FacilitiesController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Get all facilities with pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<FacilityDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var entities = await _unitOfWork.Facilities.GetAllAsync();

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

        var dtos = _mapper.Map<List<FacilityDto>>(items);

        var response = new PaginatedResponse<FacilityDto>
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
    /// Get facility by ID
    /// </summary>
    [HttpGet("{facilityid}")]
    public async Task<ActionResult<FacilityDto>> GetById(Guid facilityid)
    {
        var entity = await _unitOfWork.Facilities.GetByExternalIdAsync(facilityid);

        if (entity == null)
        {
            return NotFound(new { message = "Facility not found" });
        }

        var dto = _mapper.Map<FacilityDto>(entity);
        return Ok(dto);
    }

    /// <summary>
    /// Create new facility
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<FacilityDto>> Create([FromBody] CreateFacilityDto createDto)
    {
        var entity = _mapper.Map<Facility>(createDto);
        entity.FacilityId = Guid.NewGuid();

        await _unitOfWork.Facilities.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<FacilityDto>(entity);

        _logger.LogInformation("Created Facility with ID {Id}", entity.FacilityId);

        return CreatedAtAction(nameof(GetById), new { facilityid = entity.FacilityId }, dto);
    }

    /// <summary>
    /// Update existing facility
    /// </summary>
    [HttpPut("{facilityid}")]
    public async Task<ActionResult<FacilityDto>> Update(
        Guid facilityid,
        [FromBody] UpdateFacilityDto updateDto)
    {
        var entity = await _unitOfWork.Facilities.GetByExternalIdAsync(facilityid);

        if (entity == null)
        {
            return NotFound(new { message = "Facility not found" });
        }

        _mapper.Map(updateDto, entity);
        _unitOfWork.Facilities.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<FacilityDto>(entity);

        _logger.LogInformation("Updated Facility with ID {Id}", entity.FacilityId);

        return Ok(dto);
    }

    /// <summary>
    /// Delete facility
    /// </summary>
    [HttpDelete("{facilityid}")]
    public async Task<ActionResult> Delete(Guid facilityid)
    {
        var entity = await _unitOfWork.Facilities.GetByExternalIdAsync(facilityid);

        if (entity == null)
        {
            return NotFound(new { message = "Facility not found" });
        }

        _unitOfWork.Facilities.Delete(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Deleted Facility with ID {Id}", facilityid);

        return NoContent();
    }
}
