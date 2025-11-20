using AICare.Application.DTOs.Tool;
using AICare.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AICare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
// [Authorize] // Temporarily disabled for testing
public class ToolsController : ControllerBase
{
    private readonly IToolService _toolService;
    private readonly ILogger<ToolsController> _logger;

    public ToolsController(IToolService toolService, ILogger<ToolsController> logger)
    {
        _toolService = toolService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ToolDto>>> GetAll()
    {
        try
        {
            var tools = await _toolService.GetAllAsync();
            return Ok(tools);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving tools");
            return StatusCode(500, "An error occurred while retrieving tools");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ToolDto>> GetById(int id)
    {
        try
        {
            var tool = await _toolService.GetByIdAsync(id);
            if (tool == null)
                return NotFound($"Tool with ID {id} not found");

            return Ok(tool);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving tool {ToolId}", id);
            return StatusCode(500, "An error occurred while retrieving the tool");
        }
    }

    [HttpPost]
    public async Task<ActionResult<ToolDto>> Create([FromBody] CreateToolDto dto)
    {
        try
        {
            var createdBy = User.Identity?.Name ?? "System";
            var tool = await _toolService.CreateAsync(dto, createdBy);
            return CreatedAtAction(nameof(GetById), new { id = tool.Id }, tool);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating tool");
            return StatusCode(500, "An error occurred while creating the tool");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ToolDto>> Update(int id, [FromBody] UpdateToolDto dto)
    {
        try
        {
            var updatedBy = User.Identity?.Name ?? "System";
            var tool = await _toolService.UpdateAsync(id, dto, updatedBy);
            return Ok(tool);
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
            _logger.LogError(ex, "Error updating tool {ToolId}", id);
            return StatusCode(500, "An error occurred while updating the tool");
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await _toolService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting tool {ToolId}", id);
            return StatusCode(500, "An error occurred while deleting the tool");
        }
    }

    [HttpPost("{id}/activate")]
    public async Task<ActionResult> Activate(int id)
    {
        try
        {
            var updatedBy = User.Identity?.Name ?? "System";
            await _toolService.ActivateAsync(id, updatedBy);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error activating tool {ToolId}", id);
            return StatusCode(500, "An error occurred while activating the tool");
        }
    }

    [HttpPost("{id}/deactivate")]
    public async Task<ActionResult> Deactivate(int id)
    {
        try
        {
            var updatedBy = User.Identity?.Name ?? "System";
            await _toolService.DeactivateAsync(id, updatedBy);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating tool {ToolId}", id);
            return StatusCode(500, "An error occurred while deactivating the tool");
        }
    }
}
