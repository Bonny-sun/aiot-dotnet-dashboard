namespace AiotDashboard.Api.DTOs;

/// <summary>What /api/v1/devices actually returns. Deliberately smaller
/// than the `Device` entity — internal columns can change without
/// breaking anything that calls this API.</summary>
public record DeviceDto(
    string DeviceId,
    string? Name,
    string SiteId,
    DateTimeOffset? LastSeen,
    bool Online
);
