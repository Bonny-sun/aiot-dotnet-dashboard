namespace AiotDashboard.Api.Models;

/// <summary>Maps to `aqua_telemetry` — read-only, same table the Python
/// dashboard and worker already write to.</summary>
public class Telemetry
{
    public long Id { get; set; }
    public string DeviceId { get; set; } = string.Empty;
    public DateTimeOffset Ts { get; set; }
    public DateTimeOffset ServerReceived { get; set; }
    public float? Temperature { get; set; }
    public float? Humidity { get; set; }
    public float? WaterTemp { get; set; }
    public float? Ph { get; set; }
    public float? SoilMoisture { get; set; }
    public int? Rssi { get; set; }
}
