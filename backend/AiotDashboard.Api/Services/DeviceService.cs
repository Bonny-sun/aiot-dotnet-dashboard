using Microsoft.EntityFrameworkCore;
using AiotDashboard.Api.Data;
using AiotDashboard.Api.DTOs;
using AiotDashboard.Api.Services.Interfaces;

namespace AiotDashboard.Api.Services;

public class DeviceService : IDeviceService
{
    // Same 300s cutoff the existing Python dashboard uses (dashboard/app.py)
    // — kept identical on purpose so the two UIs never disagree about
    // whether a device is "online".
    private const int OnlineThresholdSeconds = 300;

    private readonly AppDbContext _db;

    public DeviceService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<DeviceDto>> GetAllAsync(CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        var devices = await _db.Devices
            .AsNoTracking()
            .OrderBy(d => d.DeviceId)
            .ToListAsync(ct);

        return devices
            .Select(d => new DeviceDto(
                d.DeviceId,
                d.Name,
                d.SiteId,
                d.LastSeen,
                Online: d.LastSeen is { } seen && (now - seen).TotalSeconds < OnlineThresholdSeconds
            ))
            .ToList();
    }

    public Task<bool> ExistsAsync(string deviceId, CancellationToken ct) =>
        _db.Devices.AsNoTracking().AnyAsync(d => d.DeviceId == deviceId, ct);
}
