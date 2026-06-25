<template>
  <div class="base-card" :class="{ clickable }" @click="clickable ? $emit('click') : null">
    <slot></slot>
  </div>
</template>

<script setup>
defineProps({
  clickable: {
    type: Boolean,
    default: false,
  },
})

defineEmits(['click'])
</script>

<style scoped>
.base-card {
  background: white;
  border-radius: 12px;
  padding: 1.5rem;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.05);
  transition: all 0.3s;
}

.clickable {
  cursor: pointer;
}

.clickable:hover {
  transform: translateY(-4px);
  box-shadow: 0 8px 16px rgba(0, 0, 0, 0.1);
}
</style>
