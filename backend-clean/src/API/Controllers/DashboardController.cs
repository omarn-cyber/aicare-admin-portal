using Microsoft.AspNetCore.Mvc;

namespace AICare.API.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(ILogger<DashboardController> _logger)
    {
        this._logger = _logger;
    }

    [HttpGet("overview")]
    public ActionResult<object> GetOverview()
    {
        return Ok(new
        {
            totalFacilities = 0,
            activeUsers = 0,
            totalWorkflows = 0,
            apiCalls = 0
        });
    }

    [HttpGet("workflow-executions")]
    public ActionResult<object> GetWorkflowExecutions()
    {
        return Ok(new
        {
            total = 0,
            completed = 0,
            failed = 0,
            running = 0,
            trends = new object[] { }
        });
    }

    [HttpGet("llm-usage")]
    public ActionResult<object> GetLlmUsage()
    {
        return Ok(new
        {
            totalCalls = 0,
            totalTokens = 0,
            totalCost = 0.0,
            trends = new object[] { }
        });
    }

    [HttpGet("recent-activity")]
    public ActionResult<object> GetRecentActivity([FromQuery] int limit = 10)
    {
        return Ok(new object[] { });
    }
}
