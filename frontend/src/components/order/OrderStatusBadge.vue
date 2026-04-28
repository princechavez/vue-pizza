<template>
  <span
    :class="badgeClasses"
    class="inline-flex items-center px-3 py-1 rounded-full text-sm font-semibold"
  >
    <span class="w-2 h-2 rounded-full mr-2" :class="dotClasses"></span>
    {{ formattedStatus }}
  </span>
</template>

<script setup>
import { computed } from 'vue'

const props = defineProps({
  status: {
    type: String,
    required: true
  }
})

const statusConfig = {
  'New': {
    bg: 'bg-blue-100',
    text: 'text-blue-800',
    dot: 'bg-blue-600',
    label: 'New'
  },
  'Paid': {
    bg: 'bg-green-100',
    text: 'text-green-800',
    dot: 'bg-green-600',
    label: 'Paid'
  },
  'Preparing': {
    bg: 'bg-yellow-100',
    text: 'text-yellow-800',
    dot: 'bg-yellow-600',
    label: 'Preparing'
  },
  'InTheOven': {
    bg: 'bg-orange-100',
    text: 'text-orange-800',
    dot: 'bg-orange-600',
    label: 'In the Oven'
  },
  'ReadyForPickup': {
    bg: 'bg-purple-100',
    text: 'text-purple-800',
    dot: 'bg-purple-600',
    label: 'Ready for Pickup'
  }
}

const config = computed(() => statusConfig[props.status] || statusConfig['New'])

const badgeClasses = computed(() => `${config.value.bg} ${config.value.text}`)
const dotClasses = computed(() => config.value.dot)
const formattedStatus = computed(() => config.value.label)
</script>
