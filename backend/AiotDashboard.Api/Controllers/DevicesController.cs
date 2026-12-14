using Microsoft.AspNetCore.Mvc;
using AiotDashboard.Api.DTOs;
using AiotDashboard.Api.Services.Interfaces;

namespace AiotDashboard.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class DevicesController : ControllerBase
{
    private readonly IDeviceService _deviceService;

    public DevicesController(IDeviceService deviceService) => _deviceService = deviceService;

    /// <summary>GET /api/v1/devices — every registered device, with a
    /// computed online/offline flag.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<DeviceDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DeviceDto>>> GetAll(CancellationToken ct)
    {
        var devices = await _deviceService.GetAllAsync(ct);
        return Ok(devices);
    }
}
