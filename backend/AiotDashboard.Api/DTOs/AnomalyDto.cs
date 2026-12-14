namespace AiotDashboard.Api.DTOs;

public record AnomalyDto(
    DateTimeOffset Ts,
    string Metric,
    float? Value,
    string Method,
    string? Note
);
