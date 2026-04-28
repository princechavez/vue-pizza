<template>
  <div
    @click="$emit('click')"
    class="bg-white rounded-lg shadow-md p-6 hover:shadow-lg transition-shadow cursor-pointer border border-gray-200"
  >
    <div class="flex justify-between items-start mb-4">
      <div>
        <h3 class="text-lg font-semibold text-gray-900">
          Order #{{ order.id.substring(0, 8).toUpperCase() }}
        </h3>
        <p class="text-sm text-gray-500 mt-1">
          {{ formatDate(order.createdAt) }}
        </p>
      </div>
      <OrderStatusBadge :status="order.status" />
    </div>

    <div class="space-y-2 mb-4">
      <div class="flex justify-between text-sm">
        <span class="text-gray-600">Items:</span>
        <span class="font-semibold text-gray-900">{{ order.itemCount || order.items?.length || 0 }}</span>
      </div>
      <div class="flex justify-between text-sm">
        <span class="text-gray-600">Total:</span>
        <span class="font-bold text-primary-600 text-lg">${{ order.totalPrice.toFixed(2) }}</span>
      </div>
    </div>

    <div class="border-t border-gray-200 pt-4">
      <button
        class="text-primary-600 hover:text-primary-700 text-sm font-semibold flex items-center"
      >
        View Details
        <svg class="w-4 h-4 ml-1" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5l7 7-7 7" />
        </svg>
      </button>
    </div>
  </div>
</template>

<script setup>
import OrderStatusBadge from './OrderStatusBadge.vue'

defineProps({
  order: {
    type: Object,
    required: true
  }
})

defineEmits(['click'])

const formatDate = (dateString) => {
  const date = new Date(dateString)
  return date.toLocaleDateString('en-US', {
    year: 'numeric',
    month: 'long',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  })
}
</script>
