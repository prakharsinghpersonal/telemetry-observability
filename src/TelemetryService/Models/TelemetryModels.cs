namespace TelemetryService.Models;

public class TelemetryEvent
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ServiceName { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public double LatencyMs { get; set; }
    public bool IsError { get; set; }
    public string? ErrorMessage { get; set; }
    public Dictionary<string, string> Tags { get; set; } = new();
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

public class TelemetryBatch
{
    public List<TelemetryEvent> Events { get; set; } = new();
    public string Source { get; set; } = string.Empty;
}

public class AggregatedMetrics
{
    public string ServiceName { get; set; } = string.Empty;
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public long TotalEvents { get; set; }
    public double AverageLatencyMs { get; set; }
    public double ErrorRate { get; set; }
    public double P99LatencyMs { get; set; }
    public double Throughput { get; set; }
}

public class Alert
{
    public string ServiceName { get; set; } = string.Empty;
    public string Severity { get; set; } = "warning";
    public string Message { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
