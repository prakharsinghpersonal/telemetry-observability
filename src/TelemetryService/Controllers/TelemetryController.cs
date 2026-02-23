using Microsoft.AspNetCore.Mvc;
using TelemetryService.Models;
using TelemetryService.Services;

namespace TelemetryService.Controllers;

/// <summary>
/// REST API controller for telemetry event ingestion and retrieval.
/// Handles up to 50,000 requests/second via async processing.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TelemetryController : ControllerBase
{
    private readonly ITelemetryAggregator _aggregator;
    private readonly ILogger<TelemetryController> _logger;

    public TelemetryController(
        ITelemetryAggregator aggregator,
        ILogger<TelemetryController> logger)
    {
        _aggregator = aggregator;
        _logger = logger;
    }

    /// <summary>
    /// Ingest a batch of telemetry events asynchronously.
    /// </summary>
    [HttpPost("ingest")]
    public async Task<IActionResult> IngestBatch([FromBody] TelemetryBatch batch)
    {
        if (batch?.Events == null || batch.Events.Count == 0)
            return BadRequest("Empty telemetry batch");

        var accepted = await _aggregator.EnqueueBatchAsync(batch);
        _logger.LogInformation("Enqueued {Count} telemetry events", accepted);

        return Accepted(new { accepted, timestamp = DateTime.UtcNow });
    }

    /// <summary>
    /// Retrieve aggregated metrics for a given service within a time window.
    /// </summary>
    [HttpGet("metrics/{serviceName}")]
    public async Task<IActionResult> GetMetrics(
        string serviceName,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
    {
        var start = from ?? DateTime.UtcNow.AddHours(-1);
        var end = to ?? DateTime.UtcNow;

        var metrics = await _aggregator.GetAggregatedMetricsAsync(serviceName, start, end);
        return Ok(metrics);
    }

    /// <summary>
    /// Get active alerts across all services.
    /// </summary>
    [HttpGet("alerts")]
    public async Task<IActionResult> GetAlerts([FromQuery] string? severity)
    {
        var alerts = await _aggregator.GetActiveAlertsAsync(severity);
        return Ok(alerts);
    }

    /// <summary>
    /// Health check endpoint for Kubernetes probes.
    /// </summary>
    [HttpGet("health")]
    public IActionResult Health() => Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
}
