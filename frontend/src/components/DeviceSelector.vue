<script setup>
defineProps({
  devices: { type: Array, required: true },
  modelValue: { type: String, default: null },
})
defineEmits(["update:modelValue"])
</script>

<template>
  <div class="selector">
    <label for="device-select">裝置</label>
    <select
      id="device-select"
      :value="modelValue"
      @change="$emit('update:modelValue', $event.target.value)"
    >
      <option v-for="d in devices" :key="d.deviceId" :value="d.deviceId">
        {{ d.online ? "🟢" : "🔴" }} {{ d.name || d.deviceId }}
      </option>
    </select>
  </div>
</template>

<style scoped>
.selector {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 8px;
}
label {
  font-size: 0.9rem;
  color: #475569;
}
select {
  padding: 6px 10px;
  border-radius: 6px;
  border: 1px solid #cbd5e1;
  font-size: 0.95rem;
}
</style>
