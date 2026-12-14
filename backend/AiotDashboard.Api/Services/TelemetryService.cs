using Microsoft.EntityFrameworkCore;
using AiotDashboard.Api.Data;
using AiotDashboard.Api.DTOs;
using AiotDashboard.Api.Services.Interfaces;

namespace AiotDashboard.Api.Services;

public class TelemetryService : ITelemetryService
{
    // A client asking for "9999 hours" would otherwise make this API scan
    // the device's entire history on every request. Clamp to the same
    // longest range the existing dashboard's UI itself ever asks for (its
    // "30 天" toggle), rather than trusting whatever a caller sends.
    private const int MaxHours = 24 * 30;

    private readonly AppDbContext _db;

    public TelemetryService(AppDbContext db) => _db = db;

    public async Task<TelemetryHistoryDto?> GetHistoryAsync(string deviceId, int hours, CancellationToken ct)
    {
        var deviceExists = await _db.Devices.AsNoTracking().AnyAsync(d => d.DeviceId == deviceId, ct);
        if (!deviceExists)
            return null;

        var clampedHours = Math.Clamp(hours, 1, MaxHours);
        var since = DateTimeOffset.UtcNow.AddHours(-clampedHours);

        var readings = await _db.Telemetry
            .AsNoTracking()
            .Where(t => t.DeviceId == deviceId && t.Ts >= since)
            .OrderBy(t => t.Ts)
            .Select(t => new TelemetryReadingDto(t.Ts, t.Temperature, t.Humidity))
            .ToListAsync(ct);

        return new TelemetryHistoryDto(deviceId, clampedHours, readings);
    }
}
