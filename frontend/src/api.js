// Single place that knows the backend's base URL and routes. Every
// component calls through here instead of building URLs itself, so a
// route change later means editing this file, not every component.
const BASE_URL = import.meta.env.VITE_API_BASE_URL || "http://localhost:5048"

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
