using Microsoft.AspNetCore.Mvc;
using AICare.Application.DTOs.UILConnector;
using AICare.Application.Services.Interfaces;

namespace AICare.API.Controllers;

[ApiController]
[Route("api/uil-connectors")]
// [Authorize] // Temporarily disabled for testing
public class UILConnectorsController : ControllerBase
{
    private readonly IUILConnectorService _connectorService;
    private readonly ILogger<UILConnectorsController> _logger;

    public UILConnectorsController(
        IUILConnectorService connectorService,
        ILogger<UILConnectorsController> logger)
    {
        _connectorService = connectorService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UILConnectorDto>>> GetAll()
    {
        try
        {
            var connectors = await _connectorService.GetAllAsync();
            return Ok(connectors);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving UIL connectors");
            return StatusCode(500, new { error = "An error occurred while retrieving connectors" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UILConnectorDto>> GetById(int id)
    {
        try
        {
            var connector = await _connectorService.GetByIdAsync(id);
            if (connector == null)
                return NotFound(new { error = $"Connector with ID {id} not found" });

            return Ok(connector);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving connector {Id}", id);
            return StatusCode(500, new { error = "An error occurred while retrieving the connector" });
        }
    }

    [HttpGet("external/{externalId}")]
    public async Task<ActionResult<UILConnectorDto>> GetByExternalId(string externalId)
    {
        try
        {
            var connector = await _connectorService.GetByExternalIdAsync(externalId);
            if (connector == null)
                return NotFound(new { error = $"Connector with external ID {externalId} not found" });

            return Ok(connector);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving connector by external ID {ExternalId}", externalId);
            return StatusCode(500, new { error = "An error occurred while retrieving the connector" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<UILConnectorDto>> Create([FromBody] CreateUILConnectorDto dto)
    {
        try
        {
            // TODO: Get actual user from JWT claims
            var createdBy = "system";
            var connector = await _connectorService.CreateAsync(dto, createdBy);
            return CreatedAtAction(nameof(GetById), new { id = connector.Id }, connector);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating connector");
            return StatusCode(500, new { error = "An error occurred while creating the connector" });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<UILConnectorDto>> Update(int id, [FromBody] UpdateUILConnectorDto dto)
    {
        try
        {
            // TODO: Get actual user from JWT claims
            var updatedBy = "system";
            var connector = await _connectorService.UpdateAsync(id, dto, updatedBy);
            return Ok(connector);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating connector {Id}", id);
            return StatusCode(500, new { error = "An error occurred while updating the connector" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            // TODO: Get actual user from JWT claims
            var deletedBy = "system";
            await _connectorService.DeleteAsync(id, deletedBy);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting connector {Id}", id);
            return StatusCode(500, new { error = "An error occurred while deleting the connector" });
        }
    }

    [HttpPost("{id}/activate")]
    public async Task<ActionResult<UILConnectorDto>> Activate(int id)
    {
        try
        {
            // TODO: Get actual user from JWT claims
            var updatedBy = "system";
            var connector = await _connectorService.ActivateAsync(id, updatedBy);
            return Ok(connector);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error activating connector {Id}", id);
            return StatusCode(500, new { error = "An error occurred while activating the connector" });
        }
    }

    [HttpPost("{id}/deactivate")]
    public async Task<ActionResult<UILConnectorDto>> Deactivate(int id)
    {
        try
        {
            // TODO: Get actual user from JWT claims
            var updatedBy = "system";
            var connector = await _connectorService.DeactivateAsync(id, updatedBy);
            return Ok(connector);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating connector {Id}", id);
            return StatusCode(500, new { error = "An error occurred while deactivating the connector" });
        }
    }

    [HttpPost("{id}/test")]
    public async Task<ActionResult<TestConnectionResultDto>> TestConnection(int id, [FromBody] TestConnectionDto? testDto = null)
    {
        try
        {
            var result = await _connectorService.TestConnectionAsync(id, testDto);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing connection for connector {Id}", id);
            return StatusCode(500, new { error = "An error occurred while testing the connection" });
        }
    }

    [HttpPut("{id}/completeness")]
    public async Task<ActionResult<UILConnectorDto>> UpdateCompleteness(
        int id,
        [FromBody] UpdateCompletenessDto dto)
    {
        try
        {
            // TODO: Get actual user from JWT claims
            var updatedBy = "system";
            var connector = await _connectorService.UpdateCompletenessAsync(
                id,
                dto.Percentage,
                dto.MissingFields,
                dto.Suggestions,
                updatedBy
            );
            return Ok(connector);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating completeness for connector {Id}", id);
            return StatusCode(500, new { error = "An error occurred while updating completeness" });
        }
    }
}

public class UpdateCompletenessDto
{
    public int Percentage { get; set; }
    public List<string> MissingFields { get; set; } = new();
    public List<string> Suggestions { get; set; } = new();
}
