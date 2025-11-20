using AICare.Application.DTOs.Facilities;
using AICare.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AICare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FacilitiesController : ControllerBase
{
    private readonly IFacilityService _facilityService;
    private readonly ILogger<FacilitiesController> _logger;

    public FacilitiesController(
        IFacilityService facilityService,
        ILogger<FacilitiesController> logger)
    {
        _facilityService = facilityService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FacilityDto>>> GetAll(CancellationToken cancellationToken)
    {
        var facilities = await _facilityService.GetAllAsync(cancellationToken);
        return Ok(facilities);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FacilityDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var facility = await _facilityService.GetByIdAsync(id, cancellationToken);
        if (facility == null)
            return NotFound(new { message = $"Facility with ID {id} not found" });

        return Ok(facility);
    }

    [HttpPost]
    public async Task<ActionResult<FacilityDto>> Create(
        [FromBody] CreateFacilityDto dto,
        CancellationToken cancellationToken)
    {
        var createdBy = "system"; // TODO: Get from JWT claims
        var facility = await _facilityService.CreateAsync(dto, createdBy, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = facility.Id }, facility);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<FacilityDto>> Update(
        Guid id,
        [FromBody] UpdateFacilityDto dto,
        CancellationToken cancellationToken)
    {
        var updatedBy = "system"; // TODO: Get from JWT claims
        var facility = await _facilityService.UpdateAsync(id, dto, updatedBy, cancellationToken);
        if (facility == null)
            return NotFound(new { message = $"Facility with ID {id} not found" });

        return Ok(facility);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deletedBy = "system"; // TODO: Get from JWT claims
        var result = await _facilityService.DeleteAsync(id, deletedBy, cancellationToken);
        if (!result)
            return NotFound(new { message = $"Facility with ID {id} not found" });

        return NoContent();
    }

    [HttpPost("{id}/activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken)
    {
        var result = await _facilityService.ActivateAsync(id, cancellationToken);
        if (!result)
            return NotFound(new { message = $"Facility with ID {id} not found" });

        return NoContent();
    }

    [HttpPost("{id}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        var result = await _facilityService.DeactivateAsync(id, cancellationToken);
        if (!result)
            return NotFound(new { message = $"Facility with ID {id} not found" });

        return NoContent();
    }
}
