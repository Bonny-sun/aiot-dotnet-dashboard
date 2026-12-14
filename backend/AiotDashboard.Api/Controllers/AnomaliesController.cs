using Microsoft.AspNetCore.Mvc;
using AiotDashboard.Api.DTOs;
using AiotDashboard.Api.Services.Interfaces;

namespace AiotDashboard.Api.Controllers;

[ApiController]
[Route("api/v1/devices/{deviceId}/anomalies")]
public class AnomaliesController : ControllerBase
{
    private readonly IAnomalyService _anomalyService;

    public AnomaliesController(IAnomalyService anomalyService) => _anomalyService = anomalyService;

    /// <summary>GET /api/v1/devices/{deviceId}/anomalies?hours=24 —
    /// flagged points the Python analysis worker already wrote to
    /// aqua_anomalies (rolling z-score / IsolationForest). This API does
    /// not run any detection itself — it only reads results.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AnomalyDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<AnomalyDto>>> GetRecent(
        string deviceId,
        [FromQuery] int hours = 24,
        CancellationToken ct = default)
    {
        var result = await _anomalyService.GetRecentAsync(deviceId, hours, ct);
        if (result is null)
            return NotFound(new { message = $"Unknown device '{deviceId}'." });

        return Ok(result);
    }
}
