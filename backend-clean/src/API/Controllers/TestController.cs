using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace AICare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<TestController> _logger;

    public TestController(IConfiguration configuration, ILogger<TestController> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    [HttpGet("raw-tools")]
    public async Task<ActionResult> GetToolsRaw()
    {
        try
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection")
                ?? "Host=localhost;Port=5432;Database=aicare_platform;Username=aicare_admin;Password=aicare_secure_2024";

            _logger.LogInformation("Using connection string: {ConnectionString}", connectionString.Replace("Password=aicare_secure_2024", "Password=***"));

            using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync();

            using var command = new NpgsqlCommand("SELECT * FROM \"Tools\" LIMIT 5", connection);
            using var reader = await command.ExecuteReaderAsync();

            var results = new List<Dictionary<string, object>>();
            while (await reader.ReadAsync())
            {
                var row = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[reader.GetName(i)] = reader.GetValue(i);
                }
                results.Add(row);
            }

            return Ok(new { count = results.Count, data = results });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error querying Tools table with raw SQL");
            return StatusCode(500, new { error = ex.Message, stackTrace = ex.StackTrace });
        }
    }

    [HttpGet("connection-info")]
    public ActionResult GetConnectionInfo()
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=aicare_platform;Username=aicare_admin;Password=aicare_secure_2024";

        return Ok(new
        {
            connectionString = connectionString.Replace("Password=aicare_secure_2024", "Password=***"),
            hasDefaultConnection = _configuration.GetConnectionString("DefaultConnection") != null
        });
    }
}
