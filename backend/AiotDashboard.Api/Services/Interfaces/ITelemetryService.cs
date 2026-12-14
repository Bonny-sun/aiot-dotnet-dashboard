using AiotDashboard.Api.DTOs;

namespace AiotDashboard.Api.Services.Interfaces;

public interface ITelemetryService
{
    /// <summary>Returns null when the device doesn't exist, so the
    /// controller can return 404 instead of an empty-but-"successful"
    /// 200 — the two mean different things to a caller.</summary>
    Task<TelemetryHistoryDto?> GetHistoryAsync(string deviceId, int hours, CancellationToken ct);
}
