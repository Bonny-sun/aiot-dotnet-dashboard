using AiotDashboard.Api.DTOs;

namespace AiotDashboard.Api.Services.Interfaces;

public interface IAnomalyService
{
    Task<IReadOnlyList<AnomalyDto>?> GetRecentAsync(string deviceId, int hours, CancellationToken ct);
}
