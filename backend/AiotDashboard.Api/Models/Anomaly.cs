namespace AiotDashboard.Api.Models;

/// <summary>Maps to `aqua_anomalies` — flagged points written by the
/// Python analysis worker (rolling z-score / IsolationForest).</summary>
public class Anomaly
{
    public long Id { get; set; }
    public string DeviceId { get; set; } = string.Empty;
    public DateTimeOffset Ts { get; set; }
    public string Metric { get; set; } = string.Empty;
    public float? Value { get; set; }
    public float? Score { get; set; }
    public string Method { get; set; } = string.Empty;
    public string? Note { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
