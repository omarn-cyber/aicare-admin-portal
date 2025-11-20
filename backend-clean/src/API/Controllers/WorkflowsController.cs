using AICare.Application.DTOs.Workflow;
using AICare.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AICare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
// [Authorize] // Temporarily disabled for testing
public class WorkflowsController : ControllerBase
{
    private readonly IWorkflowService _workflowService;
    private readonly ILogger<WorkflowsController> _logger;

    public WorkflowsController(IWorkflowService workflowService, ILogger<WorkflowsController> logger)
    {
        _workflowService = workflowService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<WorkflowDto>>> GetAll()
    {
        try
        {
            var workflows = await _workflowService.GetAllAsync();
            return Ok(workflows);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving workflows");
            return StatusCode(500, "An error occurred while retrieving workflows");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<WorkflowDto>> GetById(int id)
    {
        try
        {
            var workflow = await _workflowService.GetByIdAsync(id);
            if (workflow == null)
                return NotFound($"Workflow with ID {id} not found");

            return Ok(workflow);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving workflow {WorkflowId}", id);
            return StatusCode(500, "An error occurred while retrieving the workflow");
        }
    }

    [HttpPost]
    public async Task<ActionResult<WorkflowDto>> Create([FromBody] CreateWorkflowDto dto)
    {
        try
        {
            var createdBy = User.Identity?.Name ?? "System";
            var workflow = await _workflowService.CreateAsync(dto, createdBy);
            return CreatedAtAction(nameof(GetById), new { id = workflow.Id }, workflow);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating workflow");
            return StatusCode(500, "An error occurred while creating the workflow");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<WorkflowDto>> Update(int id, [FromBody] UpdateWorkflowDto dto)
    {
        try
        {
            var updatedBy = User.Identity?.Name ?? "System";
            var workflow = await _workflowService.UpdateAsync(id, dto, updatedBy);
            return Ok(workflow);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating workflow {WorkflowId}", id);
            return StatusCode(500, "An error occurred while updating the workflow");
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await _workflowService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting workflow {WorkflowId}", id);
            return StatusCode(500, "An error occurred while deleting the workflow");
        }
    }

    [HttpPost("{id}/activate")]
    public async Task<ActionResult> Activate(int id)
    {
        try
        {
            var updatedBy = User.Identity?.Name ?? "System";
            await _workflowService.ActivateAsync(id, updatedBy);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error activating workflow {WorkflowId}", id);
            return StatusCode(500, "An error occurred while activating the workflow");
        }
    }

    [HttpPost("{id}/deactivate")]
    public async Task<ActionResult> Deactivate(int id)
    {
        try
        {
            var updatedBy = User.Identity?.Name ?? "System";
            await _workflowService.DeactivateAsync(id, updatedBy);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating workflow {WorkflowId}", id);
            return StatusCode(500, "An error occurred while deactivating the workflow");
        }
    }
}
