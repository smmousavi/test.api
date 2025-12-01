using api.Jobs;
using Hangfire;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    private readonly ILogger<JobsController> _logger;

    public JobsController(ILogger<JobsController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Manually trigger the random number producer job
    /// </summary>
    [HttpPost("produce")]
    public IActionResult TriggerProducer()
    {
        var jobId = BackgroundJob.Enqueue<RandomNumberProducerJob>(job => job.Execute());
        _logger.LogInformation($"Producer job triggered manually with ID: {jobId}");
        return Ok(new { JobId = jobId, Message = "Producer job triggered successfully" });
    }

    /// <summary>
    /// Manually trigger the random number consumer job
    /// </summary>
    [HttpPost("consume")]
    public IActionResult TriggerConsumer()
    {
        var jobId = BackgroundJob.Enqueue<RandomNumberConsumerJob>(job => job.Execute());
        _logger.LogInformation($"Consumer job triggered manually with ID: {jobId}");
        return Ok(new { JobId = jobId, Message = "Consumer job triggered successfully" });
    }

    /// <summary>
    /// Get Hangfire dashboard URL
    /// </summary>
    [HttpGet("dashboard")]
    public IActionResult GetDashboardUrl()
    {
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        return Ok(new { DashboardUrl = $"{baseUrl}/hangfire" });
    }
}
