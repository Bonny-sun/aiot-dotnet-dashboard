using Microsoft.EntityFrameworkCore;
using AiotDashboard.Api.Data;
using AiotDashboard.Api.DTOs;
using AiotDashboard.Api.Services.Interfaces;

namespace AiotDashboard.Api.Services;

public class AnomalyService : IAnomalyService
{
    private const int MaxHours = 24 * 30;

    private readonly AppDbContext _db;

    public AnomalyService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<AnomalyDto>?> GetRecentAsync(string deviceId, int hours, CancellationToken ct)
    {
        var deviceExists = await _db.Devices.AsNoTracking().AnyAsync(d => d.DeviceId == deviceId, ct);
        if (!deviceExists)
            return null;

        var clampedHours = Math.Clamp(hours, 1, MaxHours);
        var since = DateTimeOffset.UtcNow.AddHours(-clampedHours);

        return await _db.Anomalies
            .AsNoTracking()
            .Where(a => a.DeviceId == deviceId && a.Ts >= since)
            .OrderByDescending(a => a.Ts)
            .Select(a => new AnomalyDto(a.Ts, a.Metric, a.Value, a.Method, a.Note))
            .ToListAsync(ct);
    }
}
