// Single place that knows the backend's base URL and routes. Every
// component calls through here instead of building URLs itself, so a
// route change later means editing this file, not every component.
//
// In production this is served by the same ASP.NET Core app as the API
// (see Dockerfile), so the default is "" — a same-origin relative path.
// For local dev, set VITE_API_BASE_URL in frontend/.env.local (see
// .env.example) to point at the separately-running backend.
const BASE_URL = import.meta.env.VITE_API_BASE_URL || ""

async function getJson(path) {
  const res = await fetch(`${BASE_URL}${path}`)
  if (!res.ok) {
    const body = await res.json().catch(() => ({}))
    throw new Error(body.message || `Request failed (${res.status})`)
  }
  return res.json()
}

export function getDevices() {
  return getJson("/api/v1/devices")
}

export function getTelemetryHistory(deviceId, hours = 24) {
  return getJson(`/api/v1/devices/${encodeURIComponent(deviceId)}/telemetry?hours=${hours}`)
}

export function getAnomalies(deviceId, hours = 24) {
  return getJson(`/api/v1/devices/${encodeURIComponent(deviceId)}/anomalies?hours=${hours}`)
}
