using AiotDashboard.Api.DTOs;

namespace AiotDashboard.Api.Services.Interfaces;

public interface IDeviceService
{
    Task<IReadOnlyList<DeviceDto>> GetAllAsync(CancellationToken ct);
    Task<bool> ExistsAsync(string deviceId, CancellationToken ct);
}
