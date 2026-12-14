using Microsoft.AspNetCore.Mvc;
using AiotDashboard.Api.DTOs;
using AiotDashboard.Api.Services.Interfaces;

namespace AiotDashboard.Api.Controllers;

[ApiController]
[Route("api/v1/devices/{deviceId}/telemetry")]
public class TelemetryController : ControllerBase
{
    private readonly ITelemetryService _telemetryService;

    public TelemetryController(ITelemetryService telemetryService) => _telemetryService = telemetryService;

    /// <summary>GET /api/v1/devices/{deviceId}/telemetry?hours=24 —
    /// temperature/humidity history for one device. `hours` is clamped
    /// server-side (see TelemetryService) regardless of what's sent here;
    /// EF Core parameterizes every value below, so none of this string
    /// concatenates into SQL.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(TelemetryHistoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TelemetryHistoryDto>> GetHistory(
        string deviceId,
        [FromQuery] int hours = 24,
        CancellationToken ct = default)
    {
        var result = await _telemetryService.GetHistoryAsync(deviceId, hours, ct);
        if (result is null)
            return NotFound(new { message = $"Unknown device '{deviceId}'." });

        return Ok(result);
    }
}
