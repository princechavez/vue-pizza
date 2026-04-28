<template>
  <div class="bg-white rounded-lg shadow-md p-6 sticky top-20">
    <h2 class="text-2xl font-bold text-gray-900 mb-4">Order Summary</h2>
    
    <div class="space-y-3 mb-6">
      <div class="flex justify-between text-gray-600">
        <span>Items ({{ totalItems }})</span>
        <span class="font-semibold">${{ totalPrice.toFixed(2) }}</span>
      </div>
      
      <div class="flex justify-between text-gray-600">
        <span>Tax (0%)</span>
        <span class="font-semibold">$0.00</span>
      </div>
      
      <div class="border-t border-gray-200 pt-3">
        <div class="flex justify-between text-lg font-bold text-gray-900">
          <span>Total</span>
          <span class="text-primary-600">${{ totalPrice.toFixed(2) }}</span>
        </div>
      </div>
    </div>

    <button
      @click="$emit('checkout')"
      :disabled="isEmpty || isCheckingOut"
      class="w-full bg-primary-600 text-white py-3 rounded-lg font-semibold hover:bg-primary-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
    >
      <span v-if="isCheckingOut">Processing...</span>
      <span v-else>Proceed to Checkout</span>
    </button>

    <button
      @click="$emit('continue-shopping')"
      class="w-full mt-3 bg-gray-100 text-gray-700 py-3 rounded-lg font-semibold hover:bg-gray-200 transition-colors"
    >
      Continue Shopping
    </button>
  </div>
</template>

<script setup>
defineProps({
  totalItems: {
    type: Number,
    required: true
  },
  totalPrice: {
    type: Number,
    required: true
  },
  isEmpty: {
    type: Boolean,
    default: false
  },
  isCheckingOut: {
    type: Boolean,
    default: false
  }
})

defineEmits(['checkout', 'continue-shopping'])
</script>
