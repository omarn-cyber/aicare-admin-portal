using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;
using AICare.Application.DTOs.Workflows;
using AICare.Application.DTOs.Common;

namespace AICare.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class WorkflowsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<WorkflowsController> _logger;

    public WorkflowsController(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<WorkflowsController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Get all workflows with pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<WorkflowDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var entities = await _unitOfWork.Workflows.GetAllAsync();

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

        var dtos = _mapper.Map<List<WorkflowDto>>(items);

        var response = new PaginatedResponse<WorkflowDto>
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
    /// Get workflow by ID
    /// </summary>
    [HttpGet("{workflowid}")]
    public async Task<ActionResult<WorkflowDto>> GetById(Guid workflowid)
    {
        var entity = await _unitOfWork.Workflows.GetByExternalIdAsync(workflowid);

        if (entity == null)
        {
            return NotFound(new { message = "Workflow not found" });
        }

        var dto = _mapper.Map<WorkflowDto>(entity);
        return Ok(dto);
    }

    /// <summary>
    /// Create new workflow
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<WorkflowDto>> Create([FromBody] CreateWorkflowDto createDto)
    {
        var entity = _mapper.Map<Workflow>(createDto);
        entity.WorkflowId = Guid.NewGuid();

        await _unitOfWork.Workflows.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<WorkflowDto>(entity);

        _logger.LogInformation("Created Workflow with ID {Id}", entity.WorkflowId);

        return CreatedAtAction(nameof(GetById), new { workflowid = entity.WorkflowId }, dto);
    }

    /// <summary>
    /// Update existing workflow
    /// </summary>
    [HttpPut("{workflowid}")]
    public async Task<ActionResult<WorkflowDto>> Update(
        Guid workflowid,
        [FromBody] UpdateWorkflowDto updateDto)
    {
        var entity = await _unitOfWork.Workflows.GetByExternalIdAsync(workflowid);

        if (entity == null)
        {
            return NotFound(new { message = "Workflow not found" });
        }

        _mapper.Map(updateDto, entity);
        _unitOfWork.Workflows.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        var dto = _mapper.Map<WorkflowDto>(entity);

        _logger.LogInformation("Updated Workflow with ID {Id}", entity.WorkflowId);

        return Ok(dto);
    }

    /// <summary>
    /// Delete workflow
    /// </summary>
    [HttpDelete("{workflowid}")]
    public async Task<ActionResult> Delete(Guid workflowid)
    {
        var entity = await _unitOfWork.Workflows.GetByExternalIdAsync(workflowid);

        if (entity == null)
        {
            return NotFound(new { message = "Workflow not found" });
        }

        _unitOfWork.Workflows.Delete(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Deleted Workflow with ID {Id}", workflowid);

        return NoContent();
    }
}
