<template>
  <div class="relative">
    <label v-if="label" class="block text-sm font-medium text-gray-700 mb-1">
      {{ label }}
    </label>
    <select
      :value="modelValue"
      @change="handleChange"
      :disabled="disabled"
      class="block w-full pl-3 pr-10 py-2 text-base border-gray-300 focus:outline-none focus:ring-primary-500 focus:border-primary-500 sm:text-sm rounded-md disabled:opacity-50 disabled:cursor-not-allowed"
    >
      <option
        v-for="status in availableStatuses"
        :key="status.value"
        :value="status.value"
      >
        {{ status.label }}
      </option>
    </select>
  </div>
</template>

<script setup>
import { computed } from 'vue'

const props = defineProps({
  modelValue: {
    type: String,
    required: true
  },
  label: {
    type: String,
    default: ''
  },
  disabled: {
    type: Boolean,
    default: false
  },
  showAllStatuses: {
    type: Boolean,
    default: false
  }
})

const emit = defineEmits(['update:modelValue', 'change'])

const allStatuses = [
  { value: 'New', label: 'New' },
  { value: 'Paid', label: 'Paid' },
  { value: 'Preparing', label: 'Preparing' },
  { value: 'InTheOven', label: 'In the Oven' },
  { value: 'ReadyForPickup', label: 'Ready for Pickup' }
]

const statusTransitions = {
  'New': ['Paid'],
  'Paid': ['Preparing'],
  'Preparing': ['InTheOven'],
  'InTheOven': ['ReadyForPickup'],
  'ReadyForPickup': []
}

const availableStatuses = computed(() => {
  if (props.showAllStatuses) {
    return allStatuses
  }
  
  // Show current status and valid next statuses
  const currentStatus = props.modelValue
  const nextStatuses = statusTransitions[currentStatus] || []
  
  return allStatuses.filter(status => 
    status.value === currentStatus || nextStatuses.includes(status.value)
  )
})

const handleChange = (event) => {
  const newValue = event.target.value
  emit('update:modelValue', newValue)
  emit('change', newValue)
}
</script>
