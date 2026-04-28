<template>
  <div class="bg-white rounded-lg shadow-md p-6">
    <!-- Order Header -->
    <div class="border-b border-gray-200 pb-4 mb-6">
      <div class="flex justify-between items-start mb-4">
        <div>
          <h2 class="text-2xl font-bold text-gray-900">
            Order #{{ order.id.substring(0, 8).toUpperCase() }}
          </h2>
          <p class="text-sm text-gray-500 mt-1">
            Placed on {{ formatDate(order.createdAt) }}
          </p>
        </div>
        <OrderStatusBadge :status="order.status" />
      </div>

      <!-- Customer Info (Admin view) -->
      <div v-if="showCustomerInfo" class="bg-gray-50 rounded-lg p-4 mt-4">
        <h3 class="text-sm font-semibold text-gray-700 mb-2">Customer Information</h3>
        <div class="space-y-1 text-sm">
          <p><span class="text-gray-600">Name:</span> <span class="font-medium">{{ order.userName }}</span></p>
          <p><span class="text-gray-600">Email:</span> <span class="font-medium">{{ order.userEmail }}</span></p>
        </div>
      </div>
    </div>

    <!-- Order Items -->
    <div class="mb-6">
      <h3 class="text-lg font-semibold text-gray-900 mb-4">Order Items</h3>
      <div class="space-y-3">
        <div
          v-for="item in order.items"
          :key="item.id"
          class="flex gap-4 p-4 bg-gray-50 rounded-lg"
        >
          <img
            :src="item.pizza.imageUrl || '/placeholder-pizza.png'"
            :alt="item.pizza.name"
            class="w-20 h-20 object-cover rounded-lg"
          />
          <div class="flex-1">
            <h4 class="font-semibold text-gray-900">{{ item.pizza.name }}</h4>
            <p class="text-sm text-gray-600 mt-1">{{ item.pizza.description }}</p>
            <div class="flex items-center gap-4 mt-2 text-sm">
              <span class="text-gray-600">Qty: {{ item.quantity }}</span>
              <span class="text-gray-600">Price: ${{ item.priceAtOrder.toFixed(2) }}</span>
            </div>
          </div>
          <div class="text-right">
            <div class="text-lg font-bold text-gray-900">
              ${{ item.subtotal.toFixed(2) }}
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Order Summary -->
    <div class="border-t border-gray-200 pt-4">
      <div class="flex justify-between items-center mb-2">
        <span class="text-gray-600">Subtotal</span>
        <span class="font-semibold text-gray-900">${{ order.totalPrice.toFixed(2) }}</span>
      </div>
      <div class="flex justify-between items-center mb-2">
        <span class="text-gray-600">Tax</span>
        <span class="font-semibold text-gray-900">$0.00</span>
      </div>
      <div class="flex justify-between items-center pt-2 border-t border-gray-200">
        <span class="text-lg font-bold text-gray-900">Total</span>
        <span class="text-xl font-bold text-primary-600">${{ order.totalPrice.toFixed(2) }}</span>
      </div>
    </div>

    <!-- Status Timeline (optional enhancement) -->
    <div v-if="showTimeline" class="mt-6 border-t border-gray-200 pt-6">
      <h3 class="text-lg font-semibold text-gray-900 mb-4">Order Progress</h3>
      <div class="space-y-4">
        <div
          v-for="(statusItem, index) in orderStatuses"
          :key="statusItem.value"
          class="flex items-center"
        >
          <div
            class="w-8 h-8 rounded-full flex items-center justify-center"
            :class="getStatusTimelineClass(statusItem.value, order.status)"
          >
            <svg v-if="isStatusCompleted(statusItem.value, order.status)" class="w-5 h-5 text-white" fill="currentColor" viewBox="0 0 20 20">
              <path fill-rule="evenodd" d="M16.707 5.293a1 1 0 010 1.414l-8 8a1 1 0 01-1.414 0l-4-4a1 1 0 011.414-1.414L8 12.586l7.293-7.293a1 1 0 011.414 0z" clip-rule="evenodd" />
            </svg>
            <span v-else class="text-sm font-semibold">{{ index + 1 }}</span>
          </div>
          <span class="ml-3" :class="isStatusCompleted(statusItem.value, order.status) ? 'text-gray-900 font-medium' : 'text-gray-500'">
            {{ statusItem.label }}
          </span>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import OrderStatusBadge from './OrderStatusBadge.vue'

defineProps({
  order: {
    type: Object,
    required: true
  },
  showCustomerInfo: {
    type: Boolean,
    default: false
  },
  showTimeline: {
    type: Boolean,
    default: true
  }
})

const orderStatuses = [
  { value: 'New', label: 'Order Placed' },
  { value: 'Paid', label: 'Payment Confirmed' },
  { value: 'Preparing', label: 'Preparing Order' },
  { value: 'InTheOven', label: 'Baking in Oven' },
  { value: 'ReadyForPickup', label: 'Ready for Pickup' }
]

const statusOrder = ['New', 'Paid', 'Preparing', 'InTheOven', 'ReadyForPickup']

const isStatusCompleted = (status, currentStatus) => {
  const statusIndex = statusOrder.indexOf(status)
  const currentIndex = statusOrder.indexOf(currentStatus)
  return statusIndex <= currentIndex
}

const getStatusTimelineClass = (status, currentStatus) => {
  return isStatusCompleted(status, currentStatus)
    ? 'bg-primary-600 text-white'
    : 'bg-gray-200 text-gray-600'
}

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
