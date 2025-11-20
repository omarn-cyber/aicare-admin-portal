using AICare.Application.DTOs.Prompt;
using AICare.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AICare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
// [Authorize] // Temporarily disabled for testing
public class PromptsController : ControllerBase
{
    private readonly IPromptService _promptService;
    private readonly ILogger<PromptsController> _logger;

    public PromptsController(IPromptService promptService, ILogger<PromptsController> logger)
    {
        _promptService = promptService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PromptDto>>> GetAll()
    {
        try
        {
            var prompts = await _promptService.GetAllAsync();
            return Ok(prompts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving prompts");
            return StatusCode(500, "An error occurred while retrieving prompts");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PromptDto>> GetById(int id)
    {
        try
        {
            var prompt = await _promptService.GetByIdAsync(id);
            if (prompt == null)
                return NotFound($"Prompt with ID {id} not found");

            return Ok(prompt);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving prompt {PromptId}", id);
            return StatusCode(500, "An error occurred while retrieving the prompt");
        }
    }

    [HttpPost]
    public async Task<ActionResult<PromptDto>> Create([FromBody] CreatePromptDto dto)
    {
        try
        {
            var createdBy = User.Identity?.Name ?? "System";
            var prompt = await _promptService.CreateAsync(dto, createdBy);
            return CreatedAtAction(nameof(GetById), new { id = prompt.Id }, prompt);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating prompt");
            return StatusCode(500, "An error occurred while creating the prompt");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<PromptDto>> Update(int id, [FromBody] UpdatePromptDto dto)
    {
        try
        {
            var updatedBy = User.Identity?.Name ?? "System";
            var prompt = await _promptService.UpdateAsync(id, dto, updatedBy);
            return Ok(prompt);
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
            _logger.LogError(ex, "Error updating prompt {PromptId}", id);
            return StatusCode(500, "An error occurred while updating the prompt");
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await _promptService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting prompt {PromptId}", id);
            return StatusCode(500, "An error occurred while deleting the prompt");
        }
    }

    [HttpPost("{id}/activate")]
    public async Task<ActionResult> Activate(int id)
    {
        try
        {
            var updatedBy = User.Identity?.Name ?? "System";
            await _promptService.ActivateAsync(id, updatedBy);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error activating prompt {PromptId}", id);
            return StatusCode(500, "An error occurred while activating the prompt");
        }
    }

    [HttpPost("{id}/deactivate")]
    public async Task<ActionResult> Deactivate(int id)
    {
        try
        {
            var updatedBy = User.Identity?.Name ?? "System";
            await _promptService.DeactivateAsync(id, updatedBy);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating prompt {PromptId}", id);
            return StatusCode(500, "An error occurred while deactivating the prompt");
        }
    }
}
