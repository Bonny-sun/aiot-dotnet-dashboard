namespace AiotDashboard.Api.DTOs;

public record TelemetryReadingDto(
    DateTimeOffset Ts,
    float? Temperature,
    float? Humidity
);

/// <summary>Response envelope for the history endpoint — the requested
/// window is echoed back so the frontend never has to guess what range
/// the server actually honored (e.g. after clamping).</summary>
public record TelemetryHistoryDto(
    string DeviceId,
    int HoursRequested,
    IReadOnlyList<TelemetryReadingDto> Readings
);
