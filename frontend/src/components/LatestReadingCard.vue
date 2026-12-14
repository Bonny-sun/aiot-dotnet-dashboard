<script setup>
defineProps({
  label: { type: String, required: true },
  unit: { type: String, required: true },
  value: { type: Number, default: null },
})
</script>

<template>
  <div class="card">
    <div class="label">{{ label }}</div>
    <div class="value">
      <template v-if="value != null">{{ value.toFixed(1) }}{{ unit }}</template>
      <template v-else>—</template>
    </div>
  </div>
</template>

<style scoped>
.card {
  flex: 1;
  background: #f8fafc;
  border: 1px solid #e2e8f0;
  border-radius: 10px;
  padding: 16px;
  text-align: center;
}
.label {
  font-size: 0.85rem;
  color: #64748b;
  margin-bottom: 6px;
}
.value {
  font-size: 1.8rem;
  font-weight: 600;
  color: #0f172a;
}
</style>
