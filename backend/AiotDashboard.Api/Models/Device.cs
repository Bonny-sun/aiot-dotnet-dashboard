namespace AiotDashboard.Api.Models;

/// <summary>
/// Maps to the existing `aqua_devices` table in the esp32_1 project's
/// Supabase/Postgres database. This API only ever reads it (see
/// Data/AppDbContext.cs) — the ESP32 devices and the Python worker own
/// writes to this table, not this project.
/// </summary>
public class Device
{
    public string DeviceId { get; set; } = string.Empty;
    public string SiteId { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? Location { get; set; }
    public string? FwVersion { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? LastSeen { get; set; }
}
