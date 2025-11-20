using AICare.Application.DTOs.AIProvider;
using AICare.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AICare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AIProvidersController : ControllerBase
{
    private readonly IAIProviderService _aiProviderService;
    private readonly ILogger<AIProvidersController> _logger;

    public AIProvidersController(IAIProviderService aiProviderService, ILogger<AIProvidersController> logger)
    {
        _aiProviderService = aiProviderService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AIProviderDto>>> GetAll()
    {
        try
        {
            var providers = await _aiProviderService.GetAllAsync();
            return Ok(providers);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving AI providers");
            return StatusCode(500, "An error occurred while retrieving AI providers");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AIProviderDto>> GetById(int id)
    {
        try
        {
            var provider = await _aiProviderService.GetByIdAsync(id);
            if (provider == null)
                return NotFound($"AI Provider with ID {id} not found");

            return Ok(provider);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving AI provider {ProviderId}", id);
            return StatusCode(500, "An error occurred while retrieving the AI provider");
        }
    }

    [HttpPost]
    public async Task<ActionResult<AIProviderDto>> Create([FromBody] CreateAIProviderDto dto)
    {
        try
        {
            var createdBy = User.Identity?.Name ?? "System";
            var provider = await _aiProviderService.CreateAsync(dto, createdBy);
            return CreatedAtAction(nameof(GetById), new { id = provider.Id }, provider);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating AI provider");
            return StatusCode(500, "An error occurred while creating the AI provider");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AIProviderDto>> Update(int id, [FromBody] UpdateAIProviderDto dto)
    {
        try
        {
            var updatedBy = User.Identity?.Name ?? "System";
            var provider = await _aiProviderService.UpdateAsync(id, dto, updatedBy);
            return Ok(provider);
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
            _logger.LogError(ex, "Error updating AI provider {ProviderId}", id);
            return StatusCode(500, "An error occurred while updating the AI provider");
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await _aiProviderService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting AI provider {ProviderId}", id);
            return StatusCode(500, "An error occurred while deleting the AI provider");
        }
    }

    [HttpPost("{id}/activate")]
    public async Task<ActionResult> Activate(int id)
    {
        try
        {
            var updatedBy = User.Identity?.Name ?? "System";
            await _aiProviderService.ActivateAsync(id, updatedBy);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error activating AI provider {ProviderId}", id);
            return StatusCode(500, "An error occurred while activating the AI provider");
        }
    }

    [HttpPost("{id}/deactivate")]
    public async Task<ActionResult> Deactivate(int id)
    {
        try
        {
            var updatedBy = User.Identity?.Name ?? "System";
            await _aiProviderService.DeactivateAsync(id, updatedBy);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating AI provider {ProviderId}", id);
            return StatusCode(500, "An error occurred while deactivating the AI provider");
        }
    }
}
