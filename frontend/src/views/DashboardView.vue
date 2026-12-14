<script setup>
import { ref, onMounted, watch } from "vue"
import { getDevices, getTelemetryHistory } from "../api.js"
import DeviceSelector from "../components/DeviceSelector.vue"
import LatestReadingCard from "../components/LatestReadingCard.vue"
import HistoryChart from "../components/HistoryChart.vue"

const devices = ref([])
const selectedDeviceId = ref(null)
const readings = ref([])
const loading = ref(false)
const errorMessage = ref("")

async function loadDevices() {
  devices.value = await getDevices()
  if (devices.value.length > 0) {
    selectedDeviceId.value = devices.value[0].deviceId
  }
}

async function loadHistory(deviceId) {
  if (!deviceId) return
  loading.value = true
  errorMessage.value = ""
  try {
    const history = await getTelemetryHistory(deviceId, 24)
    readings.value = history.readings
  } catch (err) {
    errorMessage.value = err.message
    readings.value = []
  } finally {
    loading.value = false
  }
}

onMounted(async () => {
  try {
    await loadDevices()
  } catch (err) {
    errorMessage.value = err.message
  }
})

watch(selectedDeviceId, (deviceId) => loadHistory(deviceId))

const latest = () => (readings.value.length ? readings.value[readings.value.length - 1] : null)
</script>

<template>
  <main class="page">
    <header class="page-header">
      <h1>AIoT 溫溼度監控 — C#/.NET + Vue 版</h1>
      <p class="subtitle">
        同一份即時資料（esp32_1 專案），改用 ASP.NET Core 8 + Vue 3 查詢顯示
      </p>
    </header>

    <DeviceSelector
      :devices="devices"
      v-model="selectedDeviceId"
    />

    <p v-if="errorMessage" class="error">{{ errorMessage }}</p>

    <section v-else-if="selectedDeviceId" class="content">
      <div class="cards">
        <LatestReadingCard label="溫度" unit="°C" :value="latest()?.temperature" />
        <LatestReadingCard label="濕度" unit="%" :value="latest()?.humidity" />
      </div>

      <HistoryChart :readings="readings" :loading="loading" />
    </section>
  </main>
</template>

<style scoped>
.page {
  max-width: 900px;
  margin: 0 auto;
  padding: 24px 16px;
  font-family: -apple-system, "Segoe UI", sans-serif;
  color: #1e293b;
}
.page-header h1 {
  font-size: 1.4rem;
  margin-bottom: 4px;
}
.subtitle {
  color: #64748b;
  font-size: 0.9rem;
  margin-bottom: 20px;
}
.content {
  margin-top: 20px;
}
.cards {
  display: flex;
  gap: 16px;
  margin-bottom: 20px;
}
.error {
  color: #dc2626;
  background: #fef2f2;
  border: 1px solid #fecaca;
  border-radius: 8px;
  padding: 12px;
}
</style>
