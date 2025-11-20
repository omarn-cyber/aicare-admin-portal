using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;
using AICare.Application.DTOs.WorkflowAssignments;
using AICare.Application.DTOs.Common;

namespace AICare.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class WorkflowAssignmentsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<WorkflowAssignmentsController> _logger;

    public WorkflowAssignmentsController(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<WorkflowAssignmentsController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Get all workflowassignments with pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<WorkflowAssignmentDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var entities = await _unitOfWork.WorkflowAssignments.GetAllAsync();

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

        var dtos = _mapper.Map<List<WorkflowAssignmentDto>>(items);

        var response = new PaginatedResponse<WorkflowAssignmentDto>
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
    /// Get workflowassignment by ID
    /// </summary>
    [HttpGet("{assignmentid}")]
    public async Task<ActionResult<WorkflowAssignmentDto>> GetById(Guid assignmentid)
    {
        var entity = await _unitOfWork.WorkflowAssignments.GetByExternalIdAsync(assignmentid);

        if (entity == null)
        {
            return NotFound(new { message = "WorkflowAssignment not found" });
        }

        var dto = _mapper.Map<WorkflowAssignmentDto>(entity);
        return Ok(dto);
    }

    /// <summary>
    /// Create new workflowassignment
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<WorkflowAssignmentDto>> Create([FromBody] CreateWorkflowAssignmentDto createDto)
    {
        var entity = _mapper.Map<WorkflowAssignment>(createDto);
        entity.AssignmentId = Guid.NewGuid();

        await _unitOfWork.WorkflowAssignments.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<WorkflowAssignmentDto>(entity);

        _logger.LogInformation("Created WorkflowAssignment with ID {Id}", entity.AssignmentId);

        return CreatedAtAction(nameof(GetById), new { assignmentid = entity.AssignmentId }, dto);
    }

    /// <summary>
    /// Update existing workflowassignment
    /// </summary>
    [HttpPut("{assignmentid}")]
    public async Task<ActionResult<WorkflowAssignmentDto>> Update(
        Guid assignmentid,
        [FromBody] UpdateWorkflowAssignmentDto updateDto)
    {
        var entity = await _unitOfWork.WorkflowAssignments.GetByExternalIdAsync(assignmentid);

        if (entity == null)
        {
            return NotFound(new { message = "WorkflowAssignment not found" });
        }

        _mapper.Map(updateDto, entity);
        _unitOfWork.WorkflowAssignments.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<WorkflowAssignmentDto>(entity);

        _logger.LogInformation("Updated WorkflowAssignment with ID {Id}", entity.AssignmentId);

        return Ok(dto);
    }

    /// <summary>
    /// Delete workflowassignment
    /// </summary>
    [HttpDelete("{assignmentid}")]
    public async Task<ActionResult> Delete(Guid assignmentid)
    {
        var entity = await _unitOfWork.WorkflowAssignments.GetByExternalIdAsync(assignmentid);

        if (entity == null)
        {
            return NotFound(new { message = "WorkflowAssignment not found" });
        }

        _unitOfWork.WorkflowAssignments.Delete(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Deleted WorkflowAssignment with ID {Id}", assignmentid);

        return NoContent();
    }
}
