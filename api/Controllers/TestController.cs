using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private readonly ILogger<TestController> _logger;

    public TestController(ILogger<TestController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Test endpoint to verify API is working
    /// </summary>
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { Message = "API is working!", Timestamp = DateTime.UtcNow });
    }

    /// <summary>
    /// Get a greeting message
    /// </summary>
    [HttpGet("greet/{name}")]
    public IActionResult Greet(string name)
    {
        return Ok(new { Message = $"Hello, {name}!", Timestamp = DateTime.UtcNow });
    }

    /// <summary>
    /// Echo back the posted data
    /// </summary>
    [HttpPost("echo")]
    public IActionResult Echo([FromBody] object data)
    {
        return Ok(new { ReceivedData = data, Timestamp = DateTime.UtcNow });
    }
}
