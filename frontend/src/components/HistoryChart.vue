<script setup>
import { computed } from "vue"
import VChart from "vue-echarts"
import { use } from "echarts/core"
import { CanvasRenderer } from "echarts/renderers"
import { LineChart } from "echarts/charts"
import { GridComponent, TooltipComponent, LegendComponent } from "echarts/components"

use([CanvasRenderer, LineChart, GridComponent, TooltipComponent, LegendComponent])

const props = defineProps({
  readings: { type: Array, required: true },
  loading: { type: Boolean, default: false },
})

// Colours match the existing Python dashboard's ECharts palette
// (dashboard/app.py) so the two UIs read as "the same system".
const option = computed(() => ({
  tooltip: { trigger: "axis" },
  legend: { data: ["溫度", "濕度"], top: 0 },
  grid: { left: 50, right: 50, top: 50, bottom: 40 },
  xAxis: {
    type: "category",
    data: props.readings.map((r) => new Date(r.ts).toLocaleTimeString("zh-TW", { hour: "2-digit", minute: "2-digit" })),
  },
  yAxis: [
    { type: "value", name: "°C" },
    { type: "value", name: "%", position: "right" },
  ],
  series: [
    {
      name: "溫度",
      type: "line",
      data: props.readings.map((r) => r.temperature),
      color: "#f97316",
      smooth: true,
    },
    {
      name: "濕度",
      type: "line",
      yAxisIndex: 1,
      data: props.readings.map((r) => r.humidity),
      color: "#0ea5e9",
      smooth: true,
    },
  ],
}))
</script>

<template>
  <div class="chart-wrap">
    <p v-if="loading">載入中…</p>
    <p v-else-if="readings.length === 0">這段時間沒有資料。</p>
    <v-chart v-else class="chart" :option="option" autoresize />
  </div>
</template>

<style scoped>
.chart-wrap {
  background: #fff;
  border: 1px solid #e2e8f0;
  border-radius: 10px;
  padding: 12px;
}
.chart {
  height: 320px;
}
</style>
