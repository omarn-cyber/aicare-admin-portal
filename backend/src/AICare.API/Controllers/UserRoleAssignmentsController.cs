using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;
using AICare.Application.DTOs.UserRoleAssignments;
using AICare.Application.DTOs.Common;

namespace AICare.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class UserRoleAssignmentsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<UserRoleAssignmentsController> _logger;

    public UserRoleAssignmentsController(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<UserRoleAssignmentsController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Get all userroleassignments with pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<UserRoleAssignmentDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var entities = await _unitOfWork.UserRoleAssignments.GetAllAsync();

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

        var dtos = _mapper.Map<List<UserRoleAssignmentDto>>(items);

        var response = new PaginatedResponse<UserRoleAssignmentDto>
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
    /// Get userroleassignment by ID
    /// </summary>
    [HttpGet("{assignmentid}")]
    public async Task<ActionResult<UserRoleAssignmentDto>> GetById(Guid assignmentid)
    {
        var entity = await _unitOfWork.UserRoleAssignments.GetByExternalIdAsync(assignmentid);

        if (entity == null)
        {
            return NotFound(new { message = "UserRoleAssignment not found" });
        }

        var dto = _mapper.Map<UserRoleAssignmentDto>(entity);
        return Ok(dto);
    }

    /// <summary>
    /// Create new userroleassignment
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<UserRoleAssignmentDto>> Create([FromBody] CreateUserRoleAssignmentDto createDto)
    {
        var entity = _mapper.Map<UserRoleAssignment>(createDto);
        entity.AssignmentId = Guid.NewGuid();

        await _unitOfWork.UserRoleAssignments.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<UserRoleAssignmentDto>(entity);

        _logger.LogInformation("Created UserRoleAssignment with ID {Id}", entity.AssignmentId);

        return CreatedAtAction(nameof(GetById), new { assignmentid = entity.AssignmentId }, dto);
    }

    /// <summary>
    /// Update existing userroleassignment
    /// </summary>
    [HttpPut("{assignmentid}")]
    public async Task<ActionResult<UserRoleAssignmentDto>> Update(
        Guid assignmentid,
        [FromBody] UpdateUserRoleAssignmentDto updateDto)
    {
        var entity = await _unitOfWork.UserRoleAssignments.GetByExternalIdAsync(assignmentid);

        if (entity == null)
        {
            return NotFound(new { message = "UserRoleAssignment not found" });
        }

        _mapper.Map(updateDto, entity);
        _unitOfWork.UserRoleAssignments.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<UserRoleAssignmentDto>(entity);

        _logger.LogInformation("Updated UserRoleAssignment with ID {Id}", entity.AssignmentId);

        return Ok(dto);
    }

    /// <summary>
    /// Delete userroleassignment
    /// </summary>
    [HttpDelete("{assignmentid}")]
    public async Task<ActionResult> Delete(Guid assignmentid)
    {
        var entity = await _unitOfWork.UserRoleAssignments.GetByExternalIdAsync(assignmentid);

        if (entity == null)
        {
            return NotFound(new { message = "UserRoleAssignment not found" });
        }

        _unitOfWork.UserRoleAssignments.Delete(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Deleted UserRoleAssignment with ID {Id}", assignmentid);

        return NoContent();
    }
}
